using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the start-menu Settings button and controls panel.
/// The arcade font has no colon or angle brackets, so the
/// controls toggle uses the built-in UI font.
/// </summary>
public static class SettingsMenu {
  /// <summary>
  /// Adds Settings UI to the given canvas if it is missing.
  /// canvas is the start-menu canvas. arcadeFont is the menu
  /// font. onOpen shows the settings panel. onBack returns
  /// to the main menu.
  /// </summary>
  public static void Create(
      Transform canvas, Font arcadeFont, Action onOpen,
      Action onBack) {
    if (canvas == null) {
      return;
    }

    if (arcadeFont == null) {
      arcadeFont =
          Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    Font toggleFont =
        Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    if (toggleFont == null) {
      toggleFont = arcadeFont;
    }

    CreateOpenButton(canvas, arcadeFont, onOpen);
    CreatePanel(canvas, arcadeFont, toggleFont, onBack);
    RefreshToggleLabel();
    SetPanelVisible(false);
    SetOpenButtonVisible(true);
  }

  /// <summary>
  /// Shows or hides the Settings button. visible is true on
  /// the main menu.
  /// </summary>
  public static void SetOpenButtonVisible(bool visible) {
    Transform button = FindNamed("SettingsButton");
    if (button != null) {
      button.gameObject.SetActive(visible);
    }
  }

  /// <summary>
  /// Shows or hides the settings panel. visible is true while
  /// Settings is open.
  /// </summary>
  public static void SetPanelVisible(bool visible) {
    Transform panel = FindNamed("SettingsPanel");
    if (panel != null) {
      panel.gameObject.SetActive(visible);
    }
    if (visible) {
      RefreshToggleLabel();
    }
  }

  /// <summary>
  /// Creates the Settings button under the main menu buttons.
  /// canvas is the parent. font is the arcade font. onOpen
  /// opens the settings panel.
  /// </summary>
  private static void CreateOpenButton(
      Transform canvas, Font font, Action onOpen) {
    if (canvas.Find("SettingsButton") != null) {
      return;
    }

    CreateButton(
        canvas, "SettingsButton", font, "SETTINGS", 36,
        new Vector2(0.5f, 0f), new Vector2(0f, 200f),
        new Vector2(240f, 52f), onOpen);
  }

  /// <summary>
  /// Creates the settings panel with the controls toggle and
  /// a Back button. canvas is the parent. arcadeFont labels
  /// the title and Back. toggleFont draws the controls row.
  /// onBack returns to the main menu.
  /// </summary>
  private static void CreatePanel(
      Transform canvas, Font arcadeFont, Font toggleFont,
      Action onBack) {
    if (canvas.Find("SettingsPanel") != null) {
      return;
    }

    GameObject panel =
        new GameObject("SettingsPanel", typeof(RectTransform));
    panel.transform.SetParent(canvas, false);
    RectTransform panelRect = panel.GetComponent<RectTransform>();
    panelRect.anchorMin = Vector2.zero;
    panelRect.anchorMax = Vector2.one;
    panelRect.offsetMin = Vector2.zero;
    panelRect.offsetMax = Vector2.zero;

    CreateLabel(
        panel.transform, "SettingsTitle", arcadeFont, "SETTINGS",
        64, new Vector2(0.5f, 0.5f), new Vector2(0f, 180f),
        new Vector2(520f, 80f));

    CreateButton(
        panel.transform, "ControlsToggle", toggleFont,
        ToggleText(), 34, new Vector2(0.5f, 0.5f),
        new Vector2(0f, 40f), new Vector2(620f, 72f),
        CycleControls);

    CreateButton(
        panel.transform, "SettingsBackButton", arcadeFont, "BACK",
        40, new Vector2(0.5f, 0f), new Vector2(0f, 145f),
        new Vector2(230f, 80f), onBack);
  }

  /// <summary>
  /// Cycles Touch and Tilt, then updates the toggle label.
  /// </summary>
  private static void CycleControls() {
    PlayerPrefManager.ToggleControlScheme();
    RefreshToggleLabel();
  }

  /// <summary>
  /// Writes the current scheme into the controls toggle.
  /// </summary>
  private static void RefreshToggleLabel() {
    Transform panel = FindNamed("SettingsPanel");
    if (panel == null) {
      return;
    }

    Transform labelTransform = panel.Find("ControlsToggle/Text");
    if (labelTransform == null) {
      return;
    }

    Text label = labelTransform.GetComponent<Text>();
    if (label != null) {
      label.text = ToggleText();
    }
  }

  /// <summary>
  /// Returns the controls row for the saved scheme.
  /// </summary>
  private static string ToggleText() {
    string scheme = PlayerPrefManager.UsesTilt() ? "TILT" : "TOUCH";
    return "CONTROLS: < " + scheme + " >";
  }

  /// <summary>
  /// Finds a start-menu child by name, including inactive
  /// objects. name is SettingsButton or SettingsPanel.
  /// </summary>
  private static Transform FindNamed(string name) {
    GameObject canvas = GameObject.Find("StartMenu");
    if (canvas == null) {
      return null;
    }
    return canvas.transform.Find(name);
  }

  /// <summary>
  /// Creates a labeled button. parent is the UI parent. name
  /// is the object name. font, label, and fontSize style the
  /// text. anchor, position, and size place the rect. onClick
  /// runs when pressed. Returns the button object.
  /// </summary>
  private static GameObject CreateButton(
      Transform parent, string name, Font font, string label,
      int fontSize, Vector2 anchor, Vector2 position,
      Vector2 size, Action onClick) {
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
    image.color = new Color(0f, 0f, 0f, 0.45f);

    CreateLabel(
        buttonObject.transform, "Text", font, label, fontSize,
        new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
    RectTransform labelRect =
        buttonObject.transform.Find("Text") as RectTransform;
    labelRect.anchorMin = Vector2.zero;
    labelRect.anchorMax = Vector2.one;
    labelRect.offsetMin = Vector2.zero;
    labelRect.offsetMax = Vector2.zero;

    Button button = buttonObject.GetComponent<Button>();
    button.targetGraphic = image;
    button.onClick.AddListener(() => onClick());
    return buttonObject;
  }

  /// <summary>
  /// Creates a UI label. parent is the UI parent. name is the
  /// object name. font, text, and fontSize style the label.
  /// anchor, position, and size place the rect.
  /// </summary>
  private static void CreateLabel(
      Transform parent, string name, Font font, string text,
      int fontSize, Vector2 anchor, Vector2 position,
      Vector2 size) {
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
    label.color = Color.white;
    label.text = text;
    label.raycastTarget = false;
    label.horizontalOverflow = HorizontalWrapMode.Overflow;
  }
}
