using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class Model_Lobby: Model{
    
    
    public List<Sprite> loadedSprites = new List<Sprite>();

    private CancellationTokenSource loadingCTS;
    private const string BASE_URL = "http://data.ikppbb.com/test-task-unity-data/pics/";
    private const string FILE_EXTENSION = ".jpg";
    
    public override void Initialize() {
        loadedSprites = new List<Sprite>();
    }
    
     public async UniTask LoadSpritesAsync(int count) {
        if (count <= 0) {
            return;
        }
        
        CancelLoading();
        loadingCTS = new CancellationTokenSource();
        
        try {
            await LoadSpritesInternal(count, loadingCTS.Token);
        }
        catch (OperationCanceledException) {
            Debug.Log("Sprites loading was cancelled");
        }
    }
    
    private async UniTask LoadSpritesInternal(int count, CancellationToken token) {
        for (int i = 1; i <= count; i++)
        {
            if (token.IsCancellationRequested)
                break;
            string url = $"{BASE_URL}{i}{FILE_EXTENSION}";
            
            try
            {
                var sprite = await LoadSpriteFromUrlAsync(url, token);
                sprite.name = $"Sprite_{i}";
                if (sprite != null && !token.IsCancellationRequested)
                {
                    loadedSprites.Add(sprite);
                    Debug.Log($"Sprite {i} loaded successfully");
                }
                
                float progress = (float)i / count;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to load sprite {i} from {url}: {ex.Message}");
            }
        }
    }
    
    private async UniTask<Sprite> LoadSpriteFromUrlAsync(string url, CancellationToken token) {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url)) {

            await request.SendWebRequest().ToUniTask(cancellationToken: token);
            if (request.result == UnityWebRequest.Result.Success) {

                Texture2D texture = DownloadHandlerTexture.GetContent(request);
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0,
                    SpriteMeshType.FullRect
                );
                
                return sprite;
            }
            else {
                throw new Exception($"Web request failed: {request.error}");
            }
        }
    }
    
    public void CancelLoading() {
        loadingCTS?.Cancel();
        loadingCTS?.Dispose();
        loadingCTS = null;
    }
}