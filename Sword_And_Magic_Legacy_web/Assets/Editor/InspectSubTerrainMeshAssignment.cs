using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class InspectSubTerrainMeshAssignment
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        List<string> lines = new List<string>();

        lines.Add("=== INSPECTING ALL 768 sub_Terrain OBJECTS ===");
        Dictionary<Mesh, int> meshCounts = new Dictionary<Mesh, int>();

        for (int i = 0; i < tdi.transform.childCount; i++)
        {
            var child = tdi.transform.GetChild(i);
            var mf = child.GetComponent<MeshFilter>();
            var mr = child.GetComponent<MeshRenderer>();
            Mesh m = mf != null ? mf.sharedMesh : null;
            if (m != null)
            {
                if (!meshCounts.ContainsKey(m)) meshCounts[m] = 0;
                meshCounts[m]++;
            }

            if (i < 20 || i % 50 == 0)
            {
                lines.Add($"Child[{i}] '{child.name}': Pos={child.position}, Mesh={(m != null ? m.name : "null")}, submeshCount={(m != null ? m.subMeshCount : 0)}, verts={(m != null ? m.vertexCount : 0)}, bounds={(m != null ? m.bounds.ToString() : "null")}");
            }
        }

        lines.Add("\nMesh usage summary:");
        foreach (var kv in meshCounts)
        {
            lines.Add($"  Mesh '{kv.Key.name}': used by {kv.Value} GameObjects");
        }

        File.WriteAllLines("Temp/sub_terrain_assignment.txt", lines.ToArray());
        Debug.Log("InspectSubTerrainMeshAssignment completed!");
    }
}
