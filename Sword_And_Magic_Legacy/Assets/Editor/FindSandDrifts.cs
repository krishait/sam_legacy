// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class FindSandDrifts
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        
        List<string> lines = new List<string>();
        lines.Add("=== INSPECTING J2 RENDERERS AND MATERIALS ===");

        // Find all MeshRenderers
        MeshRenderer[] renderers = Object.FindObjectsOfType<MeshRenderer>(true);
        lines.Add($"Total MeshRenderers: {renderers.Length}");

        // Let's find objects related to spawn or sand or chushengdian
        foreach (var r in renderers)
        {
            string n = r.gameObject.name.ToLower();
            if (n.Contains("chusheng") || n.Contains("sand") || n.Contains("shamo") || n.Contains("dimian") || n.Contains("floor") || n.Contains("dune"))
            {
                string mats = "";
                foreach (var m in r.sharedMaterials)
                {
                    if (m != null)
                        mats += $"{m.name} (Shader: {m.shader.name}), ";
                }
                lines.Add($"Renderer: {r.gameObject.name} | Pos: {r.transform.position} | Mats: {mats}");
            }
        }

        // Also check terrain objects: sub_Terrain
        int subTerrainCount = 0;
        HashSet<string> terrainMats = new HashSet<string>();
        foreach (var r in renderers)
        {
            if (r.gameObject.name.StartsWith("sub_Terrain"))
            {
                subTerrainCount++;
                foreach (var m in r.sharedMaterials)
                {
                    if (m != null) terrainMats.Add($"{m.name} ({m.shader.name})");
                }
            }
        }
        lines.Add($"sub_Terrain count: {subTerrainCount}");
        foreach (var tm in terrainMats)
        {
            lines.Add($"Terrain mat: {tm}");
        }

        // Check if there are other objects near (0, 0, 0) or spawn
        lines.Add("\n--- Objects near origin (within 100m) ---");
        foreach (var r in renderers)
        {
            if (Vector3.Distance(r.transform.position, Vector3.zero) < 100f)
            {
                string mats = "";
                foreach (var m in r.sharedMaterials)
                {
                    if (m != null) mats += $"{m.name} ({m.shader.name}), ";
                }
                lines.Add($"Obj: {r.gameObject.name} | Pos: {r.transform.position} | Mats: {mats}");
            }
        }

        File.WriteAllLines("Temp/find_sand_drifts.txt", lines.ToArray());
        Debug.Log("FindSandDrifts finished. Check Temp/find_sand_drifts.txt");
    }
}
