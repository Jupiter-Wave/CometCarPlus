using UnityEditor;
using UnityEditor.Callbacks;
#if UNITY_IOS
using System.IO;
using UnityEditor.iOS.Xcode;
#endif

/// <summary>
/// Adds SafariServices, ATT, and the motion usage string for
/// iOS player builds.
/// </summary>
public static class IosSafariViewPostProcess {
  /// <summary>
  /// Links SafariServices.framework and writes the motion
  /// usage description. target is the build target.
  /// pathToBuiltProject is the Xcode path.
  /// </summary>
  [PostProcessBuild]
  public static void OnPostProcessBuild(
      BuildTarget target, string pathToBuiltProject) {
#if UNITY_IOS
    if (target != BuildTarget.iOS) {
      return;
    }

    string projectPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
    PBXProject project = new PBXProject();
    project.ReadFromFile(projectPath);

    string mainTarget = project.GetUnityMainTargetGuid();
    string frameworkTarget = project.GetUnityFrameworkTargetGuid();
    project.AddFrameworkToProject(
        mainTarget, "SafariServices.framework", false);
    project.AddFrameworkToProject(
        frameworkTarget, "SafariServices.framework", false);
    project.AddFrameworkToProject(
        mainTarget, "AppTrackingTransparency.framework", false);
    project.AddFrameworkToProject(
        frameworkTarget, "AppTrackingTransparency.framework",
        false);
    project.WriteToFile(projectPath);

    string plistPath = Path.Combine(pathToBuiltProject, "Info.plist");
    PlistDocument plist = new PlistDocument();
    plist.ReadFromFile(plistPath);
    plist.root.SetString(
        "NSMotionUsageDescription",
        "Motion is used to steer the car when tilt controls are on.");
    plist.root.SetString(
        "NSUserTrackingUsageDescription",
        "This identifier is used to show more relevant ads.");
    plist.WriteToFile(plistPath);
#endif
  }
}
