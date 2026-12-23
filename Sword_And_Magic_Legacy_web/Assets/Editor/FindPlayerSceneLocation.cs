// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class FindPlayerSceneLocation
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        List<string> lines = new List<string>();
        lines.Add("=== FINDING OBJECTS IN USER SCREENSHOT ===");

        // Look for the circular arena / plaza
        var allRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        foreach (var r in allRenderers)
        {
            if (r.name.ToLower().Contains("guangchang") || r.name.ToLower().Contains("leita") || 
                r.name.ToLower().Contains("men") || r.name.ToLower().Contains("gate") ||
                r.name.ToLower().Contains("circle") || r.name.ToLower().Contains("tan"))
            {
                lines.Add($"Match: {r.name} at {r.transform.position}, bounds={r.bounds}");
            }
        }

        // Also check objects around X = -100 to 0, Z = -200 to -50
        lines.Add("\n--- Objects around arena/spawn ---");
        foreach (var r in allRenderers)
        {
            Vector3 p = r.transform.position;
            if (p.x >= -120 && p.x <= 0 && p.z >= -160 && p.z <= -60)
            {
                if (!r.name.StartsWith("sub_Terrain") && !r.name.StartsWith("shamo_huangcao"))
                {
                    lines.Add($"Object: {r.name} at {p}");
                }
            }
        }

        File.WriteAllLines("Temp/user_scene_location.txt", lines.ToArray());
        Debug.Log("FindPlayerSceneLocation completed!");
    }
}
