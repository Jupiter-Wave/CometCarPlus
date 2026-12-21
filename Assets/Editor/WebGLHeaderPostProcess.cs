using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;

/// <summary>
/// Writes static-host header files into WebGL builds so
/// .wasm files are served as application/wasm.
/// </summary>
public static class WebGLHeaderPostProcess {
  private const string NetlifyHeaders =
      "/Build/*.wasm\n" +
      "  Content-Type: application/wasm\n" +
      "\n" +
      "/Build/*.wasm.br\n" +
      "  Content-Type: application/wasm\n" +
      "\n" +
      "/Build/*.wasm.gz\n" +
      "  Content-Type: application/wasm\n" +
      "\n" +
      "/Build/*.js.br\n" +
      "  Content-Type: application/javascript\n" +
      "\n" +
      "/Build/*.js.gz\n" +
      "  Content-Type: application/javascript\n";

  private const string ApacheHtaccess =
      "<IfModule mod_mime.c>\n" +
      "  AddType application/wasm .wasm\n" +
      "  RemoveType .br\n" +
      "  RemoveLanguage .br\n" +
      "  AddEncoding br .br\n" +
      "  AddType application/octet-stream .data.br\n" +
      "  AddType application/wasm .wasm.br\n" +
      "  AddType application/javascript .js.br\n" +
      "  RemoveType .gz\n" +
      "  AddEncoding gzip .gz\n" +
      "  AddType application/octet-stream .data.gz\n" +
      "  AddType application/wasm .wasm.gz\n" +
      "  AddType application/javascript .js.gz\n" +
      "</IfModule>\n";

  /// <summary>
  /// Adds _headers and .htaccess after a WebGL player build.
  /// target is the build target. pathToBuiltProject is the
  /// output folder.
  /// </summary>
  [PostProcessBuild]
  public static void OnPostProcessBuild(
      BuildTarget target, string pathToBuiltProject) {
    if (target != BuildTarget.WebGL) {
      return;
    }

    File.WriteAllText(
        Path.Combine(pathToBuiltProject, "_headers"),
        NetlifyHeaders);
    File.WriteAllText(
        Path.Combine(pathToBuiltProject, ".htaccess"),
        ApacheHtaccess);

    string buildDir = Path.Combine(pathToBuiltProject, "Build");
    if (Directory.Exists(buildDir)) {
      File.WriteAllText(
          Path.Combine(buildDir, ".htaccess"), ApacheHtaccess);
    }
  }
}
