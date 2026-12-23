using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public static class SamWebGLBuildTool
{
    private const string TRIGGER_PATH = "Temp/build_webgl2.trigger";
    private const string DONE_PATH = @"D:\sam\Temp\webgl_build_20261122.done";

    static SamWebGLBuildTool()
    {
        EditorApplication.update += CheckTriggers;
    }

    private static void CheckTriggers()
    {
        if (!File.Exists(TRIGGER_PATH))
        {
            return;
        }
        if (EditorApplication.isPlaying || EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            return;
        }
        try
        {
            File.Delete(TRIGGER_PATH);
        }
        catch
        {
            return;
        }
        BuildWebGL2();
    }

    [MenuItem("Tools/WebGL/Build WebGL 2")]
    public static void BuildWebGL2()
    {
        List<string> lines = new List<string>();
        bool succeeded = false;
        try
        {
            string tempDir = Path.GetDirectoryName(DONE_PATH);
            if (!string.IsNullOrEmpty(tempDir) && !Directory.Exists(tempDir))
            {
                Directory.CreateDirectory(tempDir);
            }

            string outDir = "Builds/WebGL/2";
            if (!Directory.Exists(outDir))
            {
                Directory.CreateDirectory(outDir);
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            {
                Debug.Log("[SamWebGLBuildTool] Switching activeBuildTarget to WebGL...");
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            }

            string[] scenes = new string[]
            {
                "Assets/Client/Main.unity",
                "Assets/Resources/Update/Transition.unity"
            };

            BuildPlayerOptions opts = new BuildPlayerOptions();
            opts.scenes = scenes;
            opts.locationPathName = outDir;
            opts.target = BuildTarget.WebGL;
            opts.targetGroup = BuildTargetGroup.WebGL;
            opts.options = BuildOptions.None;

            Debug.Log("[SamWebGLBuildTool] Starting WebGL build to " + Path.GetFullPath(outDir));
            BuildReport report = BuildPipeline.BuildPlayer(opts);
            BuildSummary summary = report.summary;
            succeeded = summary.result == BuildResult.Succeeded;

            lines.Add(succeeded ? "SUCCEEDED" : "FAILED");
            lines.Add(string.Format(
                "result={0}, time={1:F1}s, size={2} bytes, errors={3}, warnings={4}, output={5}",
                summary.result,
                summary.totalTime.TotalSeconds,
                summary.totalSize,
                summary.totalErrors,
                summary.totalWarnings,
                summary.outputPath
            ));

            if (report.steps != null)
            {
                for (int i = 0; i < report.steps.Length; i++)
                {
                    BuildStep step = report.steps[i];
                    if (step.messages == null) continue;
                    for (int j = 0; j < step.messages.Length; j++)
                    {
                        BuildStepMessage msg = step.messages[j];
                        if (msg.type == LogType.Error || msg.type == LogType.Exception || msg.type == LogType.Assert)
                        {
                            lines.Add(string.Format("[{0}] ({1}) {2}", msg.type, step.name, msg.content));
                        }
                    }
                }
            }

            Debug.Log(string.Format(
                "[SamWebGLBuildTool] Build finished: result={0}, time={1:F1}s, size={2} bytes, errors={3}, warnings={4}",
                summary.result,
                summary.totalTime.TotalSeconds,
                summary.totalSize,
                summary.totalErrors,
                summary.totalWarnings
            ));

            if (!succeeded)
            {
                Debug.LogError("[SamWebGLBuildTool] WebGL build FAILED: " + summary.result);
            }
        }
        catch (Exception ex)
        {
            succeeded = false;
            lines.Insert(0, "FAILED");
            lines.Add("EXCEPTION: " + ex);
            Debug.LogException(ex);
        }
        finally
        {
            try
            {
                if (lines.Count == 0)
                {
                    lines.Add(succeeded ? "SUCCEEDED" : "FAILED");
                }
                File.WriteAllLines(DONE_PATH, lines.ToArray());
            }
            catch (Exception writeEx)
            {
                Debug.LogError("[SamWebGLBuildTool] Failed to write done file: " + writeEx.Message);
            }

            if (!succeeded && Application.isBatchMode)
            {
                EditorApplication.Exit(1);
            }
        }
    }
}
