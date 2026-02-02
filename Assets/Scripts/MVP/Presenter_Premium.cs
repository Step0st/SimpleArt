public class Presenter_Premium : Presenter{
    
    private View_Premium view_premium;
    public override View View {
        get => view_premium;
        set => view_premium = value as View_Premium;
    }
    
    private Model_Premium model_premium;
    public override Model Model {
        get => model_premium;
        set => model_premium = value as Model_Premium;
    }
    
    
    public override void Initialize() {
        view_premium.OnBackToLobby += OnBackToLobby;
    }
    
    protected override void OnOpen(object[] objects) {
    }

    private void OnBackToLobby() {
        uiManager.CloseAllPopups();
    }
    
    protected override void OnClose() {
    }
}
