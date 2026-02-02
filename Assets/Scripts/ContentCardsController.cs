using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContentCardsController : MonoBehaviour
{
    public Action<Sprite> OnCardClicked;
    [SerializeField] private ContentCard contentCard;
    [SerializeField] private Transform contentCardParent;
    [SerializeField] private GridLayoutGroup gridLayoutGroup;
    
    private Dictionary<int, ContentCard> contentCards = new Dictionary<int, ContentCard>();
    private int count = 0;

    public void Initialize() {
    }

    public void SpawnContentCards(List<Sprite> sprites) {
        
        foreach (var sprite in sprites)
        {
            var newContentCard = Instantiate(contentCard, contentCardParent);
            newContentCard.SetCardImage(sprite);
            Button cardButton = newContentCard.GetComponent<Button>();
            Debug.Log(" Card Button Created with sprite " + sprite.name);
            cardButton.onClick.AddListener(() => { OnCardClicked?.Invoke(sprite);});
            contentCards.Add(count, newContentCard);
            count++;
        }
    }
}
