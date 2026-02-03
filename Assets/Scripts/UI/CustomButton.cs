using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;

[AddComponentMenu("UI/Custom Button", 30)] 
public class CustomButton : Button{
    [System.Serializable]
    public class AnimationSettings
    {
        public ButtonAnimationType animationType = ButtonAnimationType.ScaleDown;
        public float duration = 0.2f;
        public float scaleMultiplier = 0.95f;
        public AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    }

    [System.Serializable]
    public class SoundSettings
    {
        public ButtonSoundType soundType = ButtonSoundType.Click;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0.1f, 3f)] public float pitch = 1f;
    }

    [Header("Custom Button Settings")]
    [SerializeField] private SoundSettings soundSettings;
    [SerializeField] private AnimationSettings animationSettings;
    
    [Header("Events")]
    public UnityEvent onPointerDownEvent;
    public UnityEvent onPointerUpEvent;
    
    private Vector3 originalScale;
    private bool isAnimating = false;

    private static AudioClip clickSound;
    private static AudioClip confirmSound;
    private static AudioClip backSound;
    
    protected override void Awake() {
        base.Awake();
        originalScale = transform.localScale;
    }
    
    public override void OnPointerDown(PointerEventData eventData) {
        if (!IsActive() || !IsInteractable())
            return;
            
        base.OnPointerDown(eventData);
        if (animationSettings.animationType != ButtonAnimationType.None && !isAnimating)
            StartCoroutine(PlayAnimation());
        PlaySound();
        onPointerDownEvent?.Invoke();
    }

    public override void OnPointerUp(PointerEventData eventData) {
        base.OnPointerUp(eventData);
        onPointerUpEvent?.Invoke();
    }

    public override void OnPointerClick(PointerEventData eventData) {
        if (!IsActive() || !IsInteractable())
            return;
            
        base.OnPointerClick(eventData);
    }

    private void PlaySound()
    {
        if (soundSettings.soundType == ButtonSoundType.None)
            return;

        ButtonAudioManager.Instance?.PlaySound(
            soundSettings.soundType,
            soundSettings.volume,
            soundSettings.pitch
        );
    }

    private IEnumerator PlayAnimation() {
        if (isAnimating) yield break;
        
        isAnimating = true;
        
        switch (animationSettings.animationType) {
            case ButtonAnimationType.ScaleDown:
                yield return StartCoroutine(ScaleAnimation());
                break;
        }
        
        isAnimating = false;
    }

    private IEnumerator ScaleAnimation() {
        float elapsed = 0f;
        Vector3 targetScale = originalScale * animationSettings.scaleMultiplier;
        
        while (elapsed < animationSettings.duration / 2f) {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / (animationSettings.duration / 2f);
            t = animationSettings.curve.Evaluate(t);
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }
        
        elapsed = 0f;
        while (elapsed < animationSettings.duration / 2f) {
            elapsed += Time.unscaledDeltaTime;
            var t = elapsed / (animationSettings.duration / 2f);
            t = animationSettings.curve.Evaluate(t);
            transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }

        transform.localScale = originalScale;
    }
}

public enum ButtonAnimationType{
    None,
    ScaleDown
}