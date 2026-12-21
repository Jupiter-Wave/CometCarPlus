using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows a small pixel warning on the screen edge a meteor
/// is approaching from. The mark flashes faster as the meteor
/// gets closer, then disappears once the meteor is visible.
/// </summary>
public class MeteorWarning : MonoBehaviour {
  private const float MarkSize = 46f;
  private const float FarOutside = 1.6f;

  private struct Alert {
    public Transform Meteor;
    public RectTransform Mark;
    public CanvasGroup Group;
  }

  private static MeteorWarning _instance;
  private readonly List<Alert> _alerts = new List<Alert>();
  private RectTransform _layer;
  private Sprite _sprite;

  /// <summary>
  /// Starts a warning for a spawned meteor. meteor is the
  /// new instance. Meteors already on screen are ignored.
  /// </summary>
  public static void Track(GameObject meteor) {
    if (meteor == null) {
      return;
    }

    if (GameManager.gm != null && GameManager.gm.gameIsOver) {
      return;
    }

    Instance().Watch(meteor);
  }

  /// <summary>
  /// Returns the scene warning manager, creating it if needed.
  /// </summary>
  private static MeteorWarning Instance() {
    if (_instance != null) {
      return _instance;
    }

    GameObject host = new GameObject("MeteorWarning");
    _instance = host.AddComponent<MeteorWarning>();
    return _instance;
  }

  /// <summary>
  /// Adds a warning unless the meteor is already visible.
  /// meteor is the spawned object.
  /// </summary>
  private void Watch(GameObject meteor) {
    Camera cam = Camera.main;
    if (cam != null && IsVisible(meteor, cam)) {
      return;
    }

    EnsureLayer();
    if (_layer == null) {
      return;
    }

    Alert alert = new Alert();
    alert.Meteor = meteor.transform;
    alert.Mark = CreateMark();
    alert.Group = alert.Mark.GetComponent<CanvasGroup>();
    _alerts.Add(alert);
  }

  void Update() {
    Camera cam = Camera.main;
    if (cam == null) {
      return;
    }

    bool gameOver = GameManager.gm != null && GameManager.gm.gameIsOver;
    for (int i = _alerts.Count - 1; i >= 0; i--) {
      Alert alert = _alerts[i];
      if (gameOver || alert.Meteor == null
          || IsVisible(alert.Meteor.gameObject, cam)) {
        RemoveAt(i);
        continue;
      }

      Place(alert, cam);
    }
  }

  /// <summary>
  /// Moves one mark to the screen edge facing its meteor
  /// and flashes it faster as that meteor closes in.
  /// alert is the tracked pair. cam is the game camera.
  /// </summary>
  private void Place(Alert alert, Camera cam) {
    Vector3 vp = cam.WorldToViewportPoint(alert.Meteor.position);
    float outside = Outside(vp);
    bool show = outside <= FarOutside && vp.z > 0f;
    alert.Mark.gameObject.SetActive(show);
    if (!show) {
      return;
    }

    Vector2 edge = EdgePoint(vp);
    alert.Mark.anchorMin = edge;
    alert.Mark.anchorMax = edge;

    float closeness = 1f - Mathf.Clamp01(outside / FarOutside);
    float hz = Mathf.Lerp(1.4f, 6.5f, closeness);
    float wave = Mathf.Abs(Mathf.Sin(Time.time * hz * Mathf.PI));
    alert.Group.alpha = Mathf.Lerp(0.35f, 1f, wave);
    float scale = Mathf.Lerp(0.94f, 1.06f, wave);
    alert.Mark.localScale = new Vector3(scale, scale, 1f);
  }

  /// <summary>
  /// Returns the inset viewport point on the edge toward
  /// vp. vp is the meteor in viewport space.
  /// </summary>
  private static Vector2 EdgePoint(Vector3 vp) {
    Vector2 fromCenter = new Vector2(vp.x - 0.5f, vp.y - 0.5f);
    float dominant = Mathf.Max(
        Mathf.Abs(fromCenter.x), Mathf.Abs(fromCenter.y));
    if (dominant < 0.001f) {
      fromCenter = Vector2.up;
      dominant = 0.5f;
    }

    Vector2 edge = new Vector2(0.5f, 0.5f) + fromCenter / (dominant * 2f);
    edge = Vector2.Lerp(new Vector2(0.5f, 0.5f), edge, 0.9f);
    edge.x = Mathf.Clamp(edge.x, 0.05f, 0.95f);
    edge.y = Mathf.Clamp(edge.y, 0.04f, 0.96f);
    // The score fills the top of the screen. Keep marks
    // that would land on it just under the digits.
    if (edge.y > 0.82f) {
      edge.y = 0.8f;
    }
    return edge;
  }

