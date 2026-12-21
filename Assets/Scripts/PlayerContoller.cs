using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerContoller : MonoBehaviour {
  public GameObject playerExplosion;

  // player controls and other variables that handle player movement via touch control
  [Range(0.0f, 10.0f)] // create a slider in the editor and set limits on moveSpeed
  public float moveSpeed = 3f;
  Vector3 _touchPosition;
  Rigidbody2D _rb;
  Vector3 _direction;

  // handles restraining movement to surface of planet
  public GameObject planet;
  private float _radius = 1.18f;

  [HideInInspector]
  public bool playerCanMove = true;

  // store references to components on the gameObject
  RectTransform _rectTransform;
  Animator _animator;
  TiltSteering _tiltSteering;
  private const float TiltSpeedScale = 2f;

  void Awake() {
    _rb = GetComponent<Rigidbody2D>();
    if (_rb == null) { // if AudioSource is missing
      Debug.LogWarning(
          "Rigidbody2D component missing from this gameobject. Adding one.");
      // let's just add the AudioSource component dynamically
      _rb = gameObject.AddComponent<Rigidbody2D>();
    }
    // Physics torque would otherwise spin the car off the surface.
    _rb.freezeRotation = true;

    _rectTransform = GetComponent<RectTransform>();
    if (_rectTransform == null) {
      Debug.LogWarning(
          "Rect Transform component is missing from this game object. Adding one.");
      _rectTransform = gameObject.AddComponent<RectTransform>();
    }

    if (PlayerPrefManager.UsesTilt()) {
      _tiltSteering = new TiltSteering();
    }
  }

  void Update() {
    // exit update if player cannot move or game is paused
    if (!playerCanMove || (Time.timeScale == 0f)) {
      return;
    }

    if (PlayerPrefManager.UsesTilt()) {
      ApplyTiltMovement();
    } else {
      ApplyTouchMovement();
    }

    // Keep the car on the planet and facing outward. The offset
    // must be normalized before it is used as a surface normal.
    Vector2 offset =
        _rectTransform.anchoredPosition - (Vector2)planet.transform.position;
    if (offset.sqrMagnitude > Mathf.Epsilon) {
      offset.Normalize();
      float angle =
          Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg - 90f;
      _rectTransform.rotation = Quaternion.Euler(0f, 0f, angle);
      _rectTransform.anchoredPosition = offset * _radius;
    }
  }

  /// <summary>
  /// Follows a held finger or mouse button. The car stops when
  /// the pointer is released.
  /// </summary>
  private void ApplyTouchMovement() {
    Vector2 screenPosition;
    bool released;
    if (!TryGetPrimaryPointer(
            out screenPosition, out released)) {
      return;
    }

    _touchPosition = Camera.main.ScreenToWorldPoint(screenPosition);
    _touchPosition.z = 0;
    _direction = (_touchPosition - transform.position);
    _rb.linearVelocity =
        new Vector2(_direction.x, _direction.y) * moveSpeed;

    if (released) {
      _rb.linearVelocity = Vector2.zero;
    }
  }

  /// <summary>
  /// Moves the car in the current tilt direction. The car stops
  /// while the sensor calibrates or the phone is near level.
  /// </summary>
  private void ApplyTiltMovement() {
    Vector2 steer;
    if (_tiltSteering != null &&
        _tiltSteering.TryGetSteer(out steer)) {
      _rb.linearVelocity = steer * moveSpeed * TiltSpeedScale;
      return;
    }

    _rb.linearVelocity = Vector2.zero;
  }

  /// <summary>
  /// Reads the active finger or mouse button.
  /// screenPosition is the pointer position in pixels. released
  /// is true on the lift frame. Returns false when idle.
  /// </summary>
  private static bool TryGetPrimaryPointer(
      out Vector2 screenPosition, out bool released) {
    screenPosition = Vector2.zero;
    released = false;

    if (TryReadPointer(
            Touchscreen.current, out screenPosition, out released)) {
      return true;
    }

    if (TryReadPointer(
            Mouse.current, out screenPosition, out released)) {
      return true;
    }

    return TryReadPointer(
        Pointer.current, out screenPosition, out released);
  }

  /// <summary>
  /// Reads press state from one pointer device.
  /// pointer is a touchscreen or mouse. screenPosition and
  /// released match TryGetPrimaryPointer. Returns false when
  /// the device is missing or idle.
  /// </summary>
  private static bool TryReadPointer(
      Pointer pointer, out Vector2 screenPosition,
      out bool released) {
    screenPosition = Vector2.zero;
    released = false;
    if (pointer == null) {
      return false;
    }

    released = pointer.press.wasReleasedThisFrame;
    if (!pointer.press.isPressed && !released) {
      return false;
    }

    screenPosition = pointer.position.ReadValue();
    return true;
  }

  /// <summary>
  /// Stops the car and switches the body to kinematic so physics
  /// forces no longer move it.
  /// </summary>
  void FreezeMotion() {
    playerCanMove = false;
    _rb.linearVelocity = new Vector2(0, 0);
    _rb.bodyType = RigidbodyType2D.Kinematic;
  }

  // public function to kill the player when they have a fall death
  public void ImpactPlayer() {
    if (playerCanMove) {
      StartCoroutine(KillPlayer());
    }
  }

  // this code runs when meteor hits player
  IEnumerator KillPlayer() {
    if (playerCanMove) {
      FreezeMotion();
      Instantiate(playerExplosion, transform.position, transform.rotation);
      Object.Destroy(this.gameObject);

      if (GameManager.gm) {
        GameManager.gm.EndGame(); // end the game, stops score from being updated
      }

      // After waiting tell the GameManager to activate restart buttons
      yield return new WaitForSeconds(3.0f);
    }
  }
}
