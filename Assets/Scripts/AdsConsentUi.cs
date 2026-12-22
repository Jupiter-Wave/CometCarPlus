using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// First-run and Settings ads privacy panel. Personalized ads
/// stay off unless the player opts in.
/// </summary>
public static class AdsConsentUi {
  /// <summary>
  /// Shows the ads prompt on canvas when no choice is saved.
  /// canvas is the start-menu canvas. font labels the panel.
  /// </summary>
  public static void EnsurePrompt(Transform canvas, Font font) {
    if (canvas == null || AdsConsent.HasDecision()) {
      return;
    }

    Show(canvas, font, false);
  }

  /// <summary>
  /// Opens the ads privacy panel from Settings. canvas is the
  /// start-menu canvas. font labels the panel.
  /// </summary>
  public static void ShowFromSettings(Transform canvas, Font font) {
    Show(canvas, font, true);
  }

  /// <summary>
  /// Builds or reveals the ads panel. canvas is the parent.
  /// font labels the panel. fromSettings is true when opened
  /// from Settings so Back can return there.
  /// </summary>
  private static void Show(
      Transform canvas, Font font, bool fromSettings) {
    if (canvas == null) {
      return;
    }

    if (font == null) {
      font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    Transform existing = canvas.Find("AdsConsentPanel");
    if (existing == null) {
      CreatePanel(canvas, font);
      existing = canvas.Find("AdsConsentPanel");
    }

    if (existing != null) {
      existing.gameObject.SetActive(true);
      existing.SetAsLastSibling();
      Transform back = existing.Find("AdsConsentBack");
      if (back != null) {
        back.gameObject.SetActive(fromSettings);
      }
    }
  }

  /// <summary>
  /// Creates the ads privacy panel. canvas is the parent.
  /// font labels the panel.
  /// </summary>
  private static void CreatePanel(Transform canvas, Font font) {
    GameObject panel = new GameObject(
        "AdsConsentPanel", typeof(RectTransform),
        typeof(CanvasRenderer), typeof(Image));
    panel.transform.SetParent(canvas, false);

    RectTransform rect = panel.GetComponent<RectTransform>();
    rect.anchorMin = Vector2.zero;
    rect.anchorMax = Vector2.one;
    rect.offsetMin = Vector2.zero;
    rect.offsetMax = Vector2.zero;

    Image dim = panel.GetComponent<Image>();
    dim.color = new Color(0f, 0f, 0f, 0.72f);
    dim.raycastTarget = true;

    Font bodyFont =
        Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    if (bodyFont == null) {
      bodyFont = font;
    }

    SettingsUi.CreateLabel(
        panel.transform, "AdsConsentTitle", font, "ADS PRIVACY",
        48, new Vector2(0.5f, 0.5f), new Vector2(0f, 260f),
        new Vector2(700f, 70f), true);
    SettingsUi.CreateLabel(
        panel.transform, "AdsConsentBody", bodyFont,
        "Ads keep the game free. Personalized ads use device "
            + "data. You can change this later in Settings.",
        28, new Vector2(0.5f, 0.5f), new Vector2(0f, 120f),
        new Vector2(680f, 180f), false);
    WrapLabel(panel.transform, "AdsConsentBody");

    Font buttonFont = bodyFont;

    SettingsUi.CreateButton(
        panel.transform, "AdsConsentAllow", buttonFont,
        "Allow personalized ads", 30, new Vector2(0.5f, 0.5f),
        new Vector2(0f, -20f), new Vector2(620f, 72f),
        AllowPersonalized, false);
    SettingsUi.CreateButton(
        panel.transform, "AdsConsentLimit", buttonFont,
        "Use non-personalized ads", 30, new Vector2(0.5f, 0.5f),
        new Vector2(0f, -110f), new Vector2(620f, 72f),
        LimitPersonalized, false);
    SettingsUi.CreateButton(
        panel.transform, "AdsConsentPrivacy", buttonFont,
        "Privacy Policy", 28, new Vector2(0.5f, 0.5f),
        new Vector2(0f, -200f), new Vector2(420f, 56f),
        PrivacyPolicyOpener.Open, false);
    SettingsUi.CreateButton(
        panel.transform, "AdsConsentBack", buttonFont, "Back",
        28, new Vector2(0.5f, 0f), new Vector2(0f, 80f),
        new Vector2(240f, 56f), Hide, false);
  }

  /// <summary>
  /// Saves an opt-in to personalized ads and closes the panel.
  /// </summary>
  private static void AllowPersonalized() {
    AdsConsent.SaveDecision(true);
    AdsConsent.SetDoNotSell(false);
    Hide();
    UnityAdsManager.ApplyPrivacySettings();
  }

  /// <summary>
  /// Saves non-personalized ads and closes the panel.
  /// </summary>
  private static void LimitPersonalized() {
    AdsConsent.SaveDecision(false);
    Hide();
    UnityAdsManager.ApplyPrivacySettings();
  }

  /// <summary>
  /// Wraps a named label so longer privacy copy stays on screen.
  /// parent is the panel. name is the label object.
  /// </summary>
  private static void WrapLabel(Transform parent, string name) {
    Transform labelTransform = parent.Find(name);
    if (labelTransform == null) {
      return;
    }

    Text label = labelTransform.GetComponent<Text>();
    if (label != null) {
      label.horizontalOverflow = HorizontalWrapMode.Wrap;
      label.verticalOverflow = VerticalWrapMode.Overflow;
    }
  }

  /// <summary>
  /// Hides the ads privacy panel when it exists.
  /// </summary>
  private static void Hide() {
    GameObject panel = GameObject.Find("AdsConsentPanel");
    if (panel != null) {
      panel.SetActive(false);
    }
  }
}
