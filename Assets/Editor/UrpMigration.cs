using System.IO;
using UnityEditor;
using UnityEditor.Rendering.Universal;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// One-shot Built-in RP to URP 2D migration for this project.
/// Runs after scripts compile if Graphics still has no pipeline asset.
/// </summary>
[InitializeOnLoad]
public static class UrpMigration {
  private const string RendererPath =
      "Assets/URPDefaultResources/Default_2D_Renderer.asset";
  private const string PipelinePath =
      "Assets/URPDefaultResources/CometCarUniversalRP.asset";
  private const string DoneKey = "CometCar.UrpMigration.Done";

  static UrpMigration() {
    EditorApplication.update += TryMigrate;
  }

  /// <summary>
  /// Menu entry that reruns the URP 2D migration.
  /// </summary>
  [MenuItem("Comet Car/Migrate to URP 2D")]
  public static void MigrateFromMenu() {
    SessionState.SetBool(DoneKey, false);
    TryMigrate();
  }

  /// <summary>
  /// Creates and assigns URP 2D assets, then converts Built-in materials.
  /// </summary>
  private static void TryMigrate() {
    if (EditorApplication.isCompiling || EditorApplication.isUpdating) {
      return;
    }

    bool alreadyUrp =
        GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset;
    if (SessionState.GetBool(DoneKey, false) && alreadyUrp) {
      EditorApplication.update -= TryMigrate;
      return;
    }

    if (alreadyUrp) {
      SessionState.SetBool(DoneKey, true);
      EditorApplication.update -= TryMigrate;
      return;
    }

    EnsurePipelineAssets();
    ConvertProjectAssets();
    SessionState.SetBool(DoneKey, true);
    EditorApplication.update -= TryMigrate;
    Debug.Log("Comet Car migrated from Built-in Render Pipeline to URP 2D.");
  }

  /// <summary>
  /// Creates the 2D renderer and URP asset, then assigns them in
  /// Graphics and Quality settings.
  /// </summary>
  private static void EnsurePipelineAssets() {
    if (!AssetDatabase.IsValidFolder("Assets/URPDefaultResources")) {
      AssetDatabase.CreateFolder("Assets", "URPDefaultResources");
    }

    Renderer2DData rendererData =
        AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath);
    if (rendererData == null) {
      rendererData = ScriptableObject.CreateInstance<Renderer2DData>();
      AssetDatabase.CreateAsset(rendererData, RendererPath);
    }

    UniversalRenderPipelineAsset pipelineAsset =
        AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(
            PipelinePath);
    if (pipelineAsset == null) {
      pipelineAsset = UniversalRenderPipelineAsset.Create(rendererData);
      AssetDatabase.CreateAsset(pipelineAsset, PipelinePath);
    }

    GraphicsSettings.defaultRenderPipeline = pipelineAsset;

    int qualityCount = QualitySettings.names.Length;
    int currentQuality = QualitySettings.GetQualityLevel();
    for (int i = 0; i < qualityCount; i++) {
      QualitySettings.SetQualityLevel(i, false);
      QualitySettings.renderPipeline = pipelineAsset;
    }
    QualitySettings.SetQualityLevel(currentQuality, false);

    EditorUtility.SetDirty(pipelineAsset);
    AssetDatabase.SaveAssets();
  }

  /// <summary>
  /// Converts Built-in materials and refreshes TMP shaders for URP.
  /// </summary>
  private static void ConvertProjectAssets() {
    Converters.RunInBatchMode("BuiltInToURP2D");
    ImportTmpEssentialResources();
    AssetDatabase.SaveAssets();
  }

  /// <summary>
  /// Reimports TMP Essential Resources so text shaders match URP.
  /// </summary>
  private static void ImportTmpEssentialResources() {
    string packagePath = Path.GetFullPath("Packages/com.unity.ugui");
    string unityPackage = Path.Combine(
        packagePath, "Package Resources/TMP Essential Resources.unitypackage");
    if (!File.Exists(unityPackage)) {
      Debug.LogWarning("TMP Essential Resources package was not found.");
      return;
    }

    UnityEditor.AssetPackage.Package.Import(unityPackage, false);
    CopyTmpShaderIncludes();
  }

  /// <summary>
  /// Copies TMP include files next to newly imported shaders.
  /// </summary>
  private static void CopyTmpShaderIncludes() {
    string sourceDir = "Assets/TextMesh Pro/Resources/Shaders";
    string destDir = "Assets/TextMesh Pro/Shaders";
    if (!AssetDatabase.IsValidFolder(destDir)) {
      return;
    }

    string[] includes = { "TMPro_Properties.cginc", "TMPro.cginc" };
    foreach (string includeName in includes) {
      string source = Path.Combine(sourceDir, includeName);
      string dest = Path.Combine(destDir, includeName);
      if (File.Exists(source) && !File.Exists(dest)) {
        AssetDatabase.CopyAsset(source, dest);
      }
    }
  }
}
