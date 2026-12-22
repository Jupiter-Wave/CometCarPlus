using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Insets root overlay canvases to the device safe area so
/// menu controls stay clear of notches and system bars.
/// </summary>
public static class SafeAreaFitter {
  /// <summary>
  /// Hooks scene loads so newly opened canvases are fitted.
  /// </summary>
  [RuntimeInitializeOnLoadMethod(
      RuntimeInitializeLoadType.AfterSceneLoad)]
  private static void Bootstrap() {
    SceneManager.sceneLoaded -= OnSceneLoaded;
    SceneManager.sceneLoaded += OnSceneLoaded;
    FitLoadedCanvases();
  }

  /// <summary>
  /// Fits canvases after a scene loads. scene is the loaded
  /// scene. mode is unused load metadata.
  /// </summary>
  private static void OnSceneLoaded(
      Scene scene, LoadSceneMode mode) {
    FitLoadedCanvases();
  }

  /// <summary>
  /// Adds a fitter to every root canvas in the open scenes.
  /// </summary>
  private static void FitLoadedCanvases() {
    Canvas[] canvases = Object.FindObjectsByType<Canvas>(
        FindObjectsInactive.Exclude, FindObjectsSortMode.None);
    for (int i = 0; i < canvases.Length; i++) {
      Canvas canvas = canvases[i];
      if (canvas == null || !canvas.isRootCanvas) {
        continue;
      }

      if (canvas.GetComponent<SafeAreaDriver>() == null) {
        canvas.gameObject.AddComponent<SafeAreaDriver>();
      }
    }
  }
}

/// <summary>
/// Applies Screen.safeArea to this canvas RectTransform.
/// </summary>
public sealed class SafeAreaDriver : MonoBehaviour {
  private Rect lastSafeArea;
  private Vector2Int lastScreen;

  /// <summary>
  /// Fits once when the canvas appears.
  /// </summary>
  private void OnEnable() {
    Apply();
  }

  /// <summary>
  /// Refits when the safe area or screen size changes.
  /// </summary>
  private void Update() {
    if (Screen.safeArea != lastSafeArea ||
        Screen.width != lastScreen.x ||
        Screen.height != lastScreen.y) {
      Apply();
    }
  }

  /// <summary>
  /// Writes the current safe-area anchors onto this rect.
  /// </summary>
  private void Apply() {
    RectTransform rect = transform as RectTransform;
    if (rect == null || Screen.width <= 0 || Screen.height <= 0) {
      return;
    }

    Rect safe = Screen.safeArea;
    lastSafeArea = safe;
    lastScreen = new Vector2Int(Screen.width, Screen.height);

    Vector2 min = safe.position;
    Vector2 max = safe.position + safe.size;
    min.x /= Screen.width;
    min.y /= Screen.height;
    max.x /= Screen.width;
    max.y /= Screen.height;
    rect.anchorMin = min;
    rect.anchorMax = max;
    rect.offsetMin = Vector2.zero;
    rect.offsetMax = Vector2.zero;
  }
}
