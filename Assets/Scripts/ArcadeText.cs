using UnityEngine;

/// <summary>
/// Spacing helpers for the ArcadeClassic font. Letter advances
/// sit almost on the ink, and the word space is about a quarter
/// of a letter, so sentences and hard outlines run together.
/// </summary>
public static class ArcadeText {
  /// <summary>
  /// Inserts two spaces between letters. text is the raw label.
  /// A real word space becomes a wider gap. The font's own
  /// space is only about a quarter of a letter, so one space
  /// is not enough to clear the red shadow. Returns the
  /// spaced string.
  /// </summary>
  public static string Spread(string text) {
    if (string.IsNullOrEmpty(text)) {
      return text;
    }

    System.Text.StringBuilder builder =
        new System.Text.StringBuilder(text.Length * 3);
    for (int i = 0; i < text.Length; i++) {
      char letter = text[i];
      if (letter == ' ') {
        builder.Append("    ");
        continue;
      }

      if (builder.Length > 0 &&
          builder[builder.Length - 1] != ' ') {
        builder.Append("  ");
      }
      builder.Append(letter);
    }
    return builder.ToString();
  }

  /// <summary>
  /// Returns a shadow offset that stays inside the font's
  /// gap. fontSize is the label size in pixels.
  /// </summary>
  public static Vector2 OutlineShift(int fontSize) {
    float shift = Mathf.Clamp(fontSize * 0.045f, 1.2f, 3f);
    return new Vector2(shift, -shift);
  }

  /// <summary>
  /// Spreads arcade sentences and leaves other fonts alone.
  /// font is the label font. text is the raw string.
  /// </summary>
  public static string ForFont(Font font, string text) {
    if (font != null
        && font.name.ToLowerInvariant().Contains("arcade")
        && text != null && text.IndexOf(' ') >= 0) {
      return Spread(text);
    }
    return text;
  }
}
