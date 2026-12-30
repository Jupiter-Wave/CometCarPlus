using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// CI entry point that stamps a tag version and builds one player.
/// </summary>
public static class ReleaseBuild {
  // Google Play requires updates to target Android 16 (API 36).
  private const int PlayMinTargetSdk = 36;
  // Lifts the Android version code above those of the old Play listing.
  private const int AndroidBuildNumberOffset = 1000;

  /// <summary>
  /// Builds the active target. Reads -releaseVersion, -buildNumber,
  /// and -customBuildPath from the Unity command line.
  /// </summary>
  public static void Build() {
    string version = RequireArg("-releaseVersion");
    string buildNumber = RequireArg("-buildNumber");
    string outputPath = RequireArg("-customBuildPath");
    ApplyVersion(version, buildNumber);

    BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
    if (target == BuildTarget.Android) {
      ApplyAndroidReleaseSettings();
    }

    string outputDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
    if (!string.IsNullOrEmpty(outputDir)) {
      Directory.CreateDirectory(outputDir);
    }

    string[] scenes = EditorBuildSettings.scenes
        .Where(scene => scene.enabled)
        .Select(scene => scene.path)
        .ToArray();
    if (scenes.Length == 0) {
      Fail("No enabled scenes in EditorBuildSettings.");
    }

    BuildPlayerOptions options = new BuildPlayerOptions {
      scenes = scenes,
      locationPathName = outputPath,
      target = target,
      options = BuildOptions.None
    };

    BuildReport report = BuildPipeline.BuildPlayer(options);
    if (report.summary.result != BuildResult.Succeeded) {
      Fail("Release build failed: " + report.summary.result);
    }
  }

  /// <summary>
  /// Writes marketing version and store build numbers.
  /// version is MAJOR.MINOR.PATCH. buildNumber is a positive integer.
  /// </summary>
  private static void ApplyVersion(string version, string buildNumber) {
    if (!IsSemVer(version)) {
      Fail("releaseVersion must look like 1.2.3, got: " + version);
    }

    int parsedBuildNumber;
    if (!int.TryParse(buildNumber, out parsedBuildNumber) ||
        parsedBuildNumber < 1) {
      Fail("buildNumber must be a positive integer, got: " + buildNumber);
    }

    PlayerSettings.bundleVersion = version;
    PlayerSettings.Android.bundleVersionCode =
        parsedBuildNumber + AndroidBuildNumberOffset;
    PlayerSettings.iOS.buildNumber = parsedBuildNumber.ToString();
  }

  /// <summary>
  /// Builds an Android App Bundle that meets Play's target API rule.
  /// GameCI skips its built-in script when buildMethod is custom, so
  /// this method applies the SDK and keystore arguments itself.
  /// </summary>
  private static void ApplyAndroidReleaseSettings() {
    EditorUserBuildSettings.buildAppBundle = true;
    ApplyAndroidTargetSdk();
    EnsurePlayTargetSdk();
    EnsureCompileSdkAtLeastTarget();
    ApplyAndroidKeystore();
  }

  /// <summary>
  /// Signs the bundle with the keystore GameCI decodes into the
  /// project root. Fails the build when any keystore value is missing.
  /// </summary>
  private static void ApplyAndroidKeystore() {
    string keystorePath =
        Path.GetFullPath(RequireArg("-androidKeystoreName"));
    if (!File.Exists(keystorePath)) {
      Fail("Android keystore not found: " + keystorePath);
    }

    PlayerSettings.Android.useCustomKeystore = true;
    PlayerSettings.Android.keystoreName = keystorePath;
    PlayerSettings.Android.keystorePass =
        RequireArg("-androidKeystorePass");
    PlayerSettings.Android.keyaliasName =
        RequireArg("-androidKeyaliasName");
    PlayerSettings.Android.keyaliasPass =
        RequireArg("-androidKeyaliasPass");
  }

  /// <summary>
  /// Applies GameCI's -androidTargetSdkVersion when that argument is
  /// present and names a concrete API level.
  /// </summary>
  private static void ApplyAndroidTargetSdk() {
    string requested = FindArg("-androidTargetSdkVersion");
    if (string.IsNullOrEmpty(requested)) {
      return;
    }

    AndroidSdkVersions parsed;
    if (!Enum.TryParse(requested, out parsed) ||
        parsed == AndroidSdkVersions.AndroidApiLevelAuto) {
      Debug.LogWarning(
          "Ignoring androidTargetSdkVersion: " + requested);
      return;
    }

    PlayerSettings.Android.targetSdkVersion = parsed;
  }

  /// <summary>
  /// Raises the Android target API to PlayMinTargetSdk when Player
  /// Settings or the CI argument would ship a lower level.
  /// </summary>
  private static void EnsurePlayTargetSdk() {
    int targetSdk = (int)PlayerSettings.Android.targetSdkVersion;
    if (targetSdk >= PlayMinTargetSdk) {
      return;
    }

    Debug.LogWarning(
        "Raising Android target SDK from " + targetSdk +
        " to " + PlayMinTargetSdk + " for Google Play.");
    PlayerSettings.Android.targetSdkVersion =
        AndroidSdkVersions.AndroidApiLevel36;
  }

  /// <summary>
  /// Keeps the compile API at least as high as the target API.
  /// Automatic compile SDK already uses the highest installed level.
  /// </summary>
  private static void EnsureCompileSdkAtLeastTarget() {
    AndroidSdkVersionFull compileSdk =
        PlayerSettings.Android.compileSdkVersion;
    int targetSdk = (int)PlayerSettings.Android.targetSdkVersion;
    if (compileSdk == null ||
        compileSdk.Major == 0 ||
        compileSdk.Major >= targetSdk) {
      return;
    }

    PlayerSettings.Android.compileSdkVersion =
        new AndroidSdkVersionFull(targetSdk);
  }

  /// <summary>
  /// Returns true when value is three dotted integers.
  /// </summary>
  private static bool IsSemVer(string value) {
    string[] parts = value.Split('.');
    if (parts.Length != 3) {
      return false;
    }

    foreach (string part in parts) {
      int number;
      if (!int.TryParse(part, out number) || number < 0) {
        return false;
      }
    }

    return true;
  }

  /// <summary>
  /// Reads a required command-line argument. name includes the leading dash.
  /// </summary>
  private static string RequireArg(string name) {
    string value = FindArg(name);
    if (string.IsNullOrEmpty(value)) {
      Fail("Missing required argument " + name);
    }

    return value;
  }

  /// <summary>
  /// Returns the value after name, or empty when the argument is absent.
  /// name includes the leading dash.
  /// </summary>
  private static string FindArg(string name) {
    string[] args = Environment.GetCommandLineArgs();
    for (int i = 0; i < args.Length - 1; i++) {
      if (args[i] == name) {
        return args[i + 1];
      }
    }

    return string.Empty;
  }

  /// <summary>
  /// Logs message and exits Unity with a non-zero code.
  /// </summary>
  private static void Fail(string message) {
    Debug.LogError(message);
    EditorApplication.Exit(1);
  }
}
