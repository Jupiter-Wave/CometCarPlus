#if !UNITY_WEBGL
using System.Collections;
using Unity.Services.LevelPlay;
#endif
using UnityEngine;

/// <summary>
/// Loads and shows LevelPlay interstitial ads after player deaths.
/// Set the LevelPlay App Key and interstitial ad unit IDs on the
/// HandlesUnityAdObject prefab before shipping ads. WebGL builds
/// skip ads entirely.
/// </summary>
public class UnityAdsManager : MonoBehaviour {
  public bool isTestAd;
  public string iosAppKey;
  public string androidAppKey;
  public string iosInterstitialAdUnitId;
  public string androidInterstitialAdUnitId;

#if !UNITY_WEBGL
  private const string PrefabResource = "HandlesUnityAdObject";
  private static UnityAdsManager instance;
  private LevelPlayInterstitialAd interstitialAd;
  private int deathCount;
  private bool initialized;
  private const int DeathsPerAd = 3;
#endif

  /// <summary>
  /// Called after player death. Shows an interstitial every few
  /// deaths when LevelPlay has a loaded ad ready.
  /// </summary>
  public static void IncrementDeathCountAndRunAd() {
#if UNITY_WEBGL
    return;
#else
    if (instance == null) {
      return;
    }

    instance.deathCount++;
    if (instance.deathCount % DeathsPerAd != 0) {
      return;
    }

    instance.ShowInterstitialIfReady();
#endif
  }

  /// <summary>
  /// Pushes the saved consent flags into LevelPlay. Safe to
  /// call before or after SDK initialization.
  /// </summary>
  public static void ApplyPrivacySettings() {
#if UNITY_WEBGL
    return;
#else
    bool personalized = AdsConsent.AllowsPersonalized();
    LevelPlayPrivacySettings.SetCOPPA(false);
    LevelPlayPrivacySettings.SetGDPRConsent(personalized);
    LevelPlayPrivacySettings.SetCCPA(
        AdsConsent.IsDoNotSell() || !personalized);
#endif
  }

  /// <summary>
  /// Creates the ads object when the loaded scene has none.
  /// The prefab lives in Resources so its keys stay in one place.
  /// </summary>
  [RuntimeInitializeOnLoadMethod(
      RuntimeInitializeLoadType.AfterSceneLoad)]
  private static void EnsureInstance() {
#if UNITY_WEBGL
    return;
#else
    if (FindAnyObjectByType<UnityAdsManager>() != null) {
      return;
    }

    GameObject prefab = Resources.Load<GameObject>(PrefabResource);
    if (prefab == null) {
      Debug.LogWarning(
          "HandlesUnityAdObject prefab is missing from Resources.");
      return;
    }

    Instantiate(prefab);
#endif
  }

  void Awake() {
#if UNITY_WEBGL
    Destroy(gameObject);
    return;
#else
    if (instance != null && instance != this) {
      Destroy(gameObject);
      return;
    }

    instance = this;
    DontDestroyOnLoad(gameObject);
#endif
  }

  void Start() {
#if UNITY_WEBGL
    return;
#else
    if (instance != this) {
      return;
    }

    StartCoroutine(StartAdsWhenReady());
#endif
  }

  void OnDestroy() {
#if UNITY_WEBGL
    return;
#else
    if (instance != this) {
      return;
    }

    instance = null;
    LevelPlay.OnInitSuccess -= OnInitSuccess;
    LevelPlay.OnInitFailed -= OnInitFailed;

    if (interstitialAd != null) {
      interstitialAd.OnAdClosed -= OnAdClosed;
      interstitialAd.OnAdDisplayFailed -= OnAdDisplayFailed;
      interstitialAd.DestroyAd();
      interstitialAd = null;
    }
#endif
  }

#if !UNITY_WEBGL
  /// <summary>
  /// Waits for a privacy choice and ATT, then initializes ads.
  /// </summary>
  private IEnumerator StartAdsWhenReady() {
    string appKey = GetAppKey();
    if (string.IsNullOrEmpty(appKey) ||
        string.IsNullOrEmpty(GetInterstitialAdUnitId())) {
      Debug.LogWarning(
          "LevelPlay App Key or interstitial ad unit ID is missing.");
      yield break;
    }

    while (!AdsConsent.HasDecision()) {
      yield return null;
    }

    ApplyPrivacySettings();
    yield return AttPermission.RequestIfNeeded();

    if (ShouldUseTestAds()) {
      LevelPlay.SetMetaData("is_test_suite", "enable");
    }

    LevelPlay.OnInitSuccess += OnInitSuccess;
    LevelPlay.OnInitFailed += OnInitFailed;
    LevelPlay.Init(appKey);
  }

  /// <summary>
  /// Creates and loads the interstitial after LevelPlay
  /// initializes. config is the SDK initialization result.
  /// </summary>
  void OnInitSuccess(LevelPlayConfiguration config) {
    initialized = true;
    interstitialAd =
        new LevelPlayInterstitialAd(GetInterstitialAdUnitId());
    interstitialAd.OnAdClosed += OnAdClosed;
    interstitialAd.OnAdDisplayFailed += OnAdDisplayFailed;
    interstitialAd.LoadAd();

    if (ShouldUseTestAds()) {
      LevelPlay.LaunchTestSuite();
    }
  }

  /// <summary>
  /// Logs a LevelPlay initialization failure. error describes
  /// the cause.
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
  /// Reloads after a failed interstitial display. adInfo and
  /// error describe the failed show attempt.
  /// </summary>
  void OnAdDisplayFailed(
      LevelPlayAdInfo adInfo, LevelPlayAdError error) {
    Debug.LogWarning(
        "LevelPlay interstitial failed to display: " + error);
    if (interstitialAd != null) {
      interstitialAd.LoadAd();
    }
  }

  /// <summary>
  /// Shows the interstitial when LevelPlay reports it is ready.
  /// </summary>
  void ShowInterstitialIfReady() {
    if (!initialized) {
      return;
    }

    if (interstitialAd != null && interstitialAd.IsAdReady()) {
      interstitialAd.ShowAd();
    }
  }

  /// <summary>
  /// Returns true only for editor or development test ads.
  /// </summary>
  bool ShouldUseTestAds() {
    return isTestAd && (Debug.isDebugBuild || Application.isEditor);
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
  /// Returns the interstitial ad unit ID for the current
  /// platform.
  /// </summary>
  string GetInterstitialAdUnitId() {
#if UNITY_IOS
    return iosInterstitialAdUnitId;
#else
    return androidInterstitialAdUnitId;
#endif
  }
#endif
}
