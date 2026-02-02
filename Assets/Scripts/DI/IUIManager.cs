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
    void CloseView(bool isRefreshPrevious = false);
    void CloseAllViews();
    void DestroyView(VIEW_KEY key);
}