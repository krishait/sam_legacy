using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class CheckHoleChunks
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        List<string> lines = new List<string>();

        // Check around X = -62, Z = -188 to -140
        for (int i = 0; i < tdi.transform.childCount; i++)
        {
            var child = tdi.transform.GetChild(i);
            var mr = child.GetComponent<MeshRenderer>();
            var mf = child.GetComponent<MeshFilter>();
            if (mr != null)
            {
                var b = mr.bounds;
                if (b.min.x <= -50 && b.max.x >= -75 && b.min.z <= -140 && b.max.z >= -190)
                {
                    lines.Add($"Child[{i}] '{child.name}': active={child.gameObject.activeSelf}, enabled={mr.enabled}, mesh={(mf.sharedMesh != null ? mf.sharedMesh.name : "null")}, bounds={b}");
                }
            }
        }

        File.WriteAllLines("Temp/hole_chunks.txt", lines.ToArray());
        Debug.Log("CheckHoleChunks done!");
    }
}
