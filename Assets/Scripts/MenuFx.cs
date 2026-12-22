using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Hover, click blip, and a short scale pop for menu buttons.
/// Web builds and the editor have a pointer. Phone builds skip
/// this and keep the car outline only.
/// </summary>
public class MenuFx : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerClickHandler {
  private const float HoverScale = 1.08f;
  private static readonly Color HoverTint =
      new Color(1f, 0.86f, 0.35f, 1f);

  private static AudioSource _blips;
  private static AudioClip _hoverClip;
  private static AudioClip _clickClip;

  private Vector3 _baseScale = Vector3.one;
  private Button _button;
  private Image _image;
  private Color _imageColor = Color.white;
  private Text[] _labels;
  private Color[] _labelColors;
  private bool _hovering;
  private bool _punching;
  private bool _tinted;

  /// <summary>
  /// Adds pointer feedback when this build has a mouse.
  /// button is the menu button to decorate.
  /// </summary>
  public static void Bind(Button button) {
    if (button == null || !PointerFeedback) {
      return;
    }
    if (button.GetComponent<MenuFx>() == null) {
      button.gameObject.AddComponent<MenuFx>();
    }
  }

  /// <summary>
  /// True on web builds and in the editor.
  /// </summary>
  private static bool PointerFeedback {
    get {
      return Application.isEditor
          || Application.platform == RuntimePlatform.WebGLPlayer;
    }
  }

  private void Awake() {
    _baseScale = transform.localScale;
    _button = GetComponent<Button>();
    _image = GetComponent<Image>();
  }

  private void OnDisable() {
    _hovering = false;
    _punching = false;
    if (_baseScale != Vector3.zero) {
      transform.localScale = _baseScale;
    }
    if (_tinted) {
      Tint(false);
      _tinted = false;
    }
  }

  /// <summary>
  /// Grows the button, tints light text, and plays a blip.
  /// eventData is the pointer that entered.
  /// </summary>
  public void OnPointerEnter(PointerEventData eventData) {
    if (!CanHover()) {
      return;
    }
    _hovering = true;
    if (!_tinted) {
      CacheColors();
    }
    transform.localScale = _baseScale * HoverScale;
    Tint(true);
    _tinted = true;
    Play(false);
  }

  /// <summary>
  /// Restores the button after the pointer leaves.
  /// eventData is the pointer that exited.
  /// </summary>
  public void OnPointerExit(PointerEventData eventData) {
    _hovering = false;
    if (!_punching) {
      transform.localScale = _baseScale;
    }
    Tint(false);
    _tinted = false;
  }

  /// <summary>
  /// Plays a higher blip and a short scale pop.
  /// eventData is the pointer that clicked.
  /// </summary>
  public void OnPointerClick(PointerEventData eventData) {
    if (!CanHover()) {
      return;
    }
    Play(true);
    if (!isActiveAndEnabled) {
      return;
    }
    StopAllCoroutines();
    StartCoroutine(Punch());
  }

  /// <summary>
  /// True when hover feedback should run for this button.
  /// </summary>
  private bool CanHover() {
    return PointerFeedback
        && (_button == null || _button.interactable);
  }

  /// <summary>
  /// Stores the colors to restore after a hover.
  /// </summary>
  private void CacheColors() {
    if (_image != null) {
      _imageColor = _image.color;
    }
    _labels = GetComponentsInChildren<Text>(true);
    _labelColors = new Color[_labels.Length];
    for (int i = 0; i < _labels.Length; i++) {
      _labelColors[i] = _labels[i].color;
    }
  }

  /// <summary>
  /// Tints near-white labels gold while hovered.
  /// hover is true while the pointer is over the button.
  /// </summary>
  private void Tint(bool hover) {
    if (_labels == null) {
      return;
    }
    for (int i = 0; i < _labels.Length; i++) {
      if (_labels[i] == null) {
        continue;
      }
      Color color = _labelColors[i];
      bool light = color.r > 0.85f && color.g > 0.85f
          && color.b > 0.85f;
      _labels[i].color = hover && light ? HoverTint : color;
    }
    if (_image != null && _imageColor.a > 0.2f) {
      _image.color = hover
          ? Color.Lerp(_imageColor, HoverTint, 0.35f)
          : _imageColor;
    }
  }

  /// <summary>
  /// Pops the button scale, then settles on hover or rest.
  /// </summary>
  private IEnumerator Punch() {
    _punching = true;
    float duration = 0.16f;
    float elapsed = 0f;
    while (elapsed < duration) {
      elapsed += Time.unscaledDeltaTime;
      float u = Mathf.Clamp01(elapsed / duration);
      float bump = Mathf.Sin(u * Mathf.PI);
      float scale = (_hovering ? HoverScale : 1f) + 0.1f * bump;
      transform.localScale = _baseScale * scale;
      yield return null;
    }
    _punching = false;
    transform.localScale =
        _baseScale * (_hovering ? HoverScale : 1f);
  }

  /// <summary>
  /// Plays a short square-wave blip. click is true for the
  /// higher confirm tone.
  /// </summary>
  private static void Play(bool click) {
    EnsureAudio();
    _blips.volume = PlayerPrefManager.GetSfxVolume();
    _blips.PlayOneShot(click ? _clickClip : _hoverClip);
  }

  /// <summary>
  /// Creates the shared blip source and clips once.
  /// </summary>
  private static void EnsureAudio() {
    if (_blips != null) {
      return;
    }

    GameObject host = new GameObject("MenuBlips");
    Object.DontDestroyOnLoad(host);
    _blips = host.AddComponent<AudioSource>();
    _blips.playOnAwake = false;
    _blips.spatialBlend = 0f;
    _hoverClip = MakeBlip("MenuHover", 880f, 1320f, 0.045f);
    _clickClip = MakeBlip("MenuClick", 520f, 1040f, 0.07f);
  }

  /// <summary>
  /// Builds a quiet square-wave clip. name is the clip name.
  /// startHz and endHz sweep the pitch. seconds is the length.
  /// </summary>
  private static AudioClip MakeBlip(
      string name, float startHz, float endHz, float seconds) {
    const int rate = 22050;
    int count = Mathf.CeilToInt(rate * seconds);
    float[] data = new float[count];
    float phase = 0f;
    for (int i = 0; i < count; i++) {
      float t = i / (float)Mathf.Max(1, count - 1);
      float hz = Mathf.Lerp(startHz, endHz, t);
      phase += hz / rate;
      float wave = (phase % 1f) < 0.5f ? 1f : -1f;
      float env = Mathf.Sin(t * Mathf.PI);
      data[i] = wave * env * 0.12f;
    }

    AudioClip clip = AudioClip.Create(name, count, 1, rate, false);
    clip.SetData(data, 0);
    return clip;
  }
}
