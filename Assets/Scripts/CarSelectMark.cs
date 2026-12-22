using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gold outline that pulses on the selected car card.
/// Used on every build, including phones.
/// </summary>
public class CarSelectMark : MonoBehaviour {
  private static readonly Color FrameColor =
      new Color(1f, 0.7647059f, 0f, 1f);
  private static Sprite _pixel;

  private RectTransform _frame;
  private Image[] _bars;

  /// <summary>
  /// Outlines one car card and clears the previous mark.
  /// button is the selected car, or null to clear.
  /// </summary>
  public static void Show(Button button) {
    CarSelectMark[] marks = Object.FindObjectsByType<CarSelectMark>(
        FindObjectsInactive.Include);
    for (int i = 0; i < marks.Length; i++) {
      marks[i].Apply(false);
    }
    if (button == null) {
      return;
    }

    CarSelectMark mark = button.GetComponent<CarSelectMark>();
    if (mark == null) {
      mark = button.gameObject.AddComponent<CarSelectMark>();
    }
    mark.Apply(true);
  }

  private void Update() {
    if (_frame == null || !_frame.gameObject.activeSelf) {
      return;
    }

    float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4.2f);
    float scale = 1f + 0.06f * wave;
    _frame.localScale = new Vector3(scale, scale, 1f);
    Color color = FrameColor;
    color.a = 0.62f + 0.38f * wave;
    for (int i = 0; i < _bars.Length; i++) {
      _bars[i].color = color;
    }
  }

  /// <summary>
  /// Shows or hides this card's frame. selected is true for
  /// the saved car.
  /// </summary>
  private void Apply(bool selected) {
    if (!selected) {
      if (_frame != null) {
        _frame.gameObject.SetActive(false);
      }
      return;
    }

    if (_frame == null) {
      BuildFrame();
    }
    _frame.gameObject.SetActive(true);
  }

  /// <summary>
  /// Builds a gold rectangle just outside the car card.
  /// </summary>
  private void BuildFrame() {
    GameObject root = new GameObject(
        "SelectFrame", typeof(RectTransform));
    root.transform.SetParent(transform, false);
    _frame = root.GetComponent<RectTransform>();
    _frame.anchorMin = Vector2.zero;
    _frame.anchorMax = Vector2.one;
    _frame.offsetMin = new Vector2(-6f, -6f);
    _frame.offsetMax = new Vector2(6f, 6f);

    AddEdge(new Vector2(0f, 1f), new Vector2(1f, 1f),
        new Vector2(0.5f, 1f), new Vector2(0f, 6f));
    AddEdge(new Vector2(0f, 0f), new Vector2(1f, 0f),
        new Vector2(0.5f, 0f), new Vector2(0f, 6f));
    AddEdge(new Vector2(0f, 0f), new Vector2(0f, 1f),
        new Vector2(0f, 0.5f), new Vector2(6f, 0f));
    AddEdge(new Vector2(1f, 0f), new Vector2(1f, 1f),
        new Vector2(1f, 0.5f), new Vector2(6f, 0f));
    _bars = _frame.GetComponentsInChildren<Image>();
  }

  /// <summary>
  /// Adds one edge of the selection frame. anchorMin and
  /// anchorMax pin the edge. pivot and size set its thickness.
  /// </summary>
  private void AddEdge(
      Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
      Vector2 size) {
    GameObject bar = new GameObject(
        "Edge", typeof(RectTransform), typeof(CanvasRenderer),
        typeof(Image));
    bar.transform.SetParent(_frame, false);
    RectTransform rect = bar.GetComponent<RectTransform>();
    rect.anchorMin = anchorMin;
    rect.anchorMax = anchorMax;
    rect.pivot = pivot;
    rect.sizeDelta = size;
    rect.anchoredPosition = Vector2.zero;

    Image image = bar.GetComponent<Image>();
    image.sprite = Pixel();
    image.color = FrameColor;
    image.raycastTarget = false;
  }

  /// <summary>
  /// Returns a 1 pixel white sprite for the frame edges.
  /// </summary>
  private static Sprite Pixel() {
    if (_pixel != null) {
      return _pixel;
    }

    Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
    tex.SetPixel(0, 0, Color.white);
    tex.Apply();
    tex.hideFlags = HideFlags.HideAndDontSave;
    _pixel = Sprite.Create(
        tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    _pixel.hideFlags = HideFlags.HideAndDontSave;
    return _pixel;
  }
}
