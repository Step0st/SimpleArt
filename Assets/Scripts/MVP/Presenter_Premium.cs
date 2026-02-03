public class Presenter_Premium : Presenter {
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
    
    private PremiumType currentType = PremiumType.YEAR;
    
    public override void Initialize() {
        view_premium.OnBackToLobby += OnBackToLobby;
        view_premium.OnWeekSelected += () => SelectOption(PremiumType.WEEK);
        view_premium.OnMonthSelected += () => SelectOption(PremiumType.MONTH);
        view_premium.OnYearSelected += () => SelectOption(PremiumType.YEAR);
    }
    
    protected override void OnOpen(object[] objects) {
        SelectOption(PremiumType.YEAR);
    }

    private void SelectOption(PremiumType type) {
        if (currentType != type) currentType = type;
        view_premium.SetSelectedOption(type);
    }

    private void OnBackToLobby() {
        uiManager.CloseAllPopups();
    }
    
    protected override void OnClose() {
    }
}
