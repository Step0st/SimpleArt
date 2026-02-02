using System;
using UnityEngine;
using UnityEngine.UI;

public class ContentNavigationController : MonoBehaviour{
    
    public Action<SortType> OnSortClicked;
    
    [SerializeField] private Button btn_sortAll;
    [SerializeField] private Button btn_sortOdd;
    [SerializeField] private Button btn_sortEven;

    public void Initialize() {
        btn_sortAll.onClick.AddListener(() => OnSortClicked(SortType.ALL));
        btn_sortOdd.onClick.AddListener(() => OnSortClicked(SortType.ODD));
        btn_sortEven.onClick.AddListener(() => OnSortClicked(SortType.EVEN));
    }
}
