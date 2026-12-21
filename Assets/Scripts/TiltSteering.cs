using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Reads phone tilt relative to the pose at the start of a run.
/// In the editor, arrow keys or WASD stand in for the sensor.
/// </summary>
public sealed class TiltSteering {
  private const float DeadZone = 0.06f;
  private const float FullTilt = 0.38f;
  private const float MinSampleSqr = 0.01f;
  private const int CalibrationFrames = 12;

  private Vector3 _rest;
  private Vector3 _sum;
  private int _samples;
  private bool _ready;

  /// <summary>
  /// Enables the accelerometer when the device has one.
  /// </summary>
  public TiltSteering() {
    EnableDevice();
  }

  /// <summary>
  /// Turns on the accelerometer. Safe to call more than once.
  /// </summary>
  public static void EnableDevice() {
    if (Accelerometer.current != null) {
      InputSystem.EnableDevice(Accelerometer.current);
    }
  }

  /// <summary>
  /// Returns a screen-space steer vector. x is right, y is up.
  /// Magnitude is 0 to 1. Returns false while calibrating or idle.
  /// </summary>
  public bool TryGetSteer(out Vector2 steer) {
    steer = Vector2.zero;
    Vector3 sample;
    if (!TryReadSample(out sample)) {
      return false;
    }

    if (!_ready) {
      _sum += sample;
      _samples++;
      if (_samples >= CalibrationFrames) {
        _rest = _sum / _samples;
        _ready = true;
      }
      return false;
    }

    Vector2 delta = new Vector2(
        sample.x - _rest.x, sample.y - _rest.y);
    float magnitude = delta.magnitude;
    if (magnitude <= DeadZone) {
      return false;
    }

    float strength = Mathf.Clamp01(
        (magnitude - DeadZone) / (FullTilt - DeadZone));
    steer = delta.normalized * strength;
    return true;
  }

  /// <summary>
  /// Reads one gravity sample. sample is acceleration in g.
  /// Returns false when the sensor has not produced data yet.
  /// </summary>
  private static bool TryReadSample(out Vector3 sample) {
    sample = Vector3.zero;
    if (Accelerometer.current != null) {
      sample = Accelerometer.current.acceleration.ReadValue();
      if (sample.sqrMagnitude >= MinSampleSqr) {
        return true;
      }
    }

#if UNITY_EDITOR
    return TryReadKeyboard(out sample);
#else
    return false;
#endif
  }

#if UNITY_EDITOR
  /// <summary>
  /// Builds a fake upright pose plus arrow-key or WASD tilt.
  /// sample is the simulated acceleration. Always returns true.
  /// </summary>
  private static bool TryReadKeyboard(out Vector3 sample) {
    float x = 0f;
    float y = -1f;
    Keyboard keyboard = Keyboard.current;
    if (keyboard != null) {
      if (keyboard.leftArrowKey.isPressed ||
          keyboard.aKey.isPressed) {
        x -= 0.4f;
      }
      if (keyboard.rightArrowKey.isPressed ||
          keyboard.dKey.isPressed) {
        x += 0.4f;
      }
      if (keyboard.downArrowKey.isPressed ||
          keyboard.sKey.isPressed) {
        y -= 0.4f;
      }
      if (keyboard.upArrowKey.isPressed ||
          keyboard.wKey.isPressed) {
        y += 0.4f;
      }
    }

    sample = new Vector3(x, y, 0f);
    return true;
  }
#endif
}
