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
    rect.anchorMin = new Vector2(0.5f, 1f);
    rect.anchorMax = new Vector2(0.5f, 1f);
    rect.pivot = new Vector2(0.5f, 1f);
    rect.anchoredPosition = new Vector2(0f, -108f);
    rect.sizeDelta = new Vector2(300f, 40f);

    Image image = buttonObject.GetComponent<Image>();
    image.color = new Color(0f, 0f, 0f, 0.45f);

    if (font == null) {
      font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    GameObject labelObject = new GameObject(
        "Text", typeof(RectTransform), typeof(CanvasRenderer),
        typeof(Text));
    labelObject.transform.SetParent(buttonObject.transform, false);

    RectTransform labelRect = labelObject.GetComponent<RectTransform>();
    labelRect.anchorMin = Vector2.zero;
    labelRect.anchorMax = Vector2.one;
    labelRect.offsetMin = Vector2.zero;
    labelRect.offsetMax = Vector2.zero;

    Text label = labelObject.GetComponent<Text>();
    label.font = font;
    label.fontSize = 28;
    label.resizeTextForBestFit = true;
    label.resizeTextMinSize = 18;
    label.resizeTextMaxSize = 28;
    label.alignment = TextAnchor.MiddleCenter;
    label.color = Color.white;
    label.text = "Privacy Policy";
    label.raycastTarget = false;

    Button button = buttonObject.GetComponent<Button>();
    button.targetGraphic = image;
    button.onClick.AddListener(Open);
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