  /// <summary>
  /// Returns how far vp sits outside the viewport, in
  /// viewport units. vp is a WorldToViewportPoint result.
  /// Zero means the point is inside.
  /// </summary>
  private static float Outside(Vector3 vp) {
    float ox = Mathf.Max(-vp.x, vp.x - 1f, 0f);
    float oy = Mathf.Max(-vp.y, vp.y - 1f, 0f);
    return Mathf.Max(ox, oy);
  }

  /// <summary>
  /// Returns true when any of the meteor sprite is inside
  /// the camera view. meteor is the instance. cam is the
  /// game camera.
  /// </summary>
  private static bool IsVisible(GameObject meteor, Camera cam) {
    SpriteRenderer renderer = meteor.GetComponent<SpriteRenderer>();
    if (renderer == null) {
      Vector3 point = cam.WorldToViewportPoint(meteor.transform.position);
      return point.z > 0f && Outside(point) <= 0f;
    }

    Bounds bounds = renderer.bounds;
    Vector3 a = cam.WorldToViewportPoint(bounds.min);
    Vector3 b = cam.WorldToViewportPoint(bounds.max);
    float minX = Mathf.Min(a.x, b.x);
    float maxX = Mathf.Max(a.x, b.x);
    float minY = Mathf.Min(a.y, b.y);
    float maxY = Mathf.Max(a.y, b.y);
    return a.z > 0f && maxX > 0f && minX < 1f && maxY > 0f && minY < 1f;
  }

  /// <summary>
  /// Creates the full-screen warning layer under the game UI.
  /// </summary>
  private void EnsureLayer() {
    if (_layer != null) {
      return;
    }

    GameObject canvasObject = GameObject.Find("UI Canvas");
    if (canvasObject == null) {
      return;
    }

    GameObject layer = new GameObject(
        "MeteorWarnings", typeof(RectTransform));
    layer.transform.SetParent(canvasObject.transform, false);
    _layer = layer.GetComponent<RectTransform>();
    _layer.anchorMin = Vector2.zero;
    _layer.anchorMax = Vector2.one;
    _layer.offsetMin = Vector2.zero;
    _layer.offsetMax = Vector2.zero;
    Transform score = canvasObject.transform.Find("Score");
    int index = score != null ? score.GetSiblingIndex() + 1 : 0;
    _layer.SetSiblingIndex(index);
    _sprite = CreateSprite();
  }

  /// <summary>
  /// Creates one warning image. Returns its rect.
  /// </summary>
  private RectTransform CreateMark() {
    GameObject mark = new GameObject(
        "MeteorAlert", typeof(RectTransform), typeof(CanvasRenderer),
        typeof(Image), typeof(CanvasGroup));
    mark.transform.SetParent(_layer, false);

    RectTransform rect = mark.GetComponent<RectTransform>();
    rect.pivot = new Vector2(0.5f, 0.5f);
    rect.sizeDelta = new Vector2(MarkSize, MarkSize);
    rect.anchoredPosition = Vector2.zero;

    Image image = mark.GetComponent<Image>();
    image.sprite = _sprite;
    image.raycastTarget = false;
    image.preserveAspect = true;
    return rect;
  }

  /// <summary>
  /// Drops one warning and destroys its mark. index is the
  /// alert list position.
  /// </summary>
  private void RemoveAt(int index) {
    Alert alert = _alerts[index];
    if (alert.Mark != null) {
      Destroy(alert.Mark.gameObject);
    }

    _alerts.RemoveAt(index);
  }

  /// <summary>
  /// Builds a point-filtered red circle with a pixel "!".
  /// Returns the sprite used by every warning.
  /// </summary>
  private static Sprite CreateSprite() {
    const int size = 16;
    Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
    tex.filterMode = FilterMode.Point;
    tex.wrapMode = TextureWrapMode.Clamp;

    Color clear = new Color(0f, 0f, 0f, 0f);
    Color red = new Color(0.86f, 0.1f, 0.08f, 1f);
    Color mark = Color.white;
    for (int y = 0; y < size; y++) {
      for (int x = 0; x < size; x++) {
        float dx = x - 7.5f;
        float dy = y - 7.5f;
        bool disc = dx * dx + dy * dy <= 7.1f * 7.1f;
        bool bang = IsBang(x, y);
        if (!disc) {
          tex.SetPixel(x, y, clear);
        } else if (bang) {
          tex.SetPixel(x, y, mark);
        } else {
          tex.SetPixel(x, y, red);
        }
      }
    }

    tex.Apply();
    return Sprite.Create(
        tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
  }

  /// <summary>
  /// Returns true for pixels of the exclamation mark.
  /// x and y are texture coordinates, origin bottom-left.
  /// </summary>
  private static bool IsBang(int x, int y) {
    bool stem = x >= 7 && x <= 8 && y >= 6 && y <= 12;
    bool dot = x >= 7 && x <= 8 && y >= 2 && y <= 3;
    return stem || dot;
  }
}
