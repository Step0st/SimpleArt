using UnityEngine;
using VContainer;

public class AppInitializer : MonoBehaviour{
    [Inject] private IUIManager uiManager;

    private void Awake()
    {
        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        uiManager.OpenPageAsync(VIEW_KEY.VIEW_LOBBY);
    }
}
