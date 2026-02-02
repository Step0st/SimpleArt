using UnityEngine;
using System;
using DG.Tweening;

public abstract class View : MonoBehaviour {
    public Action<object[]> OnOpen;
    public Action OnClose;
    public Action OnRefresh;

    private Canvas canvas;
    public Canvas Canvas {
        get {
            if (canvas == null) {
                canvas = GetComponent<Canvas>();
            }

            return canvas;
        }
    }

    [SerializeField] private bool isReuse = false;
    public bool IsReuse => isReuse;
    [SerializeField] private bool isAnimation = false;
    public bool IsAnimation => isAnimation;
    [SerializeField] private bool isRefresh = false;
    public bool IsRefresh => isRefresh;

    public abstract void Initialize();

    public virtual Sequence PlayOpenAnimation() {
        return null;
    }

    public virtual Sequence PlayCloseAnimation() {
        return null;
    }
    
    public void Destroy()
    {
        Destroy(gameObject);
    }
}
