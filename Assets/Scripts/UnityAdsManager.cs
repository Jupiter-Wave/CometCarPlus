using Unity.Services.LevelPlay;
using UnityEngine;

/// <summary>
/// Loads and shows LevelPlay interstitial ads after player deaths.
/// Set the LevelPlay App Key and interstitial ad unit IDs on the
/// HandlesUnityAdObject prefab before shipping ads.
/// </summary>
public class UnityAdsManager : MonoBehaviour {
  public bool isTestAd;
  public string iosAppKey;
  public string androidAppKey;
  public string iosInterstitialAdUnitId;
  public string androidInterstitialAdUnitId;

  private static UnityAdsManager instance;
  private LevelPlayInterstitialAd interstitialAd;
  private int deathCount;
  private const int DeathsPerAd = 3;

  /// <summary>
  /// Called after player death. Shows an interstitial every few deaths
  /// when LevelPlay has a loaded ad ready.
  /// </summary>
  public static void IncrementDeathCountAndRunAd() {
    if (instance == null) {
      return;
    }

    instance.deathCount++;
    if (instance.deathCount % DeathsPerAd != 0) {
      return;
    }

    instance.ShowInterstitialIfReady();
  }

  void Awake() {
    instance = this;
  }

  void Start() {
    string appKey = GetAppKey();
    if (string.IsNullOrEmpty(appKey) ||
        string.IsNullOrEmpty(GetInterstitialAdUnitId())) {
      Debug.LogWarning(
          "LevelPlay App Key or interstitial ad unit ID is missing.");
      return;
    }

    if (isTestAd) {
      LevelPlay.SetMetaData("is_test_suite", "enable");
    }

    LevelPlay.OnInitSuccess += OnInitSuccess;
    LevelPlay.OnInitFailed += OnInitFailed;
    LevelPlay.Init(appKey);
  }

  void OnDestroy() {
    if (instance == this) {
      instance = null;
    }

    LevelPlay.OnInitSuccess -= OnInitSuccess;
    LevelPlay.OnInitFailed -= OnInitFailed;

    if (interstitialAd != null) {
      interstitialAd.OnAdClosed -= OnAdClosed;
      interstitialAd.OnAdDisplayFailed -= OnAdDisplayFailed;
      interstitialAd.DestroyAd();
      interstitialAd = null;
    }
  }

  /// <summary>
  /// Creates and loads the interstitial after LevelPlay initializes.
  /// config is the SDK initialization result.
  /// </summary>
  void OnInitSuccess(LevelPlayConfiguration config) {
    interstitialAd = new LevelPlayInterstitialAd(GetInterstitialAdUnitId());
    interstitialAd.OnAdClosed += OnAdClosed;
    interstitialAd.OnAdDisplayFailed += OnAdDisplayFailed;
    interstitialAd.LoadAd();

    if (isTestAd) {
      LevelPlay.LaunchTestSuite();
    }
  }

  /// <summary>
  /// Logs a LevelPlay initialization failure. error describes the cause.
  /// </summary>
  void OnInitFailed(LevelPlayInitError error) {
    Debug.LogWarning("LevelPlay failed to initialize: " + error);
  }

  /// <summary>
  /// Reloads the next interstitial after the current one closes.
  /// adInfo is unused metadata from the closed ad.
  /// </summary>
  void OnAdClosed(LevelPlayAdInfo adInfo) {
    if (interstitialAd != null) {
      interstitialAd.LoadAd();
    }
  }

  /// <summary>
  /// Reloads after a failed interstitial display. adInfo and error
  /// describe the failed show attempt.
  /// </summary>
  void OnAdDisplayFailed(LevelPlayAdInfo adInfo, LevelPlayAdError error) {
    Debug.LogWarning("LevelPlay interstitial failed to display: " + error);
    if (interstitialAd != null) {
      interstitialAd.LoadAd();
    }
  }

  /// <summary>
  /// Shows the interstitial when LevelPlay reports it is ready.
  /// </summary>
  void ShowInterstitialIfReady() {
    if (interstitialAd != null && interstitialAd.IsAdReady()) {
      interstitialAd.ShowAd();
    }
  }

  /// <summary>
  /// Returns the App Key for the current runtime platform.
  /// </summary>
  string GetAppKey() {
#if UNITY_IOS
    return iosAppKey;
#else
    return androidAppKey;
#endif
  }

  /// <summary>
  /// Returns the interstitial ad unit ID for the current platform.
  /// </summary>
  string GetInterstitialAdUnitId() {
#if UNITY_IOS
    return iosInterstitialAdUnitId;
#else
    return androidInterstitialAdUnitId;
#endif
  }
}
