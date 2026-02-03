using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class Presenter_Lobby : Presenter{
    private View_Lobby view_lobby;
    public override View View {
        get => view_lobby;
        set => view_lobby = value as View_Lobby;
    }

    private Model_Lobby model_lobby;
    public override Model Model {
        get => model_lobby;
        set => model_lobby = value as Model_Lobby;
    }

    [Header("Controllers")]
    [SerializeField] private SlideCarouselController slideCarrouselController;
    [SerializeField] private ContentNavigationController contentNavigationController;

    [Header("Cards")]
    [SerializeField] private ContentCard contentCardPrefab;
    [SerializeField] private Transform contentCardParent;
    [SerializeField] private GridLayoutGroup gridLayoutGroup;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Config")]
    [SerializeField] private int eachCardIsPremium = 4;
    [SerializeField] private int batchSizeMobile = 10;
    [SerializeField] private int batchSizeTablet = 16;
    [SerializeField] private int phoneColumns = 2;
    [SerializeField] private int tabletColumns = 3;

    private SortType currentSort = SortType.ALL;
    private Dictionary<int, ContentCard> contentCards = new();
    private int nextSpawnIndex = 1;
    private bool reachedEnd = false;
    private int batchSize;
    private bool isTablet;
    

    public override void Initialize() {}

    protected override void OnOpen(object[] objects) {
        ConfigureDeviceType();
        slideCarrouselController.Initialize();
        contentNavigationController.Initialize();

        scrollRect.onValueChanged.AddListener(OnScroll);
        contentNavigationController.OnSortClicked += OnSortChanged;
        SpawnNextBatch();
    }

    private void ConfigureDeviceType() {
        isTablet = DeviceTypeDetector.GetDeviceType() == DeviceType.Tablet;
        ConfigureGridColumns(); 
        batchSize = isTablet ? batchSizeTablet : batchSizeMobile;
    }

    private void ConfigureGridColumns() {
        if (gridLayoutGroup == null)
            return;

        int columns = isTablet ? tabletColumns : phoneColumns;

        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayoutGroup.constraintCount = columns;

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            contentCardParent as RectTransform
        );
    }


    protected override void OnClose() {
        scrollRect.onValueChanged.RemoveListener(OnScroll);
        contentNavigationController.OnSortClicked -= OnSortChanged;
        ClearCards();
        model_lobby.CancelAll();
    }
    
    private void OnScroll(Vector2 pos) {
        if (pos.y <= 0.2f) {
            SpawnNextBatch();
        }
    }
    
    private void OnSortChanged(SortType sortType) {
        currentSort = sortType;
        ApplyFilterToExistingCards();
    }
    
    private void ApplyFilterToExistingCards() {
        foreach (var kvp in contentCards) {
            int index = kvp.Key;
            var card = kvp.Value;

            if (card == null) continue;

            bool shouldShow = IsIndexAllowedByFilter(index);
            card.gameObject.SetActive(shouldShow);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            contentCardParent as RectTransform
        );
    }
    
    private bool IsIndexAllowedByFilter(int index) {
        switch (currentSort) {
            case SortType.ALL:
                return true;
            case SortType.ODD:
                return index % 2 != 0;
            case SortType.EVEN:
                return index % 2 == 0;
            default:
                return true;
        }
    }
    
    private void SpawnNextBatch() {
        if (reachedEnd)
            return;

        SpawnEmptyCards(nextSpawnIndex, batchSize);
        nextSpawnIndex += batchSize;
    }
    
    private void SpawnEmptyCards(int startIndex, int count) {
        for (int i = startIndex; i < startIndex + count; i++) {
            if (contentCards.ContainsKey(i))
                continue;

            var card = Instantiate(contentCardPrefab, contentCardParent);
            card.SetPlaceholder(true);
            card.SetPremiumIcon(false);

            SetupPremium(card, i);
            bool shouldShow = IsIndexAllowedByFilter(i);
            card.gameObject.SetActive(shouldShow);
            contentCards.Add(i, card);

            FillCardAsync(i, card).Forget();
        }
    }
    
    private async UniTaskVoid FillCardAsync(int index, ContentCard card) {
        var sprite = await model_lobby.GetSpriteAsync(index);

        if (sprite == null) {
            reachedEnd = true;
            Destroy(card.gameObject);
            contentCards.Remove(index);
            return;
        }

        card.SetCardImage(sprite);
        SetupButton(card, sprite);
    }
    
    private void SetupPremium(ContentCard card, int index) {
        bool isPremium = index % eachCardIsPremium == 0;

        card.IsPremium = isPremium;
        card.SetPremiumIcon(isPremium);
    }
    
    private void SetupButton(ContentCard card, Sprite sprite) {
        var button = card.GetComponent<CustomButton>();
        button.onClick.RemoveAllListeners();

        if (card.IsPremium)
            button.onClick.AddListener(() => OpenPremiumPopup(sprite));
        else
            button.onClick.AddListener(() => OpenPreviewPopup(sprite));
    }
    
    private void OpenPreviewPopup(Sprite sprite) {
        uiManager.OpenPopupAsync(VIEW_KEY.POPUP_PREVIEW, sprite);
    }

    private void OpenPremiumPopup(Sprite sprite) {
        uiManager.OpenPopupAsync(VIEW_KEY.POPUP_PREMIUM, sprite);
    }
    
    private void ClearCards() {
        foreach (var kvp in contentCards) {
            if (kvp.Value != null)
                Destroy(kvp.Value.gameObject);
        }
        contentCards.Clear();
        nextSpawnIndex = 1;
    }
}
