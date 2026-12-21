using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sets the editor Game view to a portrait phone preview so Play
/// matches the iOS and Android layout.
/// </summary>
[InitializeOnLoad]
public static class PortraitGameView {
  private const string SizeName = "Portrait Phone 1080x1920";
  private const int Width = 1080;
  private const int Height = 1920;
  private const string DoneKey = "CometCar.PortraitGameView.Done";

  static PortraitGameView() {
    SessionState.SetBool(DoneKey, false);
    EditorApplication.update += TryApply;
  }

  /// <summary>
  /// Menu entry that reapplies the portrait Game view size.
  /// </summary>
  [MenuItem("Comet Car/Use Portrait Game View")]
  public static void ApplyFromMenu() {
    SessionState.SetBool(DoneKey, false);
    TryApply();
  }

  /// <summary>
  /// Adds the portrait size if needed, then selects it.
  /// </summary>
  private static void TryApply() {
    if (EditorApplication.isCompiling || EditorApplication.isUpdating) {
      return;
    }

    if (SessionState.GetBool(DoneKey, false)) {
      EditorApplication.update -= TryApply;
      return;
    }

    if (!SelectPortraitSize()) {
      return;
    }

    SessionState.SetBool(DoneKey, true);
    EditorApplication.update -= TryApply;
  }

  /// <summary>
  /// Selects the portrait Game view size. Returns false if the
  /// Game view window is not ready yet.
  /// </summary>
  private static bool SelectPortraitSize() {
    Type gameViewType = typeof(Editor).Assembly.GetType(
        "UnityEditor.GameView");
    if (gameViewType == null) {
      return false;
    }

    EditorWindow gameView = EditorWindow.GetWindow(
        gameViewType, false, null, false);
    if (gameView == null) {
      return false;
    }

    int index = FindOrAddPortraitSize();
    if (index < 0) {
      return false;
    }

    MethodInfo selectSize = gameViewType.GetMethod(
        "SizeSelectionCallback",
        BindingFlags.Instance | BindingFlags.Public |
        BindingFlags.NonPublic);
    if (selectSize == null) {
      return false;
    }

    selectSize.Invoke(gameView, new object[] { index, null });
    FitGameView(gameViewType, gameView);
    gameView.Repaint();
    return true;
  }

  /// <summary>
  /// Scales the Game view so the full portrait frame is visible.
  /// gameViewType is the internal GameView type. gameView is the
  /// open Game view window.
  /// </summary>
  private static void FitGameView(Type gameViewType, EditorWindow gameView) {
    PropertyInfo minScale = gameViewType.GetProperty(
        "minScale",
        BindingFlags.Instance | BindingFlags.Public |
        BindingFlags.NonPublic);
    MethodInfo snapZoom = gameViewType.GetMethod(
        "SnapZoom",
        BindingFlags.Instance | BindingFlags.Public |
        BindingFlags.NonPublic);
    if (minScale == null || snapZoom == null) {
      return;
    }

    snapZoom.Invoke(gameView, new object[] { minScale.GetValue(gameView) });
  }

  /// <summary>
  /// Returns the Game view size index for the portrait phone size.
  /// </summary>
  private static int FindOrAddPortraitSize() {
    Type sizesType = typeof(Editor).Assembly.GetType(
        "UnityEditor.GameViewSizes");
    Type groupType = typeof(Editor).Assembly.GetType(
        "UnityEditor.GameViewSizeGroupType");
    if (sizesType == null || groupType == null) {
      return -1;
    }

    Type singletonType = typeof(ScriptableSingleton<>).MakeGenericType(
        sizesType);
    object sizes = singletonType.GetProperty("instance").GetValue(
        null, null);
    object group = sizesType.GetMethod("GetGroup").Invoke(
        sizes, new object[] { GetCurrentGroup(sizesType) });

    int existing = IndexOfSize(group, SizeName);
    if (existing >= 0) {
      return existing;
    }

    AddPortraitSize(group);
    sizesType.GetMethod("SaveToHDD").Invoke(sizes, null);
    return IndexOfSize(group, SizeName);
  }

  /// <summary>
  /// Returns the Game view size group for the active build target.
  /// sizesType is the internal GameViewSizes type.
  /// </summary>
  private static object GetCurrentGroup(Type sizesType) {
    PropertyInfo current = sizesType.GetProperty(
        "currentGroupType",
        BindingFlags.Instance | BindingFlags.Public |
        BindingFlags.NonPublic);
    object sizes = typeof(ScriptableSingleton<>)
        .MakeGenericType(sizesType)
        .GetProperty("instance")
        .GetValue(null, null);
    return current.GetValue(sizes, null);
  }

  /// <summary>
  /// Finds a Game view size by display name. group is the size
  /// group. name is the label to match.
  /// </summary>
  private static int IndexOfSize(object group, string name) {
    string[] texts = (string[])group.GetType()
        .GetMethod("GetDisplayTexts")
        .Invoke(group, null);
    for (int i = 0; i < texts.Length; i++) {
      if (texts[i].Contains(name) ||
          texts[i].Contains("1080x1920") ||
          texts[i].Contains("16:9 Portrait")) {
        if (texts[i].Contains(name) ||
            texts[i].Contains("1080x1920")) {
          return i;
        }
      }
    }

    for (int i = 0; i < texts.Length; i++) {
      if (texts[i].Contains("16:9 Portrait")) {
        return i;
      }
    }

    return -1;
  }

  /// <summary>
  /// Adds a fixed 1080x1920 portrait size to the Game view group.
  /// group is the current Game view size group.
  /// </summary>
  private static void AddPortraitSize(object group) {
    Assembly editorAssembly = typeof(Editor).Assembly;
    Type sizeType = editorAssembly.GetType("UnityEditor.GameViewSize");
    Type sizeKind = editorAssembly.GetType(
        "UnityEditor.GameViewSizeType");
    object fixedResolution = Enum.Parse(sizeKind, "FixedResolution");
    object size = Activator.CreateInstance(
        sizeType, fixedResolution, Width, Height, SizeName);
    group.GetType().GetMethod("AddCustomSize").Invoke(
        group, new object[] { size });
  }
}
