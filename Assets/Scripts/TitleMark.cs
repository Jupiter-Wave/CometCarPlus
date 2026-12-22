using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Start-screen logo extras for this version: a tilted PLUS
/// badge, and the title car matching the saved selection.
/// </summary>
public static class TitleMark {
  /// <summary>
  /// Adds the PLUS badge and applies the saved car.
  /// canvas is the start-menu canvas. font is the arcade
  /// font. cards are the car buttons, each with a
  /// SelectedString color id.
  /// </summary>
  public static void Apply(Transform canvas, Font font, Button[] cards) {
    CreatePlus(canvas, font);
    ApplyCar(canvas, cards);
  }

  /// <summary>
  /// Sets the title car sprite to the saved color.
  /// canvas is the start-menu canvas. cards supply the
  /// sprites already used on the car buttons.
  /// </summary>
  public static void ApplyCar(Transform canvas, Button[] cards) {
    if (canvas == null) {
      return;
    }

    Transform titleCar = canvas.Find("RedCar");
    Image image = titleCar != null
        ? titleCar.GetComponent<Image>()
        : null;
    if (image == null) {
      return;
    }

    Sprite sprite = SpriteFor(cards, PlayerPrefManager.GetSelectedCar());
    if (sprite == null) {
      return;
    }

    image.sprite = sprite;
    image.color = Color.white;
  }

  /// <summary>
  /// Builds the tilted PLUS mark at the top right of the
  /// title car. canvas is the start-menu canvas. font is
  /// the arcade font. Does nothing if the badge exists.
  /// </summary>
  private static void CreatePlus(Transform canvas, Font font) {
    if (canvas == null || canvas.Find("PlusBadge") != null) {
      return;
    }

    if (font == null) {
      font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    GameObject badge = new GameObject(
        "PlusBadge", typeof(RectTransform));
    badge.transform.SetParent(canvas, false);

    RectTransform rect = badge.GetComponent<RectTransform>();
    rect.anchorMin = new Vector2(0.5f, 1f);
    rect.anchorMax = new Vector2(0.5f, 1f);
    rect.pivot = new Vector2(0.5f, 0.5f);
    rect.sizeDelta = new Vector2(180f, 64f);
    rect.anchoredPosition = PlusPosition(canvas);
    rect.localRotation = Quaternion.Euler(0f, 0f, -18f);

    SettingsUi.CreateLabel(
        badge.transform, "Plus", font, "PLUS", 32,
        new Vector2(0.5f, 0.5f), Vector2.zero,
        new Vector2(180f, 64f), true);
    badge.AddComponent<PlusPulse>();
    PlaceAboveCar(canvas, badge.transform);
  }

  /// <summary>
  /// Returns a top-right offset above the title car.
  /// canvas is the start-menu canvas. Falls back to a
  /// fixed spot when the car is missing.
  /// </summary>
  private static Vector2 PlusPosition(Transform canvas) {
    RectTransform car = canvas.Find("RedCar") as RectTransform;
    if (car == null) {
      return new Vector2(308f, -169f);
    }

    float right = car.anchoredPosition.x
        + car.sizeDelta.x * (1f - car.pivot.x);
    float top = car.anchoredPosition.y
        + car.sizeDelta.y * (1f - car.pivot.y);
    return new Vector2(right - 15f, top + 26f);
  }

  /// <summary>
  /// Draws the badge over the title car and under the menus.
  /// canvas is the start-menu canvas. badge is PlusBadge.
  /// </summary>
  private static void PlaceAboveCar(Transform canvas, Transform badge) {
    Transform car = canvas.Find("RedCar");
    if (car == null) {
      return;
    }

    badge.SetSiblingIndex(car.GetSiblingIndex() + 1);
  }

  /// <summary>
  /// Finds the car-button sprite for a color id.
  /// cards are the select buttons. color is the saved id,
  /// such as "red". Returns null when none match.
  /// </summary>
  private static Sprite SpriteFor(Button[] cards, string color) {
    if (cards == null || string.IsNullOrEmpty(color)) {
      return null;
    }

    for (int i = 0; i < cards.Length; i++) {
      Button card = cards[i];
      if (card == null) {
        continue;
      }

      Transform label =
          card.transform.FindDeepChild("SelectedString");
      Text text = label != null ? label.GetComponent<Text>() : null;
      if (text == null || text.text != color) {
        continue;
      }

      Image image = card.GetComponent<Image>();
      if (image != null) {
        return image.sprite;
      }
    }

    return null;
  }
}
