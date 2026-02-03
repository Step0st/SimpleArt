using System.Collections.Generic;
using UnityEngine;

public class ButtonAudioManager : MonoBehaviour
{
    public static ButtonAudioManager Instance { get; private set; }
    private AudioSource _audioSource;
    private readonly Dictionary<ButtonSoundType, AudioClip> _clips = new();

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        InitializeAudioSource();
        LoadClips();
    }

    private void InitializeAudioSource() {
        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _audioSource.volume = 0.4f;
    }

    private void LoadClips() {
        _clips[ButtonSoundType.Click]   = Resources.Load<AudioClip>("Sounds/ui_sfx_click");
        _clips[ButtonSoundType.Confirm] = Resources.Load<AudioClip>("Sounds/ui_sfx_confirm");
        _clips[ButtonSoundType.Back]    = Resources.Load<AudioClip>("Sounds/ui_sfx_back");
    }

    public void PlaySound(ButtonSoundType type, float volume = 1f, float pitch = 1f) {
        if (type == ButtonSoundType.None)
            return;

        if (!_clips.TryGetValue(type, out var clip) || clip == null)
            return;

        _audioSource.pitch = pitch;
        _audioSource.PlayOneShot(clip, volume);
    }

    public void SetVolume(float volume) {
        _audioSource.volume = volume;
    }

    public void ToggleMute(bool mute)
   {
        _audioSource.mute = mute;
    }
}

public enum ButtonSoundType{
    None,
    Click,
    Confirm,
    Back
}