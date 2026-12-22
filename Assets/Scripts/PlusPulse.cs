using UnityEngine;

/// <summary>
/// Subtle looping scale pulse for the title PLUS badge.
/// </summary>
public class PlusPulse : MonoBehaviour {
  private const float Speed = 2.2f;
  private const float Amount = 0.05f;

  /// <summary>
  /// Gently grows and shrinks the PLUS badge.
  /// </summary>
  private void Update() {
    float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * Speed);
    float scale = 1f + Amount * wave;
    transform.localScale = new Vector3(scale, scale, 1f);
  }
}
