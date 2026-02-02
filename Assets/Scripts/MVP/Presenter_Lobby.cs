
public class Presenter_Lobby : Presenter{
    
    private View_Lobby view_lobby;
    public override View View
    {
        get => view_lobby;
        set => view_lobby = value as View_Lobby;
    }
    
    public override void Initialize()
    {
    }

    protected override void OnOpen(object[] objects)
    {
    }

    protected override void OnClose()
    {
    }
}
