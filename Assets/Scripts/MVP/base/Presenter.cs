using UnityEngine;
using DG.Tweening;
using VContainer;

public abstract class Presenter : MonoBehaviour {
    [Inject] protected IUIManager  uiManager;
    public virtual View View { get; set; }
    public virtual Model Model { get; set; }
    public abstract void Initialize();
    protected abstract void OnOpen(object[] objects);
    protected abstract void OnClose();
    protected virtual void OnRefresh() { }

    public void SetCommonActions() {
        View.OnOpen = OnOpen;
        View.OnClose = OnClose;
        View.OnRefresh = OnRefresh;
    }
}
