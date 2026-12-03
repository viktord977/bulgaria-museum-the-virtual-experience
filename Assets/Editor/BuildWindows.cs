using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// One-step Windows build: menu "Museum > Build Windows" or build-windows.cmd.
/// The result in Build/Windows includes the install and uninstall scripts.
/// </summary>
public static class BuildWindows
{
    private const string OutputFolder = "Build/Windows";
    private const string ExecutableName = "BulgariaVirtualMuseum.exe";

    [MenuItem("Museum/Build Windows")]
    public static void Build()
    {
        if (Directory.Exists(OutputFolder))
            Directory.Delete(OutputFolder, true);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = Path.Combine(OutputFolder, ExecutableName),
            target = BuildTarget.StandaloneWindows64,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Windows build failed: " + report.summary.result);
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        // Debug symbol folders are for developers and must not be shipped.
        foreach (string folder in Directory.GetDirectories(OutputFolder))
        {
            if (folder.Contains("DontShip") || folder.Contains("DoNotShip"))
                Directory.Delete(folder, true);
        }

        foreach (string file in Directory.GetFiles("Installer"))
            File.Copy(file, Path.Combine(OutputFolder, Path.GetFileName(file)), true);

        foreach (string file in new[] { "LICENSE", "CREDITS.md" })
            File.Copy(file, Path.Combine(OutputFolder, file), true);

        Debug.Log("Windows build ready in " + Path.GetFullPath(OutputFolder));
    }
}
