using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Locks the player to portrait and keeps the portrait playfield
/// framed on tall phone screens.
/// </summary>
public static class MobilePortrait {
  private const float DesignAspect = 800f / 1410f;
  private const float DesignOrthoSize = 5f;

  /// <summary>
  /// Applies portrait orientation before the first scene loads.
  /// </summary>
  [RuntimeInitializeOnLoadMethod(
      RuntimeInitializeLoadType.BeforeSceneLoad)]
  private static void LockOrientation() {
    Screen.autorotateToPortrait = true;
    Screen.autorotateToPortraitUpsideDown = false;
    Screen.autorotateToLandscapeLeft = false;
    Screen.autorotateToLandscapeRight = false;
    // WebGL maps this to screen.orientation.lock(), which
    // desktop browsers and iOS Safari reject. Native players
    // still lock to portrait.
#if !UNITY_WEBGL || UNITY_EDITOR
    Screen.orientation = ScreenOrientation.Portrait;
#endif
    SceneManager.sceneLoaded -= OnSceneLoaded;
    SceneManager.sceneLoaded += OnSceneLoaded;
  }

  /// <summary>
  /// Reframes the main camera after a scene loads. scene is the
  /// loaded scene. mode is unused load metadata.
  /// </summary>
  private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
    FitCamera();
  }

  /// <summary>
  /// Keeps the designed playfield width visible on narrow screens.
  /// </summary>
  private static void FitCamera() {
    Camera camera = Camera.main;
    if (camera == null || !camera.orthographic) {
      return;
    }

    if (camera.aspect < DesignAspect) {
      camera.orthographicSize =
          DesignOrthoSize * DesignAspect / camera.aspect;
    } else {
      camera.orthographicSize = DesignOrthoSize;
    }
  }
}
