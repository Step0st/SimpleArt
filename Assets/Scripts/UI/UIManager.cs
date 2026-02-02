using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using DG.Tweening;
using UnityEngine.AddressableAssets;
using VContainer.Unity;

public class UIManager : IUIManager, IInitializable{
    private Transform viewParent;

    public Transform ViewParent {
        get {
            if (viewParent == null) {
                var canvasGamObj = GameObject.Find("MainCanvas");
                viewParent = canvasGamObj.transform;
            }

            return viewParent;
        }
    }

    private ViewData viewData;
    private Dictionary<VIEW_KEY, View> viewPool = new Dictionary<VIEW_KEY, View>();
    private Dictionary<VIEW_KEY, View> views = new Dictionary<VIEW_KEY, View>();
    private Dictionary<View, AssetReference> cachedViews = new Dictionary<View, AssetReference>();
    private Stack<View> pageStack = new Stack<View>();
    private Stack<View> popupStack = new Stack<View>();
    private Stack<View> toastStack = new Stack<View>();
    private View currentPage;
    private bool isTaskRunning;
    private LifetimeScope scope;
    
    public void Initialize()
    {
        LoadViewList().Forget();
    }

    private void SetCurrentPageInActive() {
        if (currentPage == null) {
            return;
        }

        currentPage.OnClose();
        currentPage.Canvas.enabled = false;

        pageStack.Push(currentPage);
    }

    
    public void CloseAllPopups() {
        var popupCount = popupStack.Count;

        for (int i = 0; i < popupCount; i++) {
            var popupView = popupStack.Pop();
            popupView.OnClose();
            ReuseOrDestroyView(popupView); 
        }

        popupStack.Clear();
    }
    

    private async UniTaskVoid LoadViewList() {
        viewData = await Addressables.LoadAssetAsync<ViewData>("Data/viewList");
    }


    public async UniTask<View> LoadViewAsync(VIEW_KEY key) {
        if (viewPool.ContainsKey(key)) {
            var createdView = viewPool[key];
            createdView.gameObject.SetActive(true);

            return createdView;
        }
        await UniTask.WaitUntil(() => viewData != null);
        var viewObject = viewData.GetViewObject(key);
        var viewInstance = await viewObject.InstantiateAsync(ViewParent);
        viewInstance.name = viewInstance.name.Replace("(Clone)", "");
        viewInstance.SetActive(true);

        var view = viewInstance.GetComponent<View>();
        InitializeView(view);
        
        if (!views.ContainsKey(key)) {
            views.Add(key, view);
        }

        if (view.IsReuse && !viewPool.ContainsKey(key)) {
            viewPool.Add(key, view);
        }

        return view;
    }

    public async UniTask OpenPageAsync(VIEW_KEY key, params object[] objects) {
        var loadedPage = await LoadViewAsync(key);
        
        if (loadedPage.IsAnimation) {
            var openSequence = DOTween.Sequence();

            openSequence
                .Append(loadedPage.PlayOpenAnimation())
                .OnComplete(() => {
                    SetCurrentPageInActive();
                    CloseAllPopups();
                    loadedPage.OnOpen(objects);
                    currentPage = loadedPage;
                });
        } else {
            SetCurrentPageInActive();
            CloseAllPopups();
            loadedPage.OnOpen(objects);
            currentPage = loadedPage;
        }
    }

    public async UniTask OpenPopupAsync(VIEW_KEY key, params object[] objects) {
        var loadedPopup = await LoadViewAsync(key);

        popupStack.Push(loadedPopup);

        if (loadedPopup.IsAnimation) {
            loadedPopup.PlayOpenAnimation();
        }

        loadedPopup.OnOpen(objects);
    }

    private View LoadingPopup = null;


    public async UniTask OpenPageWithLoadingAsync(VIEW_KEY viewKey,
        params object[] args) {
        if (isTaskRunning) {
            return;
        }
        isTaskRunning = true;

        await InitializeLoading();
        OpenPageAsync(viewKey, args).Forget();

        isTaskRunning = false;
    }

    public async UniTask OpenPopupWithLoadingAsync(VIEW_KEY viewKey,
        params object[] args) {
        await InitializeLoading();
        await OpenPageAsync(viewKey, args);
    }

