using UnityEngine;

/// <summary>
/// Stores high score, selected car, control scheme, and volume
/// with PlayerPrefs. Keys stay the same so existing saves keep
/// working.
/// </summary>
public static class PlayerPrefManager {
  private const string HighscoreKey = "Highscore";
  private const string SelectedCarKey = "SelectedCar";
  private const string ControlSchemeKey = "ControlScheme";
  private const string MusicVolumeKey = "MusicVolume";
  private const string SfxVolumeKey = "SfxVolume";
  private const string DefaultCar = "red";
  public const string TouchScheme = "Touch";
  public const string TiltScheme = "Tilt";

  /// <summary>
  /// Saves the high score. highscore is the value to store.
  /// </summary>
  public static void SetHighscore(int highscore) {
    PlayerPrefs.SetInt(HighscoreKey, highscore);
  }

  /// <summary>
  /// Returns the saved high score, or 0 when none is stored.
  /// </summary>
  public static int GetHighscore() {
    return PlayerPrefs.GetInt(HighscoreKey, 0);
  }

  /// <summary>
  /// Saves the selected car color. carColor is the car id.
  /// </summary>
  public static void SetSelectedCar(string carColor) {
    PlayerPrefs.SetString(SelectedCarKey, carColor);
  }

  /// <summary>
  /// Returns the saved car color, or red when none is stored.
  /// </summary>
  public static string GetSelectedCar() {
    return PlayerPrefs.GetString(SelectedCarKey, DefaultCar);
  }

  /// <summary>
  /// Saves the control scheme. scheme is Touch or Tilt.
  /// Unknown values fall back to Touch. Web builds stay on
  /// pointer steering and ignore Tilt.
  /// </summary>
  public static void SetControlScheme(string scheme) {
#if UNITY_WEBGL
    scheme = TouchScheme;
#else
    if (scheme != TiltScheme) {
      scheme = TouchScheme;
    }
#endif
    PlayerPrefs.SetString(ControlSchemeKey, scheme);
  }

  /// <summary>
  /// Returns the saved control scheme, or Touch when none is
  /// stored. Web builds always return Touch.
  /// </summary>
  public static string GetControlScheme() {
#if UNITY_WEBGL
    return TouchScheme;
#else
    string scheme =
        PlayerPrefs.GetString(ControlSchemeKey, TouchScheme);
    return scheme == TiltScheme ? TiltScheme : TouchScheme;
#endif
  }

  /// <summary>
  /// Returns true when tilt steering is the saved scheme.
  /// Web builds always return false.
  /// </summary>
  public static bool UsesTilt() {
    return GetControlScheme() == TiltScheme;
  }

  /// <summary>
  /// Switches between Touch and Tilt and saves the result.
  /// Web builds keep pointer steering.
  /// </summary>
  public static void ToggleControlScheme() {
#if UNITY_WEBGL
    SetControlScheme(TouchScheme);
#else
    SetControlScheme(UsesTilt() ? TouchScheme : TiltScheme);
#endif
  }

  /// <summary>
  /// Saves music volume. volume is clamped to 0 through 1.
  /// </summary>
  public static void SetMusicVolume(float volume) {
    PlayerPrefs.SetFloat(MusicVolumeKey, ClampVolume(volume));
  }

  /// <summary>
  /// Returns saved music volume, or 1 when none is stored.
  /// </summary>
  public static float GetMusicVolume() {
    return ClampVolume(PlayerPrefs.GetFloat(MusicVolumeKey, 1f));
  }

  /// <summary>
  /// Saves sound-effect volume. volume is clamped to 0 through 1.
  /// </summary>
  public static void SetSfxVolume(float volume) {
    PlayerPrefs.SetFloat(SfxVolumeKey, ClampVolume(volume));
  }

  /// <summary>
  /// Returns saved sound-effect volume, or 1 when none is stored.
  /// </summary>
  public static float GetSfxVolume() {
    return ClampVolume(PlayerPrefs.GetFloat(SfxVolumeKey, 1f));
  }

  /// <summary>
  /// Clamps a volume slider value to 0 through 1.
  /// volume is the raw slider value.
  /// </summary>
  private static float ClampVolume(float volume) {
    return Mathf.Clamp01(volume);
  }
}
