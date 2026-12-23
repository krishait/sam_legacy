using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

[InitializeOnLoad]
public class InspectLoadingIssues
{
    static InspectLoadingIssues()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        if (File.Exists("Temp/inspect_loading.trigger"))
        {
            try { File.Delete("Temp/inspect_loading.trigger"); } catch {}
            Run();
        }
    }

    public static void Run()
    {
        Debug.Log("=== INSPECT LOADING ISSUES ===");
        // Check textures
        for (int i = 0; i < 5; i++)
        {
            string p1 = string.Format("Assets/BundleResources/interface/atlas/textures/texture_loading/Theme{0}.png", i);
            if (!File.Exists(p1)) p1 = string.Format("Assets/Resources/interface/atlas/textures/texture_loading/Theme{0}.png", i);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(p1);
            Debug.Log(string.Format("Theme{0}: {1}", i, tex != null ? (tex.width + "x" + tex.height) : "MISSING at " + p1));
        }

        // Check UIData
        var lstLoading = UIDataUtil.GetLstLoading();
        Debug.Log("LstLoading count: " + (lstLoading != null ? lstLoading.Count : 0));
        if (lstLoading != null)
        {
            for (int i = 0; i < lstLoading.Count; i++)
            {
                Debug.Log(string.Format("Loading[{0}]: id={1}, name={2}, level={3}", i, lstLoading[i].id, lstLoading[i].name, lstLoading[i].level));
            }
        }

        // Check tips
        var tips = UIDataUtil.GetLstLoadingTip();
        Debug.Log("LstLoadingTip count: " + (tips != null ? tips.Count : 0));
        if (tips != null)
        {
            foreach (var kvp in tips)
            {
                Debug.Log(string.Format("Theme {0} has {1} tips", kvp.Key, kvp.Value.Count));
                for (int j = 0; j < Mathf.Min(3, kvp.Value.Count); j++)
                {
                    Debug.Log(string.Format("   Tip[{0}]: '{1}'", j, kvp.Value[j]));
                }
            }
        }
    }
}
