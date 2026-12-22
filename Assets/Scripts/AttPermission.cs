using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// Requests App Tracking Transparency on iOS before ads start.
/// Other platforms return immediately.
/// </summary>
public static class AttPermission {
#if UNITY_IOS && !UNITY_EDITOR
  private delegate void AttCallback(int status);

  [DllImport("__Internal")]
  private static extern int CometCarAttGetStatus();

  [DllImport("__Internal")]
  private static extern void CometCarAttRequest(AttCallback callback);

  private static bool finished;
#endif

  /// <summary>
  /// Waits until the ATT prompt is answered, or skips when ATT
  /// does not apply.
  /// </summary>
  public static IEnumerator RequestIfNeeded() {
#if UNITY_IOS && !UNITY_EDITOR
    if (CometCarAttGetStatus() != 0) {
      yield break;
    }

    finished = false;
    CometCarAttRequest(OnAttFinished);
    while (!finished) {
      yield return null;
    }
#else
    yield break;
#endif
  }

#if UNITY_IOS && !UNITY_EDITOR
  /// <summary>
  /// Marks the ATT request complete. status is the native
  /// authorization value and is unused.
  /// </summary>
  [AOT.MonoPInvokeCallback(typeof(AttCallback))]
  private static void OnAttFinished(int status) {
    finished = true;
  }
#endif
}
