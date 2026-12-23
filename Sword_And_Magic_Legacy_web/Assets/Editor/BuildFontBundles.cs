using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BuildFontBundles
{
    public static void Run()
    {
        BuildForTarget(BuildTarget.Android);
    }

    public static void BuildForTarget(BuildTarget target)
    {
        string logFile = "Temp/BuildFontBundles.log";
        List<string> logs = new List<string>();
        logs.Add($"=== BUILDING FONT BUNDLES FOR {target} at {DateTime.Now} ===");

        string outDir = Path.Combine("Temp/Bundles", target.ToString());
        if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

        List<AssetBundleBuild> builds = new List<AssetBundleBuild>();

        // 1. commonfont.bundle
        AssetBundleBuild commonFontBuild = new AssetBundleBuild();
        commonFontBuild.assetBundleName = "assets&resources&update&commonfont.bundle";
        commonFontBuild.assetNames = new string[] { "Assets/Resources/update/Common.ttf" };
        commonFontBuild.addressableNames = new string[] { "assets/resources/update/common.ttf" };
        builds.Add(commonFontBuild);
        logs.Add("Added commonfont.bundle with Assets/Resources/update/Common.ttf");

        // 2. interface&font.bundle
        List<string> ifAssets = new List<string>();
        List<string> ifAddresses = new List<string>();

        string[] ifFiles = new string[]
        {
            "Assets/bundleresources/interface/font/number1/font_number1.prefab",
            "Assets/bundleresources/interface/font/Art.ttf",
            "Assets/bundleresources/interface/font/ArtFloat.ttf",
            "Assets/bundleresources/interface/font/Art11.ttf",
            "Assets/bundleresources/interface/font/number3/font_number3.prefab"
        };
        string[] ifAddr = new string[]
        {
            "assets/resources/interface/font/number1/font_number1.prefab",
            "assets/resources/interface/font/art.ttf",
            "assets/resources/interface/font/artfloat.ttf",
            "assets/resources/interface/font/art11.ttf",
            "assets/resources/interface/font/number3/font_number3.prefab"
        };

        for (int i = 0; i < ifFiles.Length; i++)
        {
            if (File.Exists(ifFiles[i]))
            {
                ifAssets.Add(ifFiles[i]);
                ifAddresses.Add(ifAddr[i]);
                logs.Add($"  Found font asset: {ifFiles[i]}");
            }
            else
            {
                logs.Add($"  WARNING: Missing font asset: {ifFiles[i]}");
            }
        }

        if (ifAssets.Count > 0)
        {
            AssetBundleBuild ifBuild = new AssetBundleBuild();
            ifBuild.assetBundleName = "assets&resources&interface&font.bundle";
            ifBuild.assetNames = ifAssets.ToArray();
            ifBuild.addressableNames = ifAddresses.ToArray();
            builds.Add(ifBuild);
            logs.Add($"Added interface&font.bundle with {ifAssets.Count} assets");
        }

        // Build AssetBundles
        AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(
            outDir,
            builds.ToArray(),
            BuildAssetBundleOptions.ForceRebuildAssetBundle,
            target
        );

        if (manifest == null)
        {
            string err = "BuildPipeline.BuildAssetBundles FAILED!";
            Debug.LogError(err);
            logs.Add(err);
            File.WriteAllLines(logFile, logs);
            return;
        }

        logs.Add("BuildPipeline.BuildAssetBundles SUCCEEDED!");

        // Deploy to AppData LocalLow Update folder
        string userProfile = Environment.GetEnvironmentVariable("USERPROFILE");
        string updateDir = Path.Combine(userProfile, @"AppData\LocalLow\PathXG\Sword and Magic_ Legacy\Update");
        if (Directory.Exists(updateDir))
        {
            string b1 = Path.Combine(outDir, "assets&resources&update&commonfont.bundle");
            if (File.Exists(b1))
            {
                string dest1 = Path.Combine(updateDir, "assets&resources&update&commonfont.bundle");
                File.Copy(b1, dest1, true);
                long len1 = new FileInfo(dest1).Length;
                logs.Add($"Deployed commonfont.bundle ({len1} bytes) to {dest1}");
                Debug.Log($"Deployed commonfont.bundle ({len1} bytes)");
            }

            string b2 = Path.Combine(outDir, "assets&resources&interface&font.bundle");
            if (File.Exists(b2))
            {
                string dest2 = Path.Combine(updateDir, "assets&resources&interface&font.bundle");
                File.Copy(b2, dest2, true);
                long len2 = new FileInfo(dest2).Length;
                logs.Add($"Deployed interface&font.bundle ({len2} bytes) to {dest2}");
                Debug.Log($"Deployed interface&font.bundle ({len2} bytes)");
            }
        }
        else
        {
            logs.Add($"Update directory not found: {updateDir}");
        }

        File.WriteAllLines(logFile, logs);
        Debug.Log("Font bundles build and deploy complete! Log: Temp/BuildFontBundles.log");
    }
}
