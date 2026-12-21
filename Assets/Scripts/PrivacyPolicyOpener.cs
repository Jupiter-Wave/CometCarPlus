using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Opens the public privacy policy from the start menu.
/// iOS uses SFSafariViewController so the URL and certificate stay
/// visible. Other platforms open the system browser.
/// </summary>
public static class PrivacyPolicyOpener {
  public const string PrivacyPolicyUrl =
      "https://jupiter-wave.com/privacy/";

#if UNITY_IOS && !UNITY_EDITOR
  [DllImport("__Internal")]
  private static extern void CometCarOpenSafariView(string url);
#endif

  /// <summary>
  /// Adds a Privacy Policy button to the given canvas if one is not
  /// already present. parent is the canvas transform. font is the
  /// menu font.
  /// </summary>
  public static void CreateMenuButton(Transform parent, Font font) {
    if (parent == null || parent.Find("PrivacyButton") != null) {
      return;
    }

    GameObject buttonObject = new GameObject(
        "PrivacyButton",
        typeof(RectTransform),
        typeof(CanvasRenderer),
        typeof(Image),
        typeof(Button));
    buttonObject.transform.SetParent(parent, false);

    RectTransform rect = buttonObject.GetComponent<RectTransform>();
    rect.anchorMin = new Vector2(0.5f, 0f);
    rect.anchorMax = new Vector2(0.5f, 0f);
    rect.pivot = new Vector2(0.5f, 0f);
    rect.anchoredPosition = new Vector2(0f, 132f);
    rect.sizeDelta = new Vector2(300f, 40f);

    Image image = buttonObject.GetComponent<Image>();
    image.color = new Color(1f, 1f, 1f, 0f);

    if (font == null) {
      font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    SettingsUi.CreateLabel(
        buttonObject.transform, "Text", font, "Privacy Policy", 28,
        new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, true);
    StretchLabel(buttonObject.transform, "Text");
    StretchLabel(buttonObject.transform, "TextOutline");
    RectTransform outlineRect =
        buttonObject.transform.Find("TextOutline") as RectTransform;
    if (outlineRect != null) {
      outlineRect.offsetMin = new Vector2(2.5f, -2.5f);
      outlineRect.offsetMax = new Vector2(2.5f, -2.5f);
    }

    Button button = buttonObject.GetComponent<Button>();
    button.targetGraphic = image;
    button.onClick.AddListener(Open);
  }

  /// <summary>
  /// Stretches a named label to fill its button. parent is the
  /// button transform. name is Text or TextOutline.
  /// </summary>
  private static void StretchLabel(Transform parent, string name) {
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
  /// Opens the privacy policy URL in a user-verifiable browser view.
  /// </summary>
  public static void Open() {
#if UNITY_IOS && !UNITY_EDITOR
    CometCarOpenSafariView(PrivacyPolicyUrl);
#else
    Application.OpenURL(PrivacyPolicyUrl);
#endif
  }
}
