using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEditor;
using UEEngine;

[InitializeOnLoad]
public class AssetBundleBuilder
{
    private const string MANIFEST_DIR = "Assets/Editor/BundleManifests";
    private const string BUNDLE_INFO_TEMPLATE = "Assets/Editor/BundleManifests/BundleInfo.bytes";
    private const string DEFAULT_OUT_DIR = "Temp/Bundles/StandaloneWindows";

    static AssetBundleBuilder()
    {
        EditorApplication.update += CheckTriggers;
    }

    private static void CheckTriggers()
    {
        string stopPlayTrigger = "Temp/stop_play.trigger";
        if (File.Exists(stopPlayTrigger))
        {
            try { File.Delete(stopPlayTrigger); } catch {}
            if (EditorApplication.isPlaying) EditorApplication.isPlaying = false;
            return;
        }

        string refreshTrigger = "Temp/refresh_assets.trigger";
        if (File.Exists(refreshTrigger))
        {
            if (EditorApplication.isPlaying) return;
            try { File.Delete(refreshTrigger); } catch {}
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation();
            return;
        }

        string buildAllTrigger = "Temp/build_all_bundles.trigger";
        if (File.Exists(buildAllTrigger))
        {
            if (EditorApplication.isPlaying) return; // Claude: wait until the user leaves Play mode (forcing an exit can crash on legacy Animation cleanup)
            try { File.Delete(buildAllTrigger); } catch {}
            BuildAllBundles(EditorUserBuildSettings.activeBuildTarget);
            return;
        }

        string buildInitTrigger = "Temp/build_init_bundles.trigger";
        if (File.Exists(buildInitTrigger))
        {
            if (EditorApplication.isPlaying) return; // Claude: wait until the user leaves Play mode (forcing an exit can crash on legacy Animation cleanup)
            try { File.Delete(buildInitTrigger); } catch {}
            BuildInitAndLoginBundles(EditorUserBuildSettings.activeBuildTarget);
            return;
        }

        string cleanScenesTrigger = "Temp/clean_scenes.trigger";
        if (File.Exists(cleanScenesTrigger))
        {
            if (EditorApplication.isPlaying) return; // Claude: wait until the user leaves Play mode (forcing an exit can crash on legacy Animation cleanup)
            try { File.Delete(cleanScenesTrigger); } catch {}
            CleanAndUpgradeMapScenes();
            return;
        }

        string deployTrigger = "Temp/deploy_bundles.trigger";
        if (File.Exists(deployTrigger))
        {
            if (EditorApplication.isPlaying) return; // Claude: wait until the user leaves Play mode (forcing an exit can crash on legacy Animation cleanup)
            try { File.Delete(deployTrigger); } catch {}
            DeployToAppData();
            return;
        }

        string buildCustomTrigger = "Temp/build_custom_bundles.trigger";
        if (File.Exists(buildCustomTrigger))
        {
            if (EditorApplication.isPlaying) return; // Claude: wait until the user leaves Play mode (forcing an exit can crash on legacy Animation cleanup)
            try { File.Delete(buildCustomTrigger); } catch {}
            string[] names = File.Exists("Temp/custom_bundles.txt") ? File.ReadAllLines("Temp/custom_bundles.txt") : new string[0];
            string targetStr = File.Exists("Temp/custom_target.txt") ? File.ReadAllText("Temp/custom_target.txt").Trim() : "";
            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
            if (targetStr.Equals("Android", StringComparison.OrdinalIgnoreCase)) target = BuildTarget.Android;
            else if (targetStr.Equals("WebGL", StringComparison.OrdinalIgnoreCase)) target = BuildTarget.WebGL;
            else if (targetStr.Equals("StandaloneWindows", StringComparison.OrdinalIgnoreCase)) target = BuildTarget.StandaloneWindows;
            else if (targetStr.Equals("StandaloneWindows64", StringComparison.OrdinalIgnoreCase)) target = BuildTarget.StandaloneWindows64;
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var n in names) if (!string.IsNullOrWhiteSpace(n)) set.Add(n.Trim());
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ExecuteBuild(set.Count > 0 ? set : null, target, "Temp/BuildCustomBundles.log");
            return;
        }
    }

    public static string ResolveAssetPath(string rawPath)
    {
        if (string.IsNullOrEmpty(rawPath)) return null;

        string p = rawPath.Replace('\\', '/').Trim();
        if (File.Exists(p)) return p;

        string alt = null;
        if (p.StartsWith("Assets/Resources/", StringComparison.OrdinalIgnoreCase))
        {
            alt = "Assets/BundleResources/" + p.Substring("Assets/Resources/".Length);
            if (File.Exists(alt)) return alt;
        }
        else if (p.StartsWith("Assets/BundleResources/", StringComparison.OrdinalIgnoreCase))
        {
            alt = "Assets/Resources/" + p.Substring("Assets/BundleResources/".Length);
            if (File.Exists(alt)) return alt;
        }

        string[] candidates = alt != null ? new string[] { p, alt } : new string[] { p };

        foreach (string candPath in candidates)
        {
            // Try trimmed whitespace in filename before extension
            int lastSlash = candPath.LastIndexOf('/');
            if (lastSlash != -1)
            {
                string dir = candPath.Substring(0, lastSlash);
                string file = candPath.Substring(lastSlash + 1);
                int dot = file.LastIndexOf('.');
                if (dot != -1)
                {
                    string namePart = file.Substring(0, dot).TrimEnd();
                    string extPart = file.Substring(dot);
                    string candidate = dir + "/" + namePart + extPart;
                    if (File.Exists(candidate)) return candidate;
                }
            }

            // Try audio replacements (.mp3 / .wav / .ogg)
            if (candPath.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) || candPath.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) || candPath.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase))
            {
                string[] audioExts = new string[] { ".ogg", ".wav", ".mp3" };
                foreach (var ext in audioExts)
                {
                    string cand = Path.ChangeExtension(candPath, ext);
                    if (File.Exists(cand)) return cand;
                    int dot = candPath.LastIndexOf('.');
                    if (dot != -1)
                    {
                        string trimmedBase = candPath.Substring(0, dot).TrimEnd();
                        if (File.Exists(trimmedBase + ext)) return trimmedBase + ext;
                    }
                }
            }

            // Claude: ripped textures are exported as .png while BundleInfo keeps the original .tga/.psd name
            string imgExt = Path.GetExtension(candPath).ToLowerInvariant();
            if (imgExt == ".tga" || imgExt == ".psd" || imgExt == ".png" || imgExt == ".jpg" || imgExt == ".dds")
            {
                foreach (var ext in new string[] { ".png", ".tga", ".psd", ".jpg", ".dds" })
                {
                    string cand = Path.ChangeExtension(candPath, ext);
                    if (File.Exists(cand)) return cand;
                }
            }

            // Try .txt -> .asset
            if (candPath.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                string asset = Path.ChangeExtension(candPath, ".asset");
                if (File.Exists(asset)) return asset;
            }

            // Try case-insensitive directory search
            try
            {
                if (lastSlash != -1)
                {
                    string dir = candPath.Substring(0, lastSlash);
                    string file = candPath.Substring(lastSlash + 1).Trim();
                    if (Directory.Exists(dir))
                    {
                        string[] matches = Directory.GetFiles(dir, file);
                        if (matches != null && matches.Length > 0)
                            return matches[0].Replace('\\', '/');
                    }
                }
            }
            catch {}
        }

        return null;
    }

    public static List<AssetBundleBuild> ParseManifests(string[] manifestFiles, out List<string> missingAssets)
    {
        List<AssetBundleBuild> builds = new List<AssetBundleBuild>();
        missingAssets = new List<string>();
        Dictionary<string, string> exactPathMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string ap in AssetDatabase.GetAllAssetPaths())
        {
            exactPathMap[ap] = ap;
        }

        foreach (string mFile in manifestFiles)
        {
            string bName = Path.GetFileName(mFile);
            if (bName.Equals("Bundle.manifest", StringComparison.OrdinalIgnoreCase))
                continue;
            if (bName.EndsWith(".manifest", StringComparison.OrdinalIgnoreCase))
                bName = bName.Substring(0, bName.Length - ".manifest".Length);

            string[] lines = File.ReadAllLines(mFile);
            bool inAssets = false;
            List<string> assetList = new List<string>();
            List<string> addressableList = new List<string>();

            foreach (string line in lines)
            {
                string trimmed = line.Trim();
                if (trimmed == "Assets:")
                {
                    inAssets = true;
                    continue;
                }
                if (inAssets && !trimmed.StartsWith("-") && !string.IsNullOrEmpty(trimmed))
                {
                    inAssets = false;
                    continue;
                }
                if (inAssets && trimmed.StartsWith("- "))
                {
                    string rawAsset = trimmed.Substring(2).Trim();
                    string resolved = ResolveAssetPath(rawAsset);
                    if (resolved != null)
                    {
                        string exactResolved;
                        if (exactPathMap.TryGetValue(resolved, out exactResolved))
                        {
                            resolved = exactResolved;
                        }
                        assetList.Add(resolved);
                        addressableList.Add(rawAsset);
                    }
                    else
                    {
                        missingAssets.Add(rawAsset + " (in " + bName + ")");
                    }
                }
            }

            if (assetList.Count > 0)
            {
                AssetBundleBuild b = new AssetBundleBuild();
                b.assetBundleName = bName;
                b.assetNames = assetList.ToArray();
                b.addressableNames = addressableList.ToArray();
                builds.Add(b);
            }
        }

        return builds;
    }

    public static string CalculateMD5(string filePath)
    {
        using (var md5 = MD5.Create())
        {
            using (var stream = File.OpenRead(filePath))
            {
                byte[] hash = md5.ComputeHash(stream);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }
    }

    [MenuItem("Tools/Asset Bundles/Build All (Active Target)")]
    public static void BuildAllActive()
    {
        BuildAllBundles(EditorUserBuildSettings.activeBuildTarget);
    }

    [MenuItem("Tools/Asset Bundles/Build All WebGL Bundles to StreamingAssets")]
    public static void BuildAllWebGLToStreamingAssets()
    {
        BuildAllBundles(BuildTarget.WebGL);
    }

    [MenuItem("Tools/Asset Bundles/Build Init Bundles (Active Target)")]
    public static void BuildInitActive()
    {
        BuildInitAndLoginBundles(EditorUserBuildSettings.activeBuildTarget);
    }

    [MenuItem("Tools/Asset Bundles/Build Custom Bundles")]
    public static void BuildCustomBatch()
    {
        string[] names = File.Exists("Temp/custom_bundles.txt") ? File.ReadAllLines("Temp/custom_bundles.txt") : new string[0];
        string targetStr = File.Exists("Temp/custom_target.txt") ? File.ReadAllText("Temp/custom_target.txt").Trim() : "";
        BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
        if (targetStr.Equals("Android", StringComparison.OrdinalIgnoreCase)) target = BuildTarget.Android;
        else if (targetStr.Equals("WebGL", StringComparison.OrdinalIgnoreCase)) target = BuildTarget.WebGL;
        else if (targetStr.Equals("StandaloneWindows", StringComparison.OrdinalIgnoreCase)) target = BuildTarget.StandaloneWindows;
        else if (targetStr.Equals("StandaloneWindows64", StringComparison.OrdinalIgnoreCase)) target = BuildTarget.StandaloneWindows64;
        HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var n in names) if (!string.IsNullOrWhiteSpace(n)) set.Add(n.Trim());
        ExecuteBuild(set.Count > 0 ? set : null, target, "Temp/BuildCustomBundles.log");
    }

    [MenuItem("Tools/Asset Bundles/Deploy Built Bundles to AppData")]
    public static void DeployToAppData()
    {
        string target = EditorUserBuildSettings.activeBuildTarget.ToString();
        string outDir = Path.Combine("Temp/Bundles", target);
        if (!Directory.Exists(outDir))
        {
            Debug.LogError("No built bundles found in: " + outDir);
            return;
        }

        string userProfile = Environment.GetEnvironmentVariable("USERPROFILE");
        string updateDir = Path.Combine(userProfile, @"AppData\LocalLow\PathXG\Sword & Magic_ Legacy\Update");
        if (!Directory.Exists(updateDir)) Directory.CreateDirectory(updateDir);

        string outBundleInfo = Path.Combine(outDir, "BundleInfo.bytes");
        if (File.Exists(outBundleInfo))
        {
            File.Copy(outBundleInfo, Path.Combine(updateDir, "BundleInfo.bytes"), true);
        }

        string[] builtFiles = Directory.GetFiles(outDir);
        int deployed = 0;
        foreach (string bf in builtFiles)
        {
            string fn = Path.GetFileName(bf);
            if (fn.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase) || fn.EndsWith(".unity3d", StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(bf, Path.Combine(updateDir, fn), true);
                deployed++;
            }
        }
        Debug.Log(string.Format("[AssetBundleBuilder] Deployed {0} bundles to {1}", deployed, updateDir));
    }

    [MenuItem("Tools/Asset Bundles/Deploy Android Bundles to builds/Android/Update")]
    public static void DeployToAndroidBuilds()
    {
        string outDir = "Temp/Bundles/Android";
        if (!Directory.Exists(outDir))
        {
            Debug.LogError("No built Android bundles found in: " + outDir);
            return;
        }

        string androidUpdateDir = Path.Combine(Directory.GetCurrentDirectory(), "builds/Android/Update");
        if (!Directory.Exists(androidUpdateDir)) Directory.CreateDirectory(androidUpdateDir);

        string outBundleInfo = Path.Combine(outDir, "BundleInfo.bytes");
        if (File.Exists(outBundleInfo))
        {
            File.Copy(outBundleInfo, Path.Combine(androidUpdateDir, "BundleInfo.bytes"), true);
        }

        string[] builtFiles = Directory.GetFiles(outDir);
        int deployed = 0;
        foreach (string bf in builtFiles)
        {
            string fn = Path.GetFileName(bf);
            if (fn.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase) || fn.EndsWith(".unity3d", StringComparison.OrdinalIgnoreCase) || fn.EndsWith(".manifest", StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(bf, Path.Combine(androidUpdateDir, fn), true);
                deployed++;
            }
        }
        Debug.Log(string.Format("[AssetBundleBuilder] Deployed {0} Android bundles to {1}", deployed, androidUpdateDir));
    }

    [MenuItem("Tools/Scenes/Clean and Upgrade All Map Scenes")]
    public static void CleanAndUpgradeMapScenes()
    {
        string currentScene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path;
        string mapDir = Directory.Exists("Assets/BundleResources/MapRes") ? "Assets/BundleResources/MapRes" : "Assets/Resources/MapRes";
        string[] mapScenes = Directory.Exists(mapDir) ? Directory.GetFiles(mapDir, "*.unity", SearchOption.AllDirectories) : new string[0];
        int count = 0;
        foreach (string scenePath in mapScenes)
        {
            string p = scenePath.Replace('\\', '/');
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(p, UnityEditor.SceneManagement.OpenSceneMode.Single);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
            count++;
            Debug.Log(string.Format("[AssetBundleBuilder] Cleaned and saved scene ({0}/{1}): {2}", count, mapScenes.Length, p));
        }

        if (!string.IsNullOrEmpty(currentScene) && File.Exists(currentScene))
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(currentScene, UnityEditor.SceneManagement.OpenSceneMode.Single);
        }
        Debug.Log("[AssetBundleBuilder] Completed cleaning and upgrading " + count + " map scenes.");
    }

    public static void BuildInitAndLoginBundles(BuildTarget target)
    {
        // Init bundles + J5 login scene bundles
        HashSet<string> targetBundleNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Load template to get all 26 init bundles
        UEBundleInfoMap templateMap = new UEBundleInfoMap();
        if (templateMap.LoadFromPath(BUNDLE_INFO_TEMPLATE))
        {
            for (int i = 0; i < templateMap.GetCount(); i++)
            {
                var b = templateMap.GetBundleByIndex(i);
                if (b.NeedLoadInInit(RESOURCE_LOADING_LEVEL.COMMONLY))
                {
                    targetBundleNames.Add(b.BundleName);
                }
            }
        }

        // Add J5 scene bundles
        targetBundleNames.Add("assets&resources&mapres&j5&j5.unity.unity3d");
        targetBundleNames.Add("j5_data.bundle");
        targetBundleNames.Add("assets&resources&texture&j5.bundle");
        targetBundleNames.Add("assets&resources&shader.bundle");

        ExecuteBuild(targetBundleNames, target, "Temp/BuildInitBundles.log");
    }

    public static void BuildAllBundles(BuildTarget target)
    {
        ExecuteBuild(null, target, "Temp/BuildAllBundles.log");
    }

    private static void ExecuteBuild(HashSet<string> filterBundleNames, BuildTarget target, string logPath)
    {
        List<string> logs = new List<string>();
        logs.Add(string.Format("=== STARTING ASSET BUNDLE BUILD ({0}) at {1} ===", target, DateTime.Now));

        string outDir = Path.Combine("Temp/Bundles", target.ToString());
        if (!Directory.Exists(outDir))
        {
            Directory.CreateDirectory(outDir);
        }

        string[] allManifests = Directory.GetFiles(MANIFEST_DIR, "*.manifest");
        List<string> selectedManifests = new List<string>();
        foreach (string m in allManifests)
        {
            string bName = Path.GetFileNameWithoutExtension(m);
            if (bName.Equals("Bundle", StringComparison.OrdinalIgnoreCase)) continue;

            string rawName = bName;
            if (rawName.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase))
                rawName = rawName.Substring(0, rawName.Length - ".bundle".Length);
            else if (rawName.EndsWith(".unity3d", StringComparison.OrdinalIgnoreCase))
                rawName = rawName.Substring(0, rawName.Length - ".unity3d".Length);

            if (filterBundleNames == null || filterBundleNames.Contains(bName) || filterBundleNames.Contains(rawName))
            {
                selectedManifests.Add(m);
            }
        }

        logs.Add(string.Format("Selected {0} manifests to build (filter: {1})", selectedManifests.Count, filterBundleNames != null ? "Filtered" : "All"));

        List<string> missingAssets;
        List<AssetBundleBuild> builds = ParseManifests(selectedManifests.ToArray(), out missingAssets);
        logs.Add(string.Format("Generated {0} AssetBundleBuild definitions, missing assets: {1}", builds.Count, missingAssets.Count));

        if (missingAssets.Count > 0 && missingAssets.Count <= 20)
        {
            foreach (var m in missingAssets) logs.Add("  MISSING: " + m);
        }

        // Run Unity BuildPipeline
        AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(
            outDir,
            builds.ToArray(),
            BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.ForceRebuildAssetBundle,
            target
        );

        if (manifest == null)
        {
            string err = "ERROR: BuildPipeline.BuildAssetBundles failed!";
            Debug.LogError(err);
            logs.Add(err);
            File.WriteAllLines(logPath, logs.ToArray());
            return;
        }

        logs.Add("BuildPipeline.BuildAssetBundles completed successfully!");

        // Update BundleInfo.bytes
        UEBundleInfoMap bundleMap = new UEBundleInfoMap();
        if (!bundleMap.LoadFromPath(BUNDLE_INFO_TEMPLATE))
        {
            string err = "ERROR: Failed to load template BundleInfo.bytes from " + BUNDLE_INFO_TEMPLATE;
            Debug.LogError(err);
            logs.Add(err);
            File.WriteAllLines(logPath, logs.ToArray());
            return;
        }

        int updatedCount = 0;
        for (int i = 0; i < bundleMap.GetCount(); i++)
        {
            var b = bundleMap.GetBundleByIndex(i);
            string builtBundlePath = Path.Combine(outDir, b.BundleName);
            // Claude: bundles not rebuilt this time keep the size/md5 of the copy already deployed in builds/<Platform>/Update
            if (!File.Exists(builtBundlePath))
            {
                if (target == BuildTarget.WebGL)
                {
                    builtBundlePath = Path.Combine(Application.streamingAssetsPath, b.BundleName);
                }
                else
                {
                    bool win = target == BuildTarget.StandaloneWindows || target == BuildTarget.StandaloneWindows64;
                    builtBundlePath = Path.Combine(Directory.GetCurrentDirectory(), win ? "builds/Windows/Update" : "builds/Android/Update", b.BundleName);
                }
            }
            if (File.Exists(builtBundlePath))
            {
                FileInfo fi = new FileInfo(builtBundlePath);
                b.Size = (int)fi.Length;
                b.MD5 = CalculateMD5(builtBundlePath);
                updatedCount++;
            }
        }

        string outBundleInfo = Path.Combine(outDir, "BundleInfo.bytes");
        bundleMap.SaveToPath(outBundleInfo, 7);
        logs.Add(string.Format("Saved updated BundleInfo.bytes with {0} updated bundles to {1}", updatedCount, outBundleInfo));

        if (target == BuildTarget.WebGL)
        {
            string saDir = Application.streamingAssetsPath;
            Directory.CreateDirectory(saDir);
            DeployBundles(outDir, outBundleInfo, saDir, logs);
        }
        else
        {
            bool isWindows = target == BuildTarget.StandaloneWindows || target == BuildTarget.StandaloneWindows64;
            string projectUpdateDir = Path.Combine(Directory.GetCurrentDirectory(), isWindows ? "builds/Windows/Update" : "builds/Android/Update");
            string userProfile = Environment.GetEnvironmentVariable("USERPROFILE");
            string appDataUpdateDir = Path.Combine(userProfile, APPDATA_UPDATE_DIR);
            Directory.CreateDirectory(projectUpdateDir);
            DeployBundles(outDir, outBundleInfo, projectUpdateDir, logs);
            if (Directory.Exists(appDataUpdateDir))
            {
                DeployBundles(outDir, outBundleInfo, appDataUpdateDir, logs);
            }

            if (target == BuildTarget.Android)
            {
                foreach (string bf in Directory.GetFiles(outDir))
                {
                    string fn = Path.GetFileName(bf);
                    string saDest = Path.Combine(Application.streamingAssetsPath, fn);
                    if (File.Exists(saDest))
                    {
                        File.Copy(bf, saDest, true);
                        logs.Add(string.Format("Deployed {0} to StreamingAssets", fn));
                    }
                }
            }
        }
        logs.Add(string.Format("=== BUILD FINISHED at {0} ===", DateTime.Now));
        File.WriteAllLines(logPath, logs.ToArray());
        Debug.Log(string.Format("[AssetBundleBuilder] Build finished! Built {0} bundles. Log written to {1}", builds.Count, logPath));
    }

    private const string APPDATA_UPDATE_DIR = @"AppData\LocalLow\PathXG\Sword & Magic_ Legacy\Update";

    private static void DeployBundles(string outDir, string outBundleInfo, string destDir, List<string> logs)
    {
        File.Copy(outBundleInfo, Path.Combine(destDir, "BundleInfo.bytes"), true);
        int deployed = 0;
        foreach (string bf in Directory.GetFiles(outDir))
        {
            string fn = Path.GetFileName(bf);
            if (fn.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase) || fn.EndsWith(".unity3d", StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(bf, Path.Combine(destDir, fn), true);
                deployed++;
            }
        }
        logs.Add(string.Format("Deployed {0} bundles to {1}", deployed, destDir));
    }
}