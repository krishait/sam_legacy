using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class InspectTerrainHierarchy {
    public static void Run() {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = UnityEngine.Object.FindAnyObjectByType<TerrainDataInfo>();
        List<string> lines = new List<string>();
        lines.Add("TerrainDataInfo childCount: " + tdi.transform.childCount);
        
        Dictionary<Mesh, int> meshUsage = new Dictionary<Mesh, int>();
        for (int i = 0; i < tdi.transform.childCount; i++) {
            var child = tdi.transform.GetChild(i);
            var mf = child.GetComponent<MeshFilter>();
            var mr = child.GetComponent<MeshRenderer>();
            if (mf != null && mf.sharedMesh != null) {
                if (!meshUsage.ContainsKey(mf.sharedMesh)) meshUsage[mf.sharedMesh] = 0;
                meshUsage[mf.sharedMesh]++;
            }
            if (i < 10 || i == 100 || i == 200 || i == 500) {
                lines.Add(string.Format("Child[{0}] '{1}': active={2}, pos={3}, mesh={4}, mr.enabled={5}",
                    i, child.name, child.gameObject.activeSelf, child.localPosition,
                    (mf != null && mf.sharedMesh != null) ? mf.sharedMesh.name : "null",
                    (mr != null ? mr.enabled.ToString() : "no_mr")));
            }
        }
        lines.Add("--- Mesh Summary ---");
        foreach (var kv in meshUsage) lines.Add(string.Format("  Mesh '{0}' (verts={1}): used {2} times", kv.Key.name, kv.Key.vertexCount, kv.Value));
        File.WriteAllLines("Temp/terrain_hierarchy_check.txt", lines.ToArray());
    }
}
