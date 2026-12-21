using UnityEditor;
using UnityEditor.Callbacks;
#if UNITY_IOS
using UnityEditor.iOS.Xcode;
#endif

/// <summary>
/// Adds SafariServices so the iOS privacy policy view can compile.
/// </summary>
public static class IosSafariViewPostProcess {
  /// <summary>
  /// Links SafariServices.framework on iOS player builds.
  /// target is the build target. pathToBuiltProject is the Xcode path.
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
    project.WriteToFile(projectPath);
#endif
  }
}
