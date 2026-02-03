using System;
using UnityEngine;
using UnityEngine.UI;

public class ContentCard : MonoBehaviour{
        
    [SerializeField] public Image img_cardImage;
    [SerializeField] public Image img_premiumIcon;
    [SerializeField] public GameObject go_placeholder;
    
    private bool isPremium;

    public bool IsPremium {
        get => isPremium;
        set => isPremium = value;
    }

    public void SetCardImage(Sprite sprite) {
        img_cardImage.sprite = sprite;
        SetPlaceholder(false);
    }
    
    public void SetPlaceholder(bool isActive) {
        go_placeholder.SetActive(isActive);
    }

    public void SetPremiumIcon(bool isActive) {
        img_premiumIcon.gameObject.SetActive(isActive);
    }
}
