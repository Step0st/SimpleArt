using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class ContentNavigationController : MonoBehaviour
{
    public Action<SortType> OnSortClicked;
    
    [Header("Buttons")]
    [SerializeField] private CustomButton btn_sortAll;
    [SerializeField] private CustomButton btn_sortOdd;
    [SerializeField] private CustomButton btn_sortEven;
    
    [Header("Text References")]
    [SerializeField] private TextMeshProUGUI text_sortAll;
    [SerializeField] private TextMeshProUGUI text_sortOdd;
    [SerializeField] private TextMeshProUGUI text_sortEven;
    
    [Header("Visual Settings")]
    [SerializeField] private Color activeTextColor;
    [SerializeField] private Color inactiveTextColor;
    [SerializeField] private Image selectionBar;
    [SerializeField] private float slideDuration = 0.3f;
    [SerializeField] private Ease slideEase = Ease.OutCubic;
    
    private SortType currentSortType = SortType.ALL;
    private RectTransform[] buttonTransforms;
    
    public void Initialize() {
        buttonTransforms = new RectTransform[] {
            btn_sortAll.GetComponent<RectTransform>(),
            btn_sortOdd.GetComponent<RectTransform>(),
            btn_sortEven.GetComponent<RectTransform>()
        };
        
        btn_sortAll.onClick.AddListener(() => SetActiveSort(SortType.ALL));
        btn_sortOdd.onClick.AddListener(() => SetActiveSort(SortType.ODD));
        btn_sortEven.onClick.AddListener(() => SetActiveSort(SortType.EVEN));
        
        if (selectionBar != null && buttonTransforms[0] != null) {
            UpdateSelectionBarPosition(0);
        }
        
        UpdateTextColors(SortType.ALL);
    }
    
    private void SetActiveSort(SortType sortType) {
        if (currentSortType == sortType) return;
        currentSortType = sortType;
        UpdateVisuals(sortType);
        OnSortClicked?.Invoke(sortType);
    }
    
    private void UpdateVisuals(SortType sortType) {
        int buttonIndex = GetButtonIndexFromSortType(sortType);
        UpdateSelectionBarPosition(buttonIndex);
        UpdateTextColors(sortType);
    }
    
    private int GetButtonIndexFromSortType(SortType sortType) {
        switch (sortType) {
            case SortType.ALL: return 0;
            case SortType.ODD: return 1;
            case SortType.EVEN: return 2;
            default: return 0;
        }
    }
    
    private void UpdateSelectionBarPosition(int buttonIndex) {
        if (selectionBar == null || 
            buttonTransforms == null || 
            buttonIndex >= buttonTransforms.Length)
            return;
        
        var targetTransform = buttonTransforms[buttonIndex];
        if (targetTransform == null) return;
        
        selectionBar.rectTransform.DOAnchorPosX(
            targetTransform.anchoredPosition.x,
            slideDuration
        ).SetEase(slideEase);
        
        selectionBar.rectTransform.DOSizeDelta(
            new Vector2(targetTransform.rect.width, selectionBar.rectTransform.sizeDelta.y),
            slideDuration
        ).SetEase(slideEase);
    }
    
    private void UpdateTextColors(SortType activeSort) {
        if (text_sortAll != null) text_sortAll.color = inactiveTextColor;
        if (text_sortOdd != null) text_sortOdd.color = inactiveTextColor;
        if (text_sortEven != null) text_sortEven.color = inactiveTextColor;
        
        switch (activeSort)
        {
            case SortType.ALL:
                if (text_sortAll != null) text_sortAll.color = activeTextColor;
                break;
            case SortType.ODD:
                if (text_sortOdd != null) text_sortOdd.color = activeTextColor;
                break;
            case SortType.EVEN:
                if (text_sortEven != null) text_sortEven.color = activeTextColor;
                break;
        }
    }
    
    private void OnDestroy()
    {
        btn_sortAll.onClick.RemoveAllListeners();
        btn_sortOdd.onClick.RemoveAllListeners();
        btn_sortEven.onClick.RemoveAllListeners();
    }
}