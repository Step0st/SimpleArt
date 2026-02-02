using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContentCardsController : MonoBehaviour
{
    public Action<Sprite> OnNormalCardClicked;
    public Action<Sprite> OnPremiumCardClicked;
    [SerializeField] private ContentCard contentCard;
    [SerializeField] private Transform contentCardParent;
    [SerializeField] private GridLayoutGroup gridLayoutGroup;
    
    private Dictionary<int, ContentCard> contentCards = new Dictionary<int, ContentCard>();
    private int count = 1;

    public void Initialize() {
    }

    public void SpawnContentCards(List<Sprite> sprites, int eachCardIsPremium) {
        
        foreach (var sprite in sprites) {
            var newContentCard = Instantiate(contentCard, contentCardParent);
            newContentCard.SetCardImage(sprite);
            Button cardButton = newContentCard.GetComponent<Button>();
            contentCards.Add(count, newContentCard);

            if (count % eachCardIsPremium == 0) {
                newContentCard.IsPremium = true;
                newContentCard.SetPremiumIcon(true);
                cardButton.onClick.AddListener(() => { OnPremiumCardClicked?.Invoke(sprite);});
            }
            else {
                newContentCard.IsPremium = false;
                newContentCard.SetPremiumIcon(false);
                cardButton.onClick.AddListener(() => { OnNormalCardClicked?.Invoke(sprite);});
            }
            count++;
        }
    }
}
