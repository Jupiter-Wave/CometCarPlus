using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Applies START and CARS label metrics to a runtime menu
/// button, with an optional smaller scale.
/// </summary>
public static class MenuButtonStyle {
  private const int StartFontSize = 160;

  /// <summary>
  /// Styles a menu button like START at the given scale.
  /// button is the labeled menu button. scale is the text
  /// local scale; START uses 0.5.
  /// </summary>
  public static void Apply(GameObject button, float scale) {
    if (button == null) {
      return;
    }

    Text[] labels = button.GetComponentsInChildren<Text>(true);
    for (int i = 0; i < labels.Length; i++) {
      bool outline = labels[i].gameObject.name.EndsWith("Outline");
      StyleLabel(labels[i].transform, outline, scale);
    }
  }

  /// <summary>
  /// Applies arcade label metrics to one text object.
  /// labelTransform is Text or TextOutline. outline is true
  /// for the red shadow copy. scale is the text local scale.
  /// </summary>
  private static void StyleLabel(
      Transform labelTransform, bool outline, float scale) {
    if (labelTransform == null) {
      return;
    }

    labelTransform.localScale = new Vector3(scale, scale, 1f);
    RectTransform rect = labelTransform as RectTransform;
    if (rect != null && outline) {
      float shift = 5f * scale;
      rect.offsetMin = new Vector2(shift, -shift);
      rect.offsetMax = new Vector2(shift, -shift);
    }

    Text label = labelTransform.GetComponent<Text>();
    if (label == null) {
      return;
    }

    label.fontSize = StartFontSize;
    label.resizeTextForBestFit = false;
    label.resizeTextMaxSize = StartFontSize;
  }
}