    private async UniTask InitializeLoading() {
        LoadingPopup = await LoadViewAsync(VIEW_KEY.POPUP_LOADING);

        if (LoadingPopup == null) {
            return;
        }

        LoadingPopup.Initialize();
    }

    public void OpenLoading(UniTask loadingTask, Action onComplete = null, Action onFailed = null) {
        object[] args = {loadingTask, onComplete, onFailed};

        LoadingPopup.OnOpen(args);
    }

    public void HideLoading() {
        LoadingPopup = null;
    }

    public void InitializeView(View view) {
        var model = view.GetComponent<Model>();
        var presenter = view.GetComponent<Presenter>();
        scope = LifetimeScope.Find<LifetimeScope>();
        scope.Container.InjectGameObject(view.gameObject);
        if (presenter == null || view == null) {
            Debug.LogError($"View error");
        }

        presenter.View = view;
        presenter.Model = model;

        view.Initialize();
        presenter.Initialize();
        presenter.SetCommonActions();
        if (model != null) {
            model.Initialize();
        }
    }

    public void CloseView(bool isRefreshPrevious = false) {
        if (popupStack.Count < 1) {
            ClosePage(isRefreshPrevious);
            return;
        }

        ClosePopup(isRefreshPrevious);
    }

    public void CloseAllViews() {
        foreach (var page in pageStack) {
            ReuseOrDestroyView(page);
        }

        foreach (var popup in popupStack) {
            ReuseOrDestroyView(popup);
        }

        pageStack.Clear();
        popupStack.Clear();

        if (currentPage == null) {
            return;
        }

        ReuseOrDestroyView(currentPage);
        currentPage = null;
    }

    public void DestroyView(VIEW_KEY key) {
        if (!views.ContainsKey(key)) {
            return;
        }
        views[key].Destroy();
        views.Remove(key);
    }

    private void ClosePage(bool isRefreshPrevious) {
        if (pageStack.Count < 1) {
            return;
        }

        var poppedPage = pageStack.Pop();
        poppedPage.Canvas.enabled = true;

        if (currentPage.IsAnimation) {
            Sequence closeSequence = DOTween.Sequence();

            closeSequence
                .Append(currentPage.PlayCloseAnimation())
                .OnComplete(() => {
                    currentPage.OnClose();
                    ReuseOrDestroyView(currentPage);
                    currentPage = poppedPage;
                    RefreshPreviousView(isRefreshPrevious);
                });
        } else {
            currentPage.OnClose();
            ReuseOrDestroyView(currentPage);
            currentPage = poppedPage;
            RefreshPreviousView(isRefreshPrevious);
        }
    }

    private void ClosePopup(bool isRefreshPrevious) {
        var currentPopup = popupStack.Pop();

        if (currentPopup.IsAnimation) {
            Sequence closeSequence = DOTween.Sequence();

            closeSequence
                .Append(currentPopup.PlayCloseAnimation())
                .OnComplete(() => {
                    currentPopup.OnClose();
                    ReuseOrDestroyView(currentPopup);
                });
        } else {
            currentPopup.OnClose();
            ReuseOrDestroyView(currentPopup);
        }
        
        if (popupStack.Count < 1) {
            if (isRefreshPrevious) {
                currentPage.OnRefresh();
            }
        } else {
            var poppedPopup = popupStack.Peek();

            if (isRefreshPrevious) {
                poppedPopup.OnRefresh();
            }
        }
    }

    public void CloseToast() {
        if (toastStack.Count == 0) {
            return;
        }

        var currentToast = toastStack.Pop();

        if (currentToast.IsAnimation) {
            Sequence closeSequence = DOTween.Sequence();

            closeSequence
                .Append(currentToast.PlayCloseAnimation())
                .OnComplete(() => {
                    currentToast.OnClose();
                    ReuseOrDestroyView(currentToast);
                });
        } else {
            currentToast.OnClose();
            ReuseOrDestroyView(currentToast);
        }

        toastStack.Clear();
    }

    private void ReuseOrDestroyView(View view) {
        if (view.IsReuse) {
            view.gameObject.SetActive(false);
        } else {
            view.Destroy();
        }
    }

    private void RefreshPreviousView(bool isRefresh) {
        if (currentPage.IsRefresh || isRefresh) {
            currentPage.OnRefresh();
        }
    }

}
