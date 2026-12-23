using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

[InitializeOnLoad]
public class AndroidBuildTool : IPreprocessBuildWithReport
{
    public int callbackOrder { get { return 0; } }

    public static readonly string[] BUNDLE_FOLDERS = new string[]
    {
        "animator",
        "audio",
        "config",
        "convex",
        "data",
        "effect",
        "interface",
        "MapRes",
        "model",
        "texture"
    };

    public const string RESOURCES_DIR = "Assets/Resources";
    public const string BUNDLE_RESOURCES_DIR = "Assets/BundleResources";

    static AndroidBuildTool()
    {
        EditorApplication.update += CheckTriggers;
        if (PlayerSettings.insecureHttpOption != InsecureHttpOption.AlwaysAllowed)
        {
            PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;
            Debug.Log("[AndroidBuildTool] Set PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed");
        }
    }

    private static void CheckTriggers()
    {
        string refreshTrigger = "Temp/refresh.trigger";
        if (File.Exists(refreshTrigger))
        {
            try { File.Delete(refreshTrigger); } catch {}
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation();
            Debug.Log("[AndroidBuildTool] AssetDatabase.Refresh & RequestScriptCompilation completed.");
            return;
        }

        string checkTrigger = "Temp/check_resources.trigger";
        if (File.Exists(checkTrigger))
        {
            try { File.Delete(checkTrigger); } catch {}
            CheckResourcesSize();
            return;
        }

        string optTrigger = "Temp/optimize_resources.trigger";
        if (File.Exists(optTrigger))
        {
            try { File.Delete(optTrigger); } catch {}
            OptimizeForMinimalApk();
            return;
        }

        string restoreTrigger = "Temp/restore_resources.trigger";
        if (File.Exists(restoreTrigger))
        {
            try { File.Delete(restoreTrigger); } catch {}
            RestoreAllToResources();
            return;
        }

        string buildTrigger = "Temp/build_android_apk.trigger";
        if (File.Exists(buildTrigger))
        {
            try { File.Delete(buildTrigger); } catch {}
            BuildMinimalAndroidApk();
            return;
        }
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform == BuildTarget.Android)
        {
            List<string> heavyInResources = new List<string>();
            foreach (var f in BUNDLE_FOLDERS)
            {
                if (Directory.Exists(Path.Combine(RESOURCES_DIR, f)))
                {
                    heavyInResources.Add(f);
                }
            }

            if (heavyInResources.Count > 0)
            {
                Debug.LogWarning(string.Format(
                    "[AndroidBuildTool] WARNING: {0} heavy folders found in Assets/Resources ({1})! " +
                    "APK will include ~1.7GB of resources! " +
                    "Use Tools > Android > Optimize Resources for Minimal APK to exclude them.",
                    heavyInResources.Count, string.Join(", ", heavyInResources.ToArray())
                ));
            }
        }
    }

    [MenuItem("Tools/Android/Check Resources & APK Size Report")]
    public static void CheckResourcesSize()
    {
        List<string> lines = new List<string>();
        lines.Add("=== RESOURCES & APK SIZE REPORT ===");
        lines.Add("Generated at: " + DateTime.Now.ToString());
        lines.Add("");

        long totalResourcesBytes = 0;
        lines.Add("--- Assets/Resources Breakdown (Included in APK) ---");
        if (Directory.Exists(RESOURCES_DIR))
        {
            var subDirs = Directory.GetDirectories(RESOURCES_DIR);
            foreach (var d in subDirs)
            {
                string name = Path.GetFileName(d);
                long dirSize = GetDirectorySize(d);
                totalResourcesBytes += dirSize;
                int fileCount = Directory.GetFiles(d, "*", SearchOption.AllDirectories).Length;
                bool isBundleFolder = Array.IndexOf(BUNDLE_FOLDERS, name) >= 0;
                lines.Add(string.Format("  [{0}] {1}: {2:F2} MB ({3} files){4}",
                    isBundleFolder ? "HEAVY BUNDLE" : "APK CORE",
                    name,
                    dirSize / (1024f * 1024f),
                    fileCount,
                    isBundleFolder ? " <-- SHOULD BE MOVED FOR MINIMAL APK" : ""
                ));
            }

            var rootFiles = Directory.GetFiles(RESOURCES_DIR, "*.*", SearchOption.TopDirectoryOnly);
            long rootFilesSize = 0;
            foreach (var rf in rootFiles) if (!rf.EndsWith(".meta")) rootFilesSize += new FileInfo(rf).Length;
            totalResourcesBytes += rootFilesSize;
            lines.Add(string.Format("  Root files: {0:F2} MB", rootFilesSize / (1024f * 1024f)));
        }
        else
        {
            lines.Add("  Assets/Resources folder not found!");
        }

        lines.Add("");
        lines.Add(string.Format("TOTAL Assets/Resources Size: {0:F2} MB", totalResourcesBytes / (1024f * 1024f)));
        lines.Add(string.Format("Estimated APK Size Impact from Resources: ~{0:F2} MB", totalResourcesBytes / (1024f * 1024f)));

        lines.Add("");
        lines.Add("--- Assets/BundleResources Breakdown (Excluded from APK) ---");
        if (Directory.Exists(BUNDLE_RESOURCES_DIR))
        {
            long totalBundleBytes = 0;
            var subDirs = Directory.GetDirectories(BUNDLE_RESOURCES_DIR);
            foreach (var d in subDirs)
            {
                string name = Path.GetFileName(d);
                long dirSize = GetDirectorySize(d);
                totalBundleBytes += dirSize;
                int fileCount = Directory.GetFiles(d, "*", SearchOption.AllDirectories).Length;
                lines.Add(string.Format("  {0}: {1:F2} MB ({2} files)", name, dirSize / (1024f * 1024f), fileCount));
            }
            lines.Add(string.Format("TOTAL Assets/BundleResources Size: {0:F2} MB", totalBundleBytes / (1024f * 1024f)));
        }
        else
        {
            lines.Add("  (Assets/BundleResources does not exist yet. Heavy folders are currently in Assets/Resources.)");
        }

        bool isMinimal = totalResourcesBytes < 30 * 1024 * 1024;
        lines.Add("");
        lines.Add(string.Format("STATUS: {0}", isMinimal
            ? "MINIMAL APK READY! Only core resources (~" + (totalResourcesBytes / (1024f * 1024f)).ToString("F1") + " MB) will be packaged."
            : "HEAVY MODE! Resources folder contains ~" + (totalResourcesBytes / (1024f * 1024f)).ToString("F1") + " MB. Run 'Optimize Resources for Minimal APK'."));

        File.WriteAllLines("Temp/resources_report.txt", lines.ToArray());
        foreach (var l in lines) Debug.Log(l);
    }

    [MenuItem("Tools/Android/Optimize Resources for Minimal APK (Move Assets to BundleResources)")]
    public static void OptimizeForMinimalApk()
    {
        Debug.Log("[AndroidBuildTool] Moving bundle asset folders from Assets/Resources to Assets/BundleResources...");

        if (!Directory.Exists(BUNDLE_RESOURCES_DIR))
        {
            Directory.CreateDirectory(BUNDLE_RESOURCES_DIR);
        }

        int movedCount = 0;
        foreach (var folder in BUNDLE_FOLDERS)
        {
            string srcDir = Path.Combine(RESOURCES_DIR, folder);
            string dstDir = Path.Combine(BUNDLE_RESOURCES_DIR, folder);

            if (Directory.Exists(srcDir))
            {
                MoveDirectoryOrMerge(srcDir, dstDir);
                movedCount++;
                Debug.Log(string.Format("[AndroidBuildTool] Moved '{0}' to Assets/BundleResources/", folder));
            }
        }

        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        Debug.Log(string.Format("[AndroidBuildTool] Optimization complete! Moved {0} folders to Assets/BundleResources.", movedCount));
        CheckResourcesSize();
    }

    [MenuItem("Tools/Android/Restore Assets to Resources")]
    public static void RestoreAllToResources()
    {
        Debug.Log("[AndroidBuildTool] Restoring bundle asset folders to Assets/Resources...");

        if (!Directory.Exists(BUNDLE_RESOURCES_DIR))
        {
            Debug.Log("[AndroidBuildTool] Assets/BundleResources does not exist. Nothing to restore.");
            return;
        }

        int restoredCount = 0;
        foreach (var folder in BUNDLE_FOLDERS)
        {
            string srcDir = Path.Combine(BUNDLE_RESOURCES_DIR, folder);
            string dstDir = Path.Combine(RESOURCES_DIR, folder);

            if (Directory.Exists(srcDir))
            {
                MoveDirectoryOrMerge(srcDir, dstDir);
                restoredCount++;
                Debug.Log(string.Format("[AndroidBuildTool] Restored '{0}' to Assets/Resources/", folder));
            }
        }

        // Clean up empty BundleResources folder
        try
        {
            if (Directory.Exists(BUNDLE_RESOURCES_DIR) && Directory.GetFileSystemEntries(BUNDLE_RESOURCES_DIR).Length == 0)
            {
                Directory.Delete(BUNDLE_RESOURCES_DIR);
                string meta = BUNDLE_RESOURCES_DIR + ".meta";
                if (File.Exists(meta)) File.Delete(meta);
            }
        }
        catch {}

        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        Debug.Log(string.Format("[AndroidBuildTool] Restore complete! Restored {0} folders to Assets/Resources.", restoredCount));
        CheckResourcesSize();
    }

    private static void MoveDirectoryOrMerge(string srcDir, string dstDir)
    {
        if (!Directory.Exists(dstDir))
        {
            Directory.Move(srcDir, dstDir);
            string srcMeta = srcDir + ".meta";
            string dstMeta = dstDir + ".meta";
            if (File.Exists(srcMeta))
            {
                if (File.Exists(dstMeta)) File.Delete(dstMeta);
                File.Move(srcMeta, dstMeta);
            }
            return;
        }

        // Both directories exist: merge files and subfolders
        foreach (var file in Directory.GetFiles(srcDir))
        {
            string fileName = Path.GetFileName(file);
            string destFile = Path.Combine(dstDir, fileName);
            if (File.Exists(destFile)) File.Delete(destFile);
            File.Move(file, destFile);
        }

        foreach (var sub in Directory.GetDirectories(srcDir))
        {
            string subName = Path.GetFileName(sub);
            string destSub = Path.Combine(dstDir, subName);
            MoveDirectoryOrMerge(sub, destSub);
        }

        try
        {
            if (Directory.GetFileSystemEntries(srcDir).Length == 0)
            {
                Directory.Delete(srcDir);
                string meta = srcDir + ".meta";
                if (File.Exists(meta)) File.Delete(meta);
            }
        }
        catch {}
    }

    [MenuItem("Tools/Android/Build Minimal Android APK")]
    public static void BuildMinimalAndroidApk()
    {
        List<string> logs = new List<string>();
        logs.Add("=== BUILDING MINIMAL ANDROID APK ===");
        logs.Add("Build started: " + DateTime.Now.ToString());

        // Check if optimization is needed
        bool hasHeavy = false;
        foreach (var f in BUNDLE_FOLDERS)
        {
            if (Directory.Exists(Path.Combine(RESOURCES_DIR, f)))
            {
                hasHeavy = true;
                break;
            }
        }

        if (hasHeavy)
        {
            logs.Add("Heavy asset folders detected in Assets/Resources. Auto-optimizing for minimal APK...");
            OptimizeForMinimalApk();
        }

        // Prepare output dir
        string outDir = "Builds/Android";
        if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
        string apkPath = Path.Combine(outDir, "SwordAndMagic.apk").Replace('\\', '/');

        // Build scenes
        string[] scenes = new string[]
        {
            "Assets/Client/Main.unity",
            "Assets/Resources/Update/Transition.unity"
        };

        logs.Add("Configured scenes in build:");
        foreach (var sc in scenes) logs.Add("  - " + sc);

        BuildPlayerOptions opts = new BuildPlayerOptions();
        opts.scenes = scenes;
        opts.locationPathName = apkPath;
        opts.target = BuildTarget.Android;
        opts.targetGroup = BuildTargetGroup.Android;
        opts.options = BuildOptions.None;

        PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;
        logs.Add("Configured PlayerSettings.insecureHttpOption = " + PlayerSettings.insecureHttpOption);
        logs.Add("Starting BuildPipeline.BuildPlayer...");
        BuildReport report = BuildPipeline.BuildPlayer(opts);

        logs.Add("Build result: " + report.summary.result.ToString());
        logs.Add(string.Format("Build duration: {0:F1}s", report.summary.totalTime.TotalSeconds));
        logs.Add(string.Format("Total errors: {0}, warnings: {1}", report.summary.totalErrors, report.summary.totalWarnings));

        if (report.summary.result == BuildResult.Succeeded)
        {
            if (File.Exists(apkPath))
            {
                FileInfo fi = new FileInfo(apkPath);
                logs.Add(string.Format("SUCCESS! APK built at: {0}", Path.GetFullPath(apkPath)));
                logs.Add(string.Format("APK File Size: {0:F2} MB ({1} bytes)", fi.Length / (1024f * 1024f), fi.Length));
            }
            else
            {
                logs.Add("SUCCESS reported, but APK not found at: " + apkPath);
            }
        }
        else
        {
            logs.Add("BUILD FAILED: " + report.summary.result.ToString());
        }

        File.WriteAllLines("Temp/build_apk.log", logs.ToArray());
        foreach (var l in logs) Debug.Log("[AndroidBuildTool] " + l);
    }

    private static long GetDirectorySize(string path)
    {
        long sum = 0;
        try
        {
            string[] files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
            foreach (var f in files)
            {
                if (!f.EndsWith(".meta"))
                {
                    try { sum += new FileInfo(f).Length; } catch {}
                }
            }
        }
        catch {}
        return sum;
    }
}
