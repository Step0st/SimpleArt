using UnityEngine;

public class Model_ImagePreview: Model{
    
    private Sprite spriteForPreview;

    public Sprite SpriteForPreview {
        get => spriteForPreview;
        set => spriteForPreview = value;
    }

    public override void Initialize() {
    }
}