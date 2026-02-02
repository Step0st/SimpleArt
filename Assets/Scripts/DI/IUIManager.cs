using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public interface IUIManager
{
    Transform ViewParent { get; }
    void CloseAllPopups();
    UniTask<View> LoadViewAsync(VIEW_KEY key);
    UniTask OpenPageAsync(VIEW_KEY key, params object[] objects);
    UniTask OpenPopupAsync(VIEW_KEY key, params object[] objects);
    UniTask OpenPageWithLoadingAsync(VIEW_KEY viewKey, params object[] args);
    UniTask OpenPopupWithLoadingAsync(VIEW_KEY viewKey, params object[] args);
    void OpenLoading(UniTask loadingTask, Action OnComplete = null, Action OnFailed = null);
    void HideLoading();
    void CloseView(bool isRefreshPrevious = false);
    void CloseAllViews();
    void DestroyView(VIEW_KEY key);
}