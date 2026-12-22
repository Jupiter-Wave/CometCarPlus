using UnityEngine;

/// <summary>
/// Stores ad-privacy choices. Personalized ads stay off until
/// the player opts in. The game is not child-directed.
/// </summary>
public static class AdsConsent {
  private const string DecisionKey = "AdsConsentDecision";
  private const string PersonalizedKey = "AdsPersonalized";
  private const string DoNotSellKey = "AdsDoNotSell";

  /// <summary>
  /// Returns true after the player has answered the ads prompt.
  /// </summary>
  public static bool HasDecision() {
    return PlayerPrefs.GetInt(DecisionKey, 0) == 1;
  }

  /// <summary>
  /// Returns true when personalized ads are allowed.
  /// </summary>
  public static bool AllowsPersonalized() {
    return PlayerPrefs.GetInt(PersonalizedKey, 0) == 1;
  }

  /// <summary>
  /// Returns true when the player opted out of sale or sharing.
  /// </summary>
  public static bool IsDoNotSell() {
    return PlayerPrefs.GetInt(DoNotSellKey, 0) == 1;
  }

  /// <summary>
  /// Saves the ads choice. personalized is true when the player
  /// allows personalized ads.
  /// </summary>
  public static void SaveDecision(bool personalized) {
    PlayerPrefs.SetInt(DecisionKey, 1);
    PlayerPrefs.SetInt(PersonalizedKey, personalized ? 1 : 0);
    if (!personalized) {
      PlayerPrefs.SetInt(DoNotSellKey, 1);
    }
    PlayerPrefs.Save();
  }

  /// <summary>
  /// Saves the do-not-sell choice. enabled is true when the
  /// player opts out of sale or sharing.
  /// </summary>
  public static void SetDoNotSell(bool enabled) {
    PlayerPrefs.SetInt(DoNotSellKey, enabled ? 1 : 0);
    PlayerPrefs.Save();
  }
}
