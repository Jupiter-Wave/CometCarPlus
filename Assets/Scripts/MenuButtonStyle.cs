using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Applies the START and CARS label metrics to a runtime
/// menu button.
/// </summary>
public static class MenuButtonStyle {
  /// <summary>
  /// Matches START and CARS: arcade 160 at half scale, Best
  /// Fit off, and a 2.5 px red outline. button is the labeled
  /// menu button.
  /// </summary>
  public static void MatchStart(GameObject button) {
    if (button == null) {
      return;
    }

    Text[] labels = button.GetComponentsInChildren<Text>(true);
    for (int i = 0; i < labels.Length; i++) {
      bool outline = labels[i].gameObject.name.EndsWith("Outline");
      StyleLabel(labels[i].transform, outline);
    }
  }

  /// <summary>
  /// Applies the START label metrics to one text object.
  /// labelTransform is Text or TextOutline. outline is true
  /// for the red shadow copy.
  /// </summary>
  private static void StyleLabel(
      Transform labelTransform, bool outline) {
    if (labelTransform == null) {
      return;
    }

    labelTransform.localScale = new Vector3(0.5f, 0.5f, 1f);
    RectTransform rect = labelTransform as RectTransform;
    if (rect != null && outline) {
      rect.offsetMin = new Vector2(2.5f, -2.5f);
      rect.offsetMax = new Vector2(2.5f, -2.5f);
    }

    Text label = labelTransform.GetComponent<Text>();
    if (label == null) {
      return;
    }

    label.fontSize = 160;
    label.resizeTextForBestFit = false;
    label.resizeTextMaxSize = 160;
  }
}
