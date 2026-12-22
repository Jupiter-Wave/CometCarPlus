using System.Runtime.InteropServices;
using UnityEngine;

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

    if (font == null) {
      font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    GameObject buttonObject = SettingsUi.CreateButton(
        parent, "PrivacyButton", font, "PRIVACY POLICY", 160,
        new Vector2(0.5f, 0f), new Vector2(0f, 112f),
        new Vector2(620f, 72f), Open, true);
    MenuButtonStyle.Apply(buttonObject, 0.32f);
    // Keep native arcade spacing so the label matches START.
    SettingsUi.SetLabelText(
        buttonObject.transform, "Text", "PRIVACY POLICY");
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
