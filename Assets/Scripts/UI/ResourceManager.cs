using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

public class ResourceManager : IResourceManager {
    private Dictionary<string, object> assetPool = new Dictionary<string, object>();
    private AsyncOperationHandle assetDownloadHanlde;

    public void LoadScene(string sceneName) {
        SceneManager.LoadScene(sceneName);
    }

    public async UniTask LoadSceneAsync(string address, Action onComplete = null) {
        var handle = Addressables.LoadSceneAsync(address);

        try {
            await UniTask.WaitUntil(() => handle.PercentComplete >= 1);
        } catch {
            if (handle.Status != AsyncOperationStatus.Succeeded) {
                return;
            }            
        }
        
        onComplete?.Invoke();
    }

    public async UniTask LoadMakingSceneAsync(string sceneName) {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;
        await UniTask.WaitUntil(() => operation.progress >= 0.9f);
        await UniTask.Delay(1000);
        operation.allowSceneActivation = true;
        await UniTask.WaitUntil(() => operation.isDone);
    }

    public T Load<T>(string path) where T : Object {
        return Resources.Load<T>(path);
    }

    public async UniTask<T> LoadAsync<T>(string path) where T : Object {
        var resource = Resources.LoadAsync(path);
        await UniTask.WaitUntil(() => resource.isDone);

        return resource.asset as T;
    }

    public async UniTask<T> LoadAssetAsync<T>(string path, bool isCachingHandle = true) where T : Object {
        if (assetPool.ContainsKey(path)) {
            return assetPool[path] as T;
        }

        var handle = Addressables.LoadAssetAsync<T>(path);
        var result = await handle;

        if (handle.Status == AsyncOperationStatus.Failed) {
            Debug.LogError($"Asset load failed. : {path}");
        }

        if (isCachingHandle && !assetPool.ContainsKey(path)) {
            assetPool.Add(path, handle.Result);
        }

        return result;
    }

    public async UniTask<T> LoadAssetAsync<T>(AssetReference assetReference, bool isCachingHandle = true) where T : Object {
        if (assetPool.ContainsKey(assetReference.AssetGUID)) {
            return assetPool[assetReference.AssetGUID] as T;
        }

        var handle = Addressables.LoadAssetAsync<T>(assetReference);
        var result = await handle;
        
        if (handle.Status == AsyncOperationStatus.Failed) {
            Debug.LogError($"Asset load failed. : {assetReference.AssetGUID}");
        }

        if (isCachingHandle && !assetPool.ContainsKey(assetReference.AssetGUID)) {
            assetPool.Add(assetReference.AssetGUID, handle.Result);
        }

        return result;
    }

    public async UniTask<GameObject> InstantiateAsync(string path, Transform parent) {
        var handle = Addressables.InstantiateAsync(path, parent);
        var result = await handle;

        if (handle.Status == AsyncOperationStatus.Failed) {
            Debug.LogError($"Asset instantiate failed : {path}");
        }

        assetPool.Add(path, handle.Result);

        return result;
    }

    public void ReleaseAllAssets() {
        assetPool.Values.ToList().ForEach(x => Addressables.Release(x));
        assetPool.Clear();
    }

    public AsyncOperationHandle DownloadAssetsAsync(string label) {
        assetDownloadHanlde = Addressables.DownloadDependenciesAsync(label);

        assetDownloadHanlde.Completed += handle => {
            if (handle.Status == AsyncOperationStatus.Failed) {
                Debug.LogError($"Asset download failed : {label}");
            }

            Addressables.Release(handle);
        };

        return assetDownloadHanlde;
    }

    public float GetDownloadAssetProgress() {
        return assetDownloadHanlde.GetDownloadStatus().Percent * 100;
    }

    public bool IsDownloadingAssets() {
        return !assetDownloadHanlde.IsDone;
    }

    public async UniTask<long> GetDownloadSizeAsync(string label) {
        return await Addressables.GetDownloadSizeAsync(label);
    }

    private void InitializeAddressable() {
        Addressables.InitializeAsync().Completed += handle => { Addressables.Release(handle); };
    }
}
