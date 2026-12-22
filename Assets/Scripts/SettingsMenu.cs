using System;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    RefreshSliders();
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
      RefreshSliders();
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

    GameObject button = SettingsUi.CreateButton(
        canvas, "SettingsButton", font, "SETTINGS", 160,
        new Vector2(0.5f, 0f), new Vector2(0f, 220f),
        new Vector2(300f, 80f), onOpen, true);
    MenuButtonStyle.Apply(button, 0.36f);
  }

  /// <summary>
  /// Creates the settings panel with volume sliders, the
  /// controls row, support, and a Back button. Web builds
  /// show mouse controls. Mobile also shows AD PRIVACY.
  /// canvas is the parent. arcadeFont labels the title and
  /// Back. toggleFont draws the mobile controls row. onBack
  /// returns to the main menu.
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
    panelRect.anchorMin = new Vector2(0.5f, 0.5f);
    panelRect.anchorMax = new Vector2(0.5f, 0.5f);
    panelRect.pivot = new Vector2(0.5f, 0.5f);
    panelRect.anchoredPosition = Vector2.zero;
    panelRect.sizeDelta = new Vector2(800f, 1410f);

    SettingsUi.CreateFrame(canvas, panel.transform);

    SettingsUi.CreateLabel(
        panel.transform, "SettingsTitle", arcadeFont, "SETTINGS",
        64, new Vector2(0.5f, 0.5f), new Vector2(0f, 280f),
        new Vector2(520f, 80f), true);

    SettingsUi.CreateLabel(
        panel.transform, "MusicLabel", arcadeFont, "MUSIC", 36,
        new Vector2(0.5f, 0.5f), new Vector2(0f, 180f),
        new Vector2(520f, 48f), true);
    SettingsUi.CreateSlider(
        panel.transform, "MusicSlider",
        new Vector2(0f, 130f), PlayerPrefManager.GetMusicVolume(),
        OnMusicChanged);

    SettingsUi.CreateLabel(
        panel.transform, "SfxLabel", arcadeFont, "SOUND EFFECTS",
        36, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f),
        new Vector2(520f, 48f), true);
    SettingsUi.CreateSlider(
        panel.transform, "SfxSlider",
        new Vector2(0f, 10f), PlayerPrefManager.GetSfxVolume(),
        OnSfxChanged);

#if UNITY_WEBGL
    SettingsUi.CreateLabel(
        panel.transform, "ControlsLabel", arcadeFont,
        "DRAG CONTROLS", 34, new Vector2(0.5f, 0.5f),
        new Vector2(0f, -80f), new Vector2(620f, 72f), true);
#else
    SettingsUi.CreateButton(
        panel.transform, "ControlsToggle", toggleFont,
        ToggleText(), 34, new Vector2(0.5f, 0.5f),
        new Vector2(0f, -80f), new Vector2(620f, 72f),
        CycleControls, true);
#endif

#if !UNITY_WEBGL
    SettingsUi.CreateButton(
        panel.transform, "AdsPrivacyButton", arcadeFont,
        "AD PRIVACY", 32, new Vector2(0.5f, 0.5f),
        new Vector2(0f, -170f), new Vector2(420f, 64f),
        () => AdsConsentUi.ShowFromSettings(canvas, arcadeFont),
        true);
#endif
    SettingsUi.CreateButton(
        panel.transform, "SupportButton", arcadeFont, "SUPPORT",
        32, new Vector2(0.5f, 0.5f),
#if UNITY_WEBGL
        new Vector2(0f, -170f),
#else
        new Vector2(0f, -250f),
#endif
        new Vector2(360f, 64f), PrivacyPolicyOpener.OpenSupport,
        true);

    SettingsUi.CreateButton(
        panel.transform, "SettingsBackButton", arcadeFont, "BACK",
        40, new Vector2(0.5f, 0f), new Vector2(0f, 145f),
        new Vector2(230f, 80f), onBack, true);
  }

#if !UNITY_WEBGL
  /// <summary>
  /// Cycles Touch and Tilt, then updates the toggle label.
  /// </summary>
  private static void CycleControls() {
    PlayerPrefManager.ToggleControlScheme();
    RefreshToggleLabel();
  }
#endif

  /// <summary>
  /// Saves music volume and applies it. value is 0 through 1.
  /// </summary>
  private static void OnMusicChanged(float value) {
    PlayerPrefManager.SetMusicVolume(value);
    AudioVolume.ApplyMusic();
  }

  /// <summary>
  /// Saves sound-effect volume and applies it. value is 0
  /// through 1.
  /// </summary>
  private static void OnSfxChanged(float value) {
    PlayerPrefManager.SetSfxVolume(value);
    AudioVolume.ApplySfx();
  }

  /// <summary>
  /// Writes the current scheme into the controls toggle.
  /// </summary>
  private static void RefreshToggleLabel() {
    Transform panel = FindNamed("SettingsPanel");
    if (panel == null) {
      return;
    }

    Transform toggle = panel.Find("ControlsToggle");
    if (toggle != null) {
#if !UNITY_WEBGL
      SettingsUi.SetLabelText(toggle, "Text", ToggleText());
#endif
    }
  }

  /// <summary>
  /// Writes saved volumes into the settings sliders.
  /// </summary>
  private static void RefreshSliders() {
    Transform panel = FindNamed("SettingsPanel");
    if (panel == null) {
      return;
    }

    SettingsUi.SetSliderValue(
        panel, "MusicSlider", PlayerPrefManager.GetMusicVolume());
    SettingsUi.SetSliderValue(
        panel, "SfxSlider", PlayerPrefManager.GetSfxVolume());
  }

#if !UNITY_WEBGL
  /// <summary>
  /// Returns the controls row for the saved scheme.
  /// </summary>
  private static string ToggleText() {
    string scheme = PlayerPrefManager.UsesTilt() ? "TILT" : "TOUCH";
    return "CONTROLS: < " + scheme + " >";
  }
#endif

  /// <summary>
  /// Finds a start-menu child by name, including inactive
  /// objects. name is SettingsButton or SettingsPanel.
  /// </summary>
  private static Transform FindNamed(string name) {
    GameObject[] roots =
        SceneManager.GetActiveScene().GetRootGameObjects();
    for (int i = 0; i < roots.Length; i++) {
      if (roots[i].name != "StartMenu") {
        continue;
      }
      Transform found = roots[i].transform.Find(name);
      if (found != null) {
        return found;
      }
    }
    return null;
  }
}
