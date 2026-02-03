using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;
using UnityEngine.EventSystems;

public class SlideCarouselController : MonoBehaviour, IBeginDragHandler, IEndDragHandler{
    [Header("Banners")]
    [SerializeField] private BannersData bannersData;
    [Header("References")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform content;
    [SerializeField] private HorizontalLayoutGroup layoutGroup;
    
    [Header("Dots Indicator")]
    [SerializeField] private CarouselDotsVisualizer dotsVisualizer;
    
    [Header("Settings")]
    [SerializeField] private float autoScrollInterval = 5f;
    [SerializeField] private float scrollDuration = 0.5f;
    [SerializeField] private Ease scrollEase = Ease.OutCubic;
    
    private GameObject[] banners;
    private CancellationTokenSource autoScrollCTS;
    private bool isDragging = false;
    private int currentSlideIndex = 0;
    private int totalSlides = 0;
    
    
    public void Initialize() {
        banners = bannersData.banners;
        totalSlides = banners.Length;
        InitializeBanners();
        if (totalSlides == 0) {
            Debug.LogError("No slides found in BannersData!");
            return;
        }
        
        dotsVisualizer.Initialize(totalSlides);
        scrollRect.onValueChanged.AddListener(OnScrollValueChanged);
        SetSlide(0, false);
        
        StartAutoScroll();
    }
    
    private void InitializeBanners() {
        foreach (var banner in banners) {
            GameObject bannerInstance = Instantiate(banner, content);
            RectTransform scrollRectTransform = scrollRect.GetComponent<RectTransform>();
            float scrollRectWidth = scrollRectTransform.rect.width;
            RectTransform bannerRect = bannerInstance.GetComponent<RectTransform>();
            bannerRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, scrollRectWidth);
        }
    }

    private void SetSlide(int index, bool animate = true) {
        if (index < 0 || index >= totalSlides) return;
        
        currentSlideIndex = index;
        StopAutoScroll();
        
        float targetNormalizedPositionX = (float)index / (totalSlides - 1);

        if (animate) {
            DOTween.To(
                () => scrollRect.horizontalNormalizedPosition,
                x => scrollRect.horizontalNormalizedPosition = x,
                targetNormalizedPositionX,
                scrollDuration
            ).SetEase(scrollEase)
             .OnComplete(() => {
                 dotsVisualizer.SetActiveDot(currentSlideIndex);
                 StartAutoScroll();
             });
        }
        else {
            scrollRect.horizontalNormalizedPosition = targetNormalizedPositionX;
            dotsVisualizer.SetActiveDot(currentSlideIndex);
            StartAutoScroll();
        }
    }
    
    private async void StartAutoScroll() {
        autoScrollCTS?.Cancel();
        autoScrollCTS = new CancellationTokenSource();
        
        try {
            while (!autoScrollCTS.Token.IsCancellationRequested) {
                await UniTask.Delay(TimeSpan.FromSeconds(autoScrollInterval), 
                    cancellationToken: autoScrollCTS.Token);
                
                if (!isDragging) {
                    int nextIndex = (currentSlideIndex + 1) % totalSlides;
                    SetSlide(nextIndex);
                }
            }
        }
        catch (OperationCanceledException) {
        }
    }
    
    private void StopAutoScroll() {
        autoScrollCTS?.Cancel();
    }
    
    private void OnScrollValueChanged(Vector2 value) {
        float position = scrollRect.horizontalNormalizedPosition;
        float slideStep = 1f / (totalSlides - 1);
        int newIndex = Mathf.RoundToInt(position / slideStep);
        newIndex = Mathf.Clamp(newIndex, 0, totalSlides - 1);
        
        if (newIndex != currentSlideIndex) {
            currentSlideIndex = newIndex;
            dotsVisualizer.SetActiveDot(currentSlideIndex);
        }
    }
    
    public void OnBeginDrag(PointerEventData eventData) {
        isDragging = true;
        StopAutoScroll();
    }
    
    public void OnEndDrag(PointerEventData eventData) {
        isDragging = false;
        SetSlide(currentSlideIndex);
    }
    
    private void OnDestroy() {
        StopAutoScroll();
        scrollRect.onValueChanged.RemoveListener(OnScrollValueChanged);
    }
}