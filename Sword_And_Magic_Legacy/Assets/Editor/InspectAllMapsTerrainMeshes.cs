using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class InspectAllMapsTerrainMeshes
{
    public static void Run()
    {
        string[] maps = new string[] { "J3", "J6", "J7", "J10", "J12", "J16", "J17", "J18", "J20" };
        List<string> lines = new List<string>();

        foreach (var m in maps)
        {
            string p = $"Assets/bundleresources/MapRes/{m}/{m}.unity";
            if (!File.Exists(p)) continue;
            var scene = EditorSceneManager.OpenScene(p, OpenSceneMode.Single);
            var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
            if (tdi == null)
            {
                lines.Add($"{m}: No TerrainDataInfo");
                continue;
            }

            Dictionary<string, int> meshSources = new Dictionary<string, int>();
            int nullMeshCount = 0;
            int total = tdi.transform.childCount;

            for (int i = 0; i < total; i++)
            {
                var child = tdi.transform.GetChild(i);
                var mf = child.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null)
                {
                    nullMeshCount++;
                }
                else
                {
                    string mName = mf.sharedMesh.name;
                    if (!meshSources.ContainsKey(mName)) meshSources[mName] = 0;
                    meshSources[mName]++;
                }
            }

            lines.Add($"=== Scene: {m} (total chunks: {total}, null: {nullMeshCount}) ===");
            foreach (var kv in meshSources)
            {
                lines.Add($"  Mesh: '{kv.Key}' x {kv.Value}");
            }
        }

        File.WriteAllLines("Temp/inspect_all_maps_meshes.txt", lines.ToArray());
        Debug.Log("InspectAllMapsTerrainMeshes completed!");
    }
}
