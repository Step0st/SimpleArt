using System;
using UnityEngine;
using UnityEngine.UI;

public class ContentCard : MonoBehaviour{
        
    [SerializeField] public Image img_cardImage;
    [SerializeField] public Image img_premiumIcon;
    
    private bool isPremium;

    public bool IsPremium
    {
        get => isPremium;
        set => isPremium = value;
    }

    public void SetCardImage(Sprite sprite) {
        img_cardImage.sprite = sprite;
    }

    public void SetPremiumIcon(bool isActive) {
        img_premiumIcon.gameObject.SetActive(isActive);
    }
}
