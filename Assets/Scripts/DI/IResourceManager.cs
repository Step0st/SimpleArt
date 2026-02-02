using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

public interface IResourceManager
{
    void ReleaseAllAssets();
    
    
    void LoadScene(string sceneName);
    UniTask LoadSceneAsync(string address, Action onComplete = null);
    UniTask LoadMakingSceneAsync(string sceneName);
    
    
    T Load<T>(string path) where T : Object;
    UniTask<T> LoadAsync<T>(string path) where T : Object;
    
    
    UniTask<T> LoadAssetAsync<T>(string path, bool isCachingHandle = true) where T : Object;
    UniTask<T> LoadAssetAsync<T>(AssetReference assetReference, bool isCachingHandle = true) where T : Object;
    
    
    UniTask<GameObject> InstantiateAsync(string path, Transform parent);
    
    
    AsyncOperationHandle DownloadAssetsAsync(string label);
    float GetDownloadAssetProgress();
    bool IsDownloadingAssets();
    UniTask<long> GetDownloadSizeAsync(string label);
}