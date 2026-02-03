using System;
using UnityEngine;
using UnityEngine.UI;

public class View_ImagePreview: View{

    public Action OnBackToLobby;
    
    [SerializeField] private Image img_previewImage;
    [SerializeField] private CustomButton btn_backToLobby;
    public override void Initialize() {
        btn_backToLobby.onClick.AddListener(() => { OnBackToLobby(); });
    }

    public void SetImage(Sprite sprite) {
        img_previewImage.sprite = sprite;
    }
}
