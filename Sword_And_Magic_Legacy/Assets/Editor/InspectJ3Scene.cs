// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class InspectJ3Scene
{
    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J3/J3.unity", OpenSceneMode.Single);
        List<string> lines = new List<string>();
        lines.Add("=== J3 SCENE INSPECTION ===");

        var rends = Object.FindObjectsOfType<Renderer>();
        lines.Add("Total renderers in J3: " + rends.Length);

        Dictionary<string, int> shaderCounts = new Dictionary<string, int>();
        List<string> brokenList = new List<string>();

        foreach (var r in rends)
        {
            if (r == null || r.sharedMaterials == null) continue;
            foreach (var m in r.sharedMaterials)
            {
                if (m == null)
                {
                    brokenList.Add(string.Format("Rend '{0}': NULL Material", r.name));
                    continue;
                }
                string sName = m.shader != null ? m.shader.name : "null";
                bool supp = m.shader != null && m.shader.isSupported;
                if (!shaderCounts.ContainsKey(sName)) shaderCounts[sName] = 0;
                shaderCounts[sName]++;

                if (!supp || sName == "Hidden/InternalErrorShader")
                {
                    brokenList.Add(string.Format("BROKEN on '{0}': Mat='{1}', Shader='{2}'", r.name, m.name, sName));
                }
            }
        }

        lines.Add("\n--- Shaders used in J3 ---");
        foreach (var kv in shaderCounts)
        {
            Shader s = Shader.Find(kv.Key);
            bool supp = s != null && s.isSupported;
            lines.Add(string.Format("  {0}: {1} times (supp={2})", kv.Key, kv.Value, supp));
        }

        lines.Add("\n--- Broken materials (" + brokenList.Count + ") ---");
        foreach (var b in brokenList) lines.Add("  " + b);

        File.WriteAllLines("Temp/j3_scene_inspection.txt", lines.ToArray());
        Debug.Log("Wrote Temp/j3_scene_inspection.txt");
    }
}
