using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class View_Premium : View {
    public Action OnBackToLobby;
    public Action OnWeekSelected;
    public Action OnMonthSelected;
    public Action OnYearSelected;
    
    [Header("Visual Settings")]
    [SerializeField] private Color activeTextColor = Color.red;
    [SerializeField] private Color inactiveTextColor = Color.green;
    [SerializeField] private Sprite activeToggle;
    [SerializeField] private Sprite inactiveToggle;
    [SerializeField] private CustomButton btn_backToLobby;
    [SerializeField] private CustomButton btn_optionWeek;
    [SerializeField] private CustomButton btn_optionMonth;
    [SerializeField] private CustomButton btn_optionYear;
    [SerializeField] private TextMeshProUGUI txt_priceWeek;
    [SerializeField] private TextMeshProUGUI txt_priceMonth;
    [SerializeField] private TextMeshProUGUI txt_benefitMonth;
    [SerializeField] private TextMeshProUGUI txt_priceYear;
    [SerializeField] private TextMeshProUGUI txt_benefitYear;
    [SerializeField] private Image img_toggleWeek;
    [SerializeField] private Image img_toggleMonth;
    [SerializeField] private Image img_toggleYear;
    private const float BENEFIT_TEXT_ALFA = 0.8f;
    
    public override void Initialize() {
        btn_backToLobby.onClick.AddListener(() => OnBackToLobby?.Invoke());
        btn_optionWeek.onClick.AddListener(() => OnWeekSelected?.Invoke());
        btn_optionMonth.onClick.AddListener(() => OnMonthSelected?.Invoke());
        btn_optionYear.onClick.AddListener(() => OnYearSelected?.Invoke());
    }

    public void SetSelectedOption(PremiumType type) {
        UpdateOptionVisual(txt_priceWeek, img_toggleWeek, false);
        UpdateOptionVisual(txt_priceMonth, img_toggleMonth, false, txt_benefitMonth);
        UpdateOptionVisual(txt_priceYear, img_toggleYear, false, txt_benefitYear);
        switch (type) {
            case PremiumType.WEEK:
                UpdateOptionVisual(txt_priceWeek, img_toggleWeek, true);
                break;
            case PremiumType.MONTH:
                UpdateOptionVisual(txt_priceMonth, img_toggleMonth, true, txt_benefitMonth);
                break;
            case PremiumType.YEAR: 
                UpdateOptionVisual(txt_priceYear, img_toggleYear, true, txt_benefitYear);
                break;
        }
        
    }
    
    private void UpdateOptionVisual(TextMeshProUGUI text, Image toggle, bool isActive, TextMeshProUGUI additionalText = null) {
        text.color = isActive ? activeTextColor : inactiveTextColor;
        toggle.sprite = isActive ? activeToggle : inactiveToggle;
        if (additionalText != null) {
            additionalText.color = isActive ? activeTextColor : inactiveTextColor;
            additionalText.alpha = BENEFIT_TEXT_ALFA;
        }
    }
}