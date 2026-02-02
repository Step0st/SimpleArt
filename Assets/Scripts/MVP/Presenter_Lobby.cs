using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Presenter_Lobby : Presenter{
    
    private View_Lobby view_lobby;
    public override View View {
        get => view_lobby;
        set => view_lobby = value as View_Lobby;
    }
    
    private Model_Lobby model_lobby;
    public override Model Model {
        get => model_lobby;
        set => model_lobby = value as Model_Lobby;
    }
    
    [SerializeField] private SlideCarouselController slideCarrouselController;
    [SerializeField] private ContentCardsController contentCardsController;
    [SerializeField] private ContentNavigationController contentNavigationController;
    
    public override void Initialize() {
    }

    protected override void OnOpen(object[] objects) {
        slideCarrouselController.Initialize();
        contentCardsController.Initialize();
        contentNavigationController.Initialize();
        
        LoadSprites();
        
    }

    private async UniTask LoadSprites() {
        await model_lobby.LoadSpritesAsync(10);
        contentCardsController.SpawnContentCards(model_lobby.loadedSprites);
        contentCardsController.OnCardClicked += OpenCardPreview;
    }

    private void OpenCardPreview(Sprite spriteToShow) {
        uiManager.OpenPopupAsync(VIEW_KEY.POPUP_PREVIEW, spriteToShow);
    }

    protected override void OnClose() {
    }
}
