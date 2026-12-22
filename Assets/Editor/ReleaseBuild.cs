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
      EditorUserBuildSettings.buildAppBundle = true;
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
    PlayerSettings.Android.bundleVersionCode = parsedBuildNumber;
    PlayerSettings.iOS.buildNumber = parsedBuildNumber.ToString();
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
    string[] args = Environment.GetCommandLineArgs();
    for (int i = 0; i < args.Length - 1; i++) {
      if (args[i] == name) {
        return args[i + 1];
      }
    }

    Fail("Missing required argument " + name);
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
