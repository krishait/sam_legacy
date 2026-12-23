using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class InspectTerrainMeshes {
    public static void Run() {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = UnityEngine.Object.FindAnyObjectByType<TerrainDataInfo>();
        HashSet<Mesh> uniqueMeshes = new HashSet<Mesh>();
        Dictionary<string, int> meshNames = new Dictionary<string, int>();
        for (int i = 0; i < tdi.transform.childCount; i++) {
            var mf = tdi.transform.GetChild(i).GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null) {
                uniqueMeshes.Add(mf.sharedMesh);
                string n = mf.sharedMesh.name;
                if (!meshNames.ContainsKey(n)) meshNames[n] = 0;
                meshNames[n]++;
            }
        }
        List<string> lines = new List<string>();
        lines.Add("Total children: " + tdi.transform.childCount);
        lines.Add("Unique Mesh objects: " + uniqueMeshes.Count);
        foreach (var kv in meshNames) lines.Add(string.Format("  Mesh '{0}': used by {1} children", kv.Key, kv.Value));
        File.WriteAllLines("Temp/terrain_mesh_summary.txt", lines.ToArray());
    }
}
