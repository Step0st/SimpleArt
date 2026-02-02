using System;
using UnityEngine;
using UnityEngine.UI;

public class View_Premium: View{

    public Action OnBackToLobby;
    
    [SerializeField] private Button btn_backToLobby;
    public override void Initialize() {
        btn_backToLobby.onClick.AddListener(() => { OnBackToLobby(); });
    }
    
}
