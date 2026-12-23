// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class FindAllRoadObjects
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        List<string> lines = new List<string>();
        lines.Add("=== OBJECT POSITIONS IN J2 (Z-SORTED) ===");

        var allRenderers = Object.FindObjectsOfType<Renderer>(true);
        List<Renderer> list = new List<Renderer>(allRenderers);
        // Exclude terrain chunks and sky
        list.RemoveAll(r => r.name.StartsWith("sub_Terrain") || r.name.StartsWith("Surround"));

        list.Sort((a, b) => a.transform.position.z.CompareTo(b.transform.position.z));

        lines.Add($"Total non-terrain renderers: {list.Count}");
        lines.Add("\n--- Bottom 20 (most South, min Z) ---");
        for (int i = 0; i < Mathf.Min(20, list.Count); i++)
        {
            var r = list[i];
            lines.Add($"Z={r.transform.position.z:F1}, X={r.transform.position.x:F1}, Y={r.transform.position.y:F1} | {r.gameObject.name}");
        }

        lines.Add("\n--- Top 20 (most North, max Z) ---");
        for (int i = Mathf.Max(0, list.Count - 20); i < list.Count; i++)
        {
            var r = list[i];
            lines.Add($"Z={r.transform.position.z:F1}, X={r.transform.position.x:F1}, Y={r.transform.position.y:F1} | {r.gameObject.name}");
        }

        File.WriteAllLines("Temp/all_road_objects.txt", lines.ToArray());
        Debug.Log("FindAllRoadObjects finished!");
    }
}
