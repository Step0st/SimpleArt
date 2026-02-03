using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class Model_Lobby : Model, IDisposable
{
    private Dictionary<int, Sprite> spriteCache = new Dictionary<int, Sprite>();
    private Dictionary<int, UniTask<Sprite>> loadingTasks = new Dictionary<int, UniTask<Sprite>>();
    private CancellationTokenSource globalCTS;
    private const string BASE_URL = "http://data.ikppbb.com/test-task-unity-data/pics/";
    private const string FILE_EXTENSION = ".jpg";
    

    public override void Initialize() {
        spriteCache.Clear();
        loadingTasks.Clear();
        globalCTS = new CancellationTokenSource();
    }

    public void Dispose() {
        CancelAll();
        ClearCache(true);
    }
    
    public UniTask<Sprite> GetSpriteAsync(int index) {
        if (index <= 0)
            return UniTask.FromResult<Sprite>(null);
        
        if (spriteCache.TryGetValue(index, out var cached))
            return UniTask.FromResult(cached);
        
        if (loadingTasks.TryGetValue(index, out var existingTask))
            return existingTask;
        
        var task = LoadSpriteInternal(index, globalCTS.Token);
        loadingTasks[index] = task;
        return task;
    }
    
    private async UniTask<Sprite> LoadSpriteInternal(int index, CancellationToken token) {
        string url = $"{BASE_URL}{index}{FILE_EXTENSION}";

        try {
            using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url)) {
                await request.SendWebRequest().ToUniTask(cancellationToken: token);

                if (request.result != UnityWebRequest.Result.Success)
                    throw new Exception(request.error);

                Texture2D texture = DownloadHandlerTexture.GetContent(request);

                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0,
                    SpriteMeshType.FullRect
                );

                sprite.name = $"Sprite_{index}";
                spriteCache[index] = sprite;
                return sprite;
            }
        }
        catch (OperationCanceledException) {
            return null;
        }
        catch (Exception ex) {
            Debug.LogWarning($"LoadSprite failed {index}: {ex.Message}");
            return null;
        }
        finally {
            loadingTasks.Remove(index);
        }
    }
    
    public void CancelAll() {
        globalCTS?.Cancel();
        globalCTS?.Dispose();
        globalCTS = new CancellationTokenSource();
    }
    
    public void ClearCache(bool destroyTextures) {
        if (destroyTextures) {
            foreach (var sprite in spriteCache.Values) {
                if (sprite != null) {
                    Destroy(sprite.texture);
                    Destroy(sprite);
                }
            }
        }

        spriteCache.Clear();
        loadingTasks.Clear();
    }
}
