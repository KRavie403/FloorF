using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WebBuild
{
    private const string OUTPUT_PATH = "Builds/Web";

    public static void Build()
    {
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/01. Scenes/Main.unity" },
            locationPathName = OUTPUT_PATH,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"[WebBuild] {report.summary.result}, {report.summary.totalSize} bytes");

        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}
