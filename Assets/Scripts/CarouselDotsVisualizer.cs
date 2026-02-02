using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CarouselDotsVisualizer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform dotsContainer;
    [SerializeField] private Image dotPrefab;
    
    [Header("Visual Settings")]
    [SerializeField] private Sprite activeDotSprite;
    [SerializeField] private Sprite inactiveDotSprite;
    
    private List<Image> dots = new List<Image>();
    private int currentActiveIndex = 0;
    
    public void Initialize(int totalDots) {
        ClearDots();
        CreateDots(totalDots);
        SetActiveDot(0);
    }
    
    private void CreateDots(int count) {
        for (int i = 0; i < count; i++) {
            var dotImage = Instantiate(dotPrefab, dotsContainer);
            dotImage.gameObject.name = $"Dot_{i}";
            dotImage.sprite = inactiveDotSprite;

            dots.Add(dotImage);
        }
    }
    
    private void ClearDots() {
        foreach (Transform child in dotsContainer) {
            Destroy(child.gameObject);
        }
        dots.Clear();
        currentActiveIndex = 0;
    }
    
    public void SetActiveDot(int index) {
        if (index < 0 || index >= dots.Count) {
            Debug.Log("Index is out of range");
            return;
        }
        
        DeactivateDot(currentActiveIndex);
        ActivateDot(index);
        currentActiveIndex = index;
    }
    
    private void ActivateDot(int index) {
        var dot = dots[index];
        dot.sprite = activeDotSprite;
        
    }
    
    private void DeactivateDot(int index) {
        var dot = dots[index];
        dot.sprite = inactiveDotSprite;
    }
}