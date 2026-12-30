using UnityEditor;
using UnityEditor.Callbacks;
#if UNITY_IOS
using System.Collections.Generic;
using System.IO;
using UnityEditor.iOS.Xcode;
#endif

/// <summary>
/// Adds SafariServices, ATT, the motion usage string, and
/// SKAdNetwork IDs for iOS player builds.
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
    AddSkAdNetworkIds(plist.root);
    plist.WriteToFile(plistPath);
#endif
  }

#if UNITY_IOS
  /// <summary>
  /// Merges the IDs in SkAdNetworkIds.txt into the SKAdNetworkItems
  /// array of root, skipping IDs that LevelPlay already added.
  /// </summary>
  private static void AddSkAdNetworkIds(PlistElementDict root) {
    const string itemsKey = "SKAdNetworkItems";
    const string idKey = "SKAdNetworkIdentifier";

    PlistElementArray items = root.values.ContainsKey(itemsKey)
        ? root[itemsKey].AsArray()
        : root.CreateArray(itemsKey);

    HashSet<string> seen = new HashSet<string>();
    foreach (PlistElement item in items.values) {
      seen.Add(item.AsDict()[idKey].AsString());
    }

    foreach (string line in
        File.ReadAllLines("Assets/Editor/SkAdNetworkIds.txt")) {
      string id = line.Trim();
      if (id.Length > 0 && seen.Add(id)) {
        items.AddDict().SetString(idKey, id);
      }
    }
  }
#endif
}
