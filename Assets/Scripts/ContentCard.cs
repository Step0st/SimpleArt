using UnityEngine;
using UnityEngine.UI;

public class ContentCard : MonoBehaviour{
        
    [SerializeField] public Image cardImage;

    public void SetCardImage(Sprite sprite) {
        cardImage.sprite = sprite;
    }
}
