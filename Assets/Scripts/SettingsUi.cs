using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shared start-menu widgets for the Settings panel: labels,
/// buttons, sliders, and the Cars modal frame.
/// </summary>
public static class SettingsUi {
  private static readonly Color OutlineColor =
      new Color(0.48235294f, 0.08235294f, 0.078431375f, 1f);
  private static readonly Color TrackColor =
      new Color(0.48235294f, 0.08235294f, 0.078431375f, 0.35f);
  private static readonly Color FillColor =
      new Color(1f, 0.7647059f, 0f, 1f);

  /// <summary>
  /// Copies the Cars modal frame into the settings panel.
  /// canvas is the start-menu canvas. panel is the settings
  /// panel transform.
  /// </summary>
  public static void CreateFrame(Transform canvas, Transform panel) {
    Transform cars = canvas.Find("CarsSelect_Panel");
    Transform box = cars != null ? cars.Find("BoxCanvas") : null;
    if (box == null) {
      return;
    }

    GameObject frame = UnityEngine.Object.Instantiate(
        box.gameObject, panel, false);
    frame.name = "SettingsBox";
    frame.transform.SetAsFirstSibling();

    GraphicRaycaster raycaster = frame.GetComponent<GraphicRaycaster>();
    if (raycaster != null) {
      raycaster.enabled = false;
    }

    Graphic[] graphics =
        frame.GetComponentsInChildren<Graphic>(true);
    for (int i = 0; i < graphics.Length; i++) {
      graphics[i].raycastTarget = false;
    }
  }

  /// <summary>
  /// Creates a labeled button. parent is the UI parent. name
  /// is the object name. font, label, and fontSize style the
  /// text. anchor, position, and size place the rect. onClick
  /// runs when pressed. outlined draws a red text outline.
  /// Returns the button object.
  /// </summary>
  public static GameObject CreateButton(
      Transform parent, string name, Font font, string label,
      int fontSize, Vector2 anchor, Vector2 position,
      Vector2 size, Action onClick, bool outlined) {
    GameObject buttonObject = new GameObject(
        name, typeof(RectTransform), typeof(CanvasRenderer),
        typeof(Image), typeof(Button));
    buttonObject.transform.SetParent(parent, false);

    RectTransform rect = buttonObject.GetComponent<RectTransform>();
    rect.anchorMin = anchor;
    rect.anchorMax = anchor;
    rect.pivot = new Vector2(0.5f, 0.5f);
    if (anchor.y <= 0f) {
      rect.pivot = new Vector2(0.5f, 0f);
    }
    rect.anchoredPosition = position;
    rect.sizeDelta = size;

    Image image = buttonObject.GetComponent<Image>();
    image.color = Color.clear;
    image.raycastTarget = true;
    CreateLabel(
        buttonObject.transform, "Text", font, label, fontSize,
        new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
        outlined);
    StretchChild(buttonObject.transform, "Text");
    if (outlined) {
      StretchChild(buttonObject.transform, "TextOutline");
      RectTransform outlineRect =
          buttonObject.transform.Find("TextOutline") as RectTransform;
      if (outlineRect != null) {
        Vector2 shift = ArcadeText.OutlineShift(fontSize);
        outlineRect.offsetMin = shift;
        outlineRect.offsetMax = shift;
      }
    }

    Button button = buttonObject.GetComponent<Button>();
    button.targetGraphic = image;
    button.transition = Selectable.Transition.None;
    button.onClick.AddListener(() => onClick());
    MenuFx.Bind(button);
    return buttonObject;
  }

  /// <summary>
  /// Creates a UI label. parent is the UI parent. name is the
  /// object name. font, text, and fontSize style the label.
  /// anchor, position, and size place the rect. outlined adds
  /// a red offset copy behind the white text.
  /// </summary>
  public static void CreateLabel(
      Transform parent, string name, Font font, string text,
      int fontSize, Vector2 anchor, Vector2 position,
      Vector2 size, bool outlined) {
    text = ArcadeText.ForFont(font, text);
    if (outlined) {
      CreateText(
          parent, name + "Outline", font, text, fontSize, anchor,
          position + ArcadeText.OutlineShift(fontSize), size,
          OutlineColor);
    }

    CreateText(
        parent, name, font, text, fontSize, anchor, position, size,
        Color.white);
  }

  /// <summary>
  /// Writes text into a label and its optional outline.
  /// parent is the label parent. name is the label object.
  /// text is the new string.
  /// </summary>
  public static void SetLabelText(
      Transform parent, string name, string text) {
    SetText(parent.Find(name), text);
    SetText(parent.Find(name + "Outline"), text);
  }

