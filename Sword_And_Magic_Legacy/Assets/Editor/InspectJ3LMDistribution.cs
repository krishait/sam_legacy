// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class InspectJ3LMDistribution {
    public static void Run() {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J3/J3.unity", OpenSceneMode.Single);
        Dictionary<int, int> lmCounts = new Dictionary<int, int>();
        var rends = Object.FindObjectsOfType<MeshRenderer>();
        foreach (var r in rends) {
            int idx = r.lightmapIndex;
            if (!lmCounts.ContainsKey(idx)) lmCounts[idx] = 0;
            lmCounts[idx]++;
        }
        List<string> lines = new List<string>();
        lines.Add("=== J3 LightmapIndex distribution ===");
        foreach (var kv in lmCounts) lines.Add(string.Format("  Index {0}: {1} renderers", kv.Key, kv.Value));
        File.WriteAllLines("Temp/j3_lm_dist.txt", lines.ToArray());
    }
}
