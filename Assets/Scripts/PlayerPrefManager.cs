using UnityEngine;

/// <summary>
/// Stores high score and selected car with PlayerPrefs.
/// Keys stay the same so existing saves keep working.
/// </summary>
public static class PlayerPrefManager {
  private const string HighscoreKey = "Highscore";
  private const string SelectedCarKey = "SelectedCar";
  private const string DefaultCar = "red";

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
}
