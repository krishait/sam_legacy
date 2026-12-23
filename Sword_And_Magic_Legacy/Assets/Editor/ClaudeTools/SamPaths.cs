// Claude: one place for the PC client's AppData folder used by bundle deploy tools.
// Built from Player Settings (Company Name / Product Name) every time it is asked,
// so renaming the product in Player Settings moves all deploys automatically.
// Unity names the folder %USERPROFILE%\AppData\LocalLow\<Company>\<Product> and replaces
// characters that are invalid in file names (e.g. ':') with '_'.
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class SamPaths
{
    static string Sanitize(string name)
    {
        if (string.IsNullOrEmpty(name)) return "_";
        char[] bad = Path.GetInvalidFileNameChars();
        char[] chars = name.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
            if (Array.IndexOf(bad, chars[i]) >= 0) chars[i] = '_';
        return new string(chars);
    }

    /// <summary>persistentDataPath of the PC client for the current Player Settings.</summary>
    public static string PersistentDataDir
    {
        get
        {
            string userProfile = Environment.GetEnvironmentVariable("USERPROFILE");
            if (string.IsNullOrEmpty(userProfile))
                return Application.persistentDataPath; // non-Windows editor
            return Path.Combine(userProfile, "AppData", "LocalLow",
                Sanitize(PlayerSettings.companyName), Sanitize(PlayerSettings.productName));
        }
    }

    /// <summary>Update folder the client downloads bundles into (persistentDataPath/Update).</summary>
    public static string AppDataUpdateDir
    {
        get { return Path.Combine(PersistentDataDir, "Update"); }
    }

    [MenuItem("Tools/Asset Bundles/Open AppData Update Folder")]
    static void OpenUpdateDir()
    {
        string dir = AppDataUpdateDir;
        Directory.CreateDirectory(dir);
        Debug.Log("[SamPaths] AppData Update folder: " + dir);
        EditorUtility.RevealInFinder(dir);
    }
}