  /// <summary>
  /// Creates a volume slider. parent is the settings panel.
  /// name is the object name. position places the rect. value
  /// is the starting 0 through 1 volume. onChanged runs when
  /// the handle moves.
  /// </summary>
  public static void CreateSlider(
      Transform parent, string name, Vector2 position, float value,
      Action<float> onChanged) {
    GameObject root = new GameObject(
        name, typeof(RectTransform), typeof(Slider));
    root.transform.SetParent(parent, false);

    RectTransform rect = root.GetComponent<RectTransform>();
    rect.anchorMin = new Vector2(0.5f, 0.5f);
    rect.anchorMax = new Vector2(0.5f, 0.5f);
    rect.pivot = new Vector2(0.5f, 0.5f);
    rect.anchoredPosition = position;
    rect.sizeDelta = new Vector2(460f, 36f);

    CreateImage(root.transform, "Background", TrackColor, true);

    GameObject fillArea =
        new GameObject("Fill Area", typeof(RectTransform));
    fillArea.transform.SetParent(root.transform, false);
    Stretch(fillArea.GetComponent<RectTransform>(), 8f, 8f);

    GameObject fill =
        CreateImage(fillArea.transform, "Fill", FillColor, false);
    RectTransform fillRect = fill.GetComponent<RectTransform>();
    Stretch(fillRect, 0f, 0f);

    GameObject handleArea =
        new GameObject("Handle Slide Area", typeof(RectTransform));
    handleArea.transform.SetParent(root.transform, false);
    Stretch(handleArea.GetComponent<RectTransform>(), 10f, 0f);

    GameObject handle =
        CreateImage(handleArea.transform, "Handle", Color.white, true);
    RectTransform handleRect = handle.GetComponent<RectTransform>();
    handleRect.sizeDelta = new Vector2(28f, 28f);

    Slider slider = root.GetComponent<Slider>();
    slider.fillRect = fillRect;
    slider.handleRect = handleRect;
    slider.targetGraphic = handle.GetComponent<Image>();
    slider.direction = Slider.Direction.LeftToRight;
    slider.minValue = 0f;
    slider.maxValue = 1f;
    slider.wholeNumbers = false;
    slider.SetValueWithoutNotify(value);
    slider.onValueChanged.AddListener(v => onChanged(v));
  }

  /// <summary>
  /// Sets a named slider without extra callbacks when the
  /// value is unchanged. panel is SettingsPanel. name is the
  /// slider object. value is 0 through 1.
  /// </summary>
  public static void SetSliderValue(
      Transform panel, string name, float value) {
    Transform sliderTransform = panel.Find(name);
    if (sliderTransform == null) {
      return;
    }

    Slider slider = sliderTransform.GetComponent<Slider>();
    if (slider != null) {
      slider.SetValueWithoutNotify(value);
    }
  }

  /// <summary>
  /// Creates one Text object. parent is the UI parent. name is
  /// the object name. font, text, fontSize, and color style it.
  /// anchor, position, and size place the rect.
  /// </summary>
  private static void CreateText(
      Transform parent, string name, Font font, string text,
      int fontSize, Vector2 anchor, Vector2 position,
      Vector2 size, Color color) {
    GameObject labelObject = new GameObject(
        name, typeof(RectTransform), typeof(CanvasRenderer),
        typeof(Text));
    labelObject.transform.SetParent(parent, false);

    RectTransform rect = labelObject.GetComponent<RectTransform>();
    rect.anchorMin = anchor;
    rect.anchorMax = anchor;
    rect.pivot = new Vector2(0.5f, 0.5f);
    rect.anchoredPosition = position;
    rect.sizeDelta = size;

    Text label = labelObject.GetComponent<Text>();
    label.font = font;
    label.fontSize = fontSize;
    label.resizeTextForBestFit = true;
    label.resizeTextMinSize = 18;
    label.resizeTextMaxSize = fontSize;
    label.alignment = TextAnchor.MiddleCenter;
    label.color = color;
    label.text = text;
    label.raycastTarget = false;
    label.horizontalOverflow = HorizontalWrapMode.Overflow;
    label.verticalOverflow = VerticalWrapMode.Overflow;
  }

  /// <summary>
  /// Creates a stretched Image. parent is the UI parent. name
  /// is the object name. color tints the image. raycast is
  /// true when the image should receive pointer hits.
  /// Returns the image object.
  /// </summary>
  private static GameObject CreateImage(
      Transform parent, string name, Color color, bool raycast) {
    GameObject imageObject = new GameObject(
        name, typeof(RectTransform), typeof(CanvasRenderer),
        typeof(Image));
    imageObject.transform.SetParent(parent, false);
    Stretch(imageObject.GetComponent<RectTransform>(), 0f, 0f);

    Image image = imageObject.GetComponent<Image>();
    image.color = color;
    image.raycastTarget = raycast;
    return imageObject;
  }

  /// <summary>
  /// Stretches a named child to fill its parent. parent is
  /// the button. name is Text or TextOutline.
  /// </summary>
  private static void StretchChild(Transform parent, string name) {
    RectTransform rect = parent.Find(name) as RectTransform;
    if (rect == null) {
      return;
    }
    rect.anchorMin = Vector2.zero;
    rect.anchorMax = Vector2.one;
    rect.offsetMin = Vector2.zero;
    rect.offsetMax = Vector2.zero;
  }

  /// <summary>
  /// Stretches a rect to its parent with padding. rect is the
  /// target. padX and padY inset the edges.
  /// </summary>
  private static void Stretch(
      RectTransform rect, float padX, float padY) {
    rect.anchorMin = Vector2.zero;
    rect.anchorMax = Vector2.one;
    rect.offsetMin = new Vector2(padX, padY);
    rect.offsetMax = new Vector2(-padX, -padY);
  }

  /// <summary>
  /// Writes text onto a Text transform when present.
  /// labelTransform is the Text object. text is the string.
  /// </summary>
  private static void SetText(Transform labelTransform, string text) {
    if (labelTransform == null) {
      return;
    }
    Text label = labelTransform.GetComponent<Text>();
    if (label != null) {
      label.text = text;
    }
  }
}
