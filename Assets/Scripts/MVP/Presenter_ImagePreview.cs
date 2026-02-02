using UnityEngine;

public class Presenter_ImagePreview : Presenter{
    
    private View_ImagePreview view_imagePreview;
    public override View View {
        get => view_imagePreview;
        set => view_imagePreview = value as View_ImagePreview;
    }
    
    private Model_ImagePreview model_imagePreview;
    public override Model Model {
        get => model_imagePreview;
        set => model_imagePreview = value as Model_ImagePreview;
    }
    
    
    public override void Initialize() {
        view_imagePreview.OnBackToLobby += OnBackToLobby;
    }
    
    protected override void OnOpen(object[] objects) {
        model_imagePreview.SpriteForPreview = objects[0] as Sprite;
        view_imagePreview.SetImage(model_imagePreview.SpriteForPreview);
    }

    private void OnBackToLobby() {
        uiManager.CloseAllPopups();
    }
    
    protected override void OnClose() {
    }
}
