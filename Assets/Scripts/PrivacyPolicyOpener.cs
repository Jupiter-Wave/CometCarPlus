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
  public const string SupportUrl =
      "https://jupiter-wave.com/#contact";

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
    rect.sizeDelta = new Vector2(460f, 48f);

    Image image = buttonObject.GetComponent<Image>();
    image.color = new Color(1f, 1f, 1f, 0f);

    if (font == null) {
      font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    const int fontSize = 34;
    SettingsUi.CreateLabel(
        buttonObject.transform, "Text", font, "Privacy Policy",
        fontSize, new Vector2(0.5f, 0.5f), Vector2.zero,
        Vector2.zero, true);
    StretchLabel(buttonObject.transform, "Text");
    StretchLabel(buttonObject.transform, "TextOutline");
    RectTransform outlineRect =
        buttonObject.transform.Find("TextOutline") as RectTransform;
    if (outlineRect != null) {
      Vector2 shift = ArcadeText.OutlineShift(fontSize);
      outlineRect.offsetMin = shift;
      outlineRect.offsetMax = shift;
    }

    Button button = buttonObject.GetComponent<Button>();
    button.targetGraphic = image;
    button.onClick.AddListener(Open);
    MenuFx.Bind(button);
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
    OpenUrl(PrivacyPolicyUrl);
  }

  /// <summary>
  /// Opens the studio contact form so players can reach support.
  /// </summary>
  public static void OpenSupport() {
    OpenUrl(SupportUrl);
  }

  /// <summary>
  /// Opens url in a user-verifiable browser view. url is an
  /// https address.
  /// </summary>
  public static void OpenUrl(string url) {
#if UNITY_IOS && !UNITY_EDITOR
    CometCarOpenSafariView(url);
#else
    Application.OpenURL(url);
#endif
  }
}
