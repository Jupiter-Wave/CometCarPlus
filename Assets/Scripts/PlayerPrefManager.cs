using UnityEngine;

/// <summary>
/// Stores high score, selected car, and control scheme with
/// PlayerPrefs. Keys stay the same so existing saves keep working.
/// </summary>
public static class PlayerPrefManager {
  private const string HighscoreKey = "Highscore";
  private const string SelectedCarKey = "SelectedCar";
  private const string ControlSchemeKey = "ControlScheme";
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
  /// Unknown values fall back to Touch.
  /// </summary>
  public static void SetControlScheme(string scheme) {
    if (scheme != TiltScheme) {
      scheme = TouchScheme;
    }
    PlayerPrefs.SetString(ControlSchemeKey, scheme);
  }

  /// <summary>
  /// Returns the saved control scheme, or Touch when none is stored.
  /// </summary>
  public static string GetControlScheme() {
    string scheme =
        PlayerPrefs.GetString(ControlSchemeKey, TouchScheme);
    return scheme == TiltScheme ? TiltScheme : TouchScheme;
  }

  /// <summary>
  /// Returns true when tilt steering is the saved scheme.
  /// </summary>
  public static bool UsesTilt() {
    return GetControlScheme() == TiltScheme;
  }

  /// <summary>
  /// Switches between Touch and Tilt and saves the result.
  /// </summary>
  public static void ToggleControlScheme() {
    SetControlScheme(UsesTilt() ? TouchScheme : TiltScheme);
  }
}
