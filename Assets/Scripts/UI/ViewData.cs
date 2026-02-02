using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(fileName = "New View List", menuName = "View/Create View List", order = 0)]
[InlineEditor]
[Serializable]
public class ViewData : ScriptableObject {
#if UNITY_EDITOR
    public List<string> KeyList => keyList;
    public List<AssetReferenceGameObject> ViewList => viewList;
#endif

    [PropertyOrder(5), PropertySpace(SpaceAfter = 5, SpaceBefore = 5)]
    [VerticalGroup("Real Data")]
    [BoxGroup("Real Data/Key")]
    [ListDrawerSettings(ShowFoldout = false, ShowIndexLabels = true)]
    [SerializeField]
    private List<string> keyList = new List<string>();

    [PropertyOrder(5), PropertySpace(SpaceAfter = 5, SpaceBefore = 5)]
    [BoxGroup("Real Data/View")]
    [ListDrawerSettings(ShowFoldout = false, ShowIndexLabels = true)]
    [SerializeField]
    private List<AssetReferenceGameObject> viewList = new List<AssetReferenceGameObject>();

    public AssetReferenceGameObject GetViewObject(VIEW_KEY key) {
        var index = keyList.IndexOf(key.ToString());
        return viewList[index];
    }
}