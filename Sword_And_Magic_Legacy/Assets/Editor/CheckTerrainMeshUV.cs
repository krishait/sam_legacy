using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class CheckTerrainMeshUV {
    public static void Run() {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = UnityEngine.Object.FindAnyObjectByType<TerrainDataInfo>();
        List<string> lines = new List<string>();
        if (tdi != null) {
            lines.Add("TerrainDataInfo found! Children: " + tdi.transform.childCount);
            for (int i = 0; i < Mathf.Min(5, tdi.transform.childCount); i++) {
                var mf = tdi.transform.GetChild(i).GetComponent<MeshFilter>();
                var mr = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
                if (mf != null && mf.sharedMesh != null) {
                    var m = mf.sharedMesh;
                    lines.Add(string.Format("Child {0} '{1}': verts={2}, uv={3}, uv2={4}, bounds={5}",
                        i, mf.name, m.vertexCount, m.uv.Length, m.uv2.Length, m.bounds));
                    if (m.uv.Length > 0) lines.Add(string.Format("  uv[0]={0}, uv[mid]={1}, uv[last]={2}", m.uv[0], m.uv[m.uv.Length/2], m.uv[m.uv.Length-1]));
                    if (m.uv2.Length > 0) lines.Add(string.Format("  uv2[0]={0}, uv2[mid]={1}, uv2[last]={2}", m.uv2[0], m.uv2[m.uv2.Length/2], m.uv2[m.uv2.Length-1]));
                    lines.Add(string.Format("  MR: lmIndex={0}, scaleOffset={1}", mr.lightmapIndex, mr.lightmapScaleOffset));
                }
            }
        } else {
            lines.Add("TerrainDataInfo NOT found!");
        }
        File.WriteAllLines("Temp/uv_check.txt", lines.ToArray());
    }
}
