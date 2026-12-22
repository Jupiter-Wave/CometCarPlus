using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Keeps one looping music object across scenes. Web builds
/// wait for a click or tap because browsers block autoplay.
/// </summary>
public class BackgroundMusicPersist : MonoBehaviour {
  private AudioSource _backgroundMusic;
  private bool _started;
#if UNITY_WEBGL && !UNITY_EDITOR
  private bool _unlocked;
#endif

  /// <summary>
  /// Keeps one looping music object across scenes and drops extras.
  /// </summary>
  public void Awake() {
    _backgroundMusic = GetComponent<AudioSource>();
    int numberOfBackGroundMusicObjects =
        FindObjectsByType<BackgroundMusicPersist>().Length;

    // checks if object already exists in game so it doesn't duplicate background music
    if (numberOfBackGroundMusicObjects != 1) {
      Destroy(this.gameObject);
      return;
    }

    if (_backgroundMusic != null) {
      _backgroundMusic.playOnAwake = false;
      _backgroundMusic.enabled = true;
    }

    DontDestroyOnLoad(this.gameObject);
    AudioVolume.ApplyMusic();
#if !UNITY_WEBGL || UNITY_EDITOR
    TryPlay();
#endif
  }

  /// <summary>
  /// Starts music after a web gesture, once the clip is loaded.
  /// </summary>
  private void Update() {
#if UNITY_WEBGL && !UNITY_EDITOR
    if (_started) {
      return;
    }

    if (!_unlocked && HasGesture()) {
      _unlocked = true;
    }

    if (_unlocked) {
      TryPlay();
    }
#endif
  }

  /// <summary>
  /// Plays the looping track when the source and clip are ready.
  /// </summary>
  private void TryPlay() {
    if (_started || _backgroundMusic == null) {
      return;
    }

    AudioClip clip = _backgroundMusic.clip;
    if (clip != null &&
        clip.loadState == AudioDataLoadState.Loading) {
      return;
    }

    _backgroundMusic.Play();
    _started = _backgroundMusic.isPlaying;
  }

  /// <summary>
  /// Returns true on the first click, tap, or key press.
  /// </summary>
  private static bool HasGesture() {
    Mouse mouse = Mouse.current;
    if (mouse != null && mouse.leftButton.wasPressedThisFrame) {
      return true;
    }

    Touchscreen touch = Touchscreen.current;
    if (touch != null &&
        touch.primaryTouch.press.wasPressedThisFrame) {
      return true;
    }

    Keyboard keyboard = Keyboard.current;
    return keyboard != null &&
        keyboard.anyKey.wasPressedThisFrame;
  }
}
