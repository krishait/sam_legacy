using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class TestSubmeshRender
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        List<string> lines = new List<string>();

        // Let's check 5 different sub_Terrain objects that use Mesh 4_3
        // Check their MeshFilter and MeshRenderer
        int checked43 = 0;
        int checked37 = 0;
        for (int i = 0; i < tdi.transform.childCount; i++)
        {
            var child = tdi.transform.GetChild(i);
            var mf = child.GetComponent<MeshFilter>();
            var mr = child.GetComponent<MeshRenderer>();
            if (mf != null && mf.sharedMesh != null)
            {
                if (mf.sharedMesh.name.Contains("4_3") && checked43 < 3)
                {
                    checked43++;
                    lines.Add($"Child[{i}] '{child.name}': pos={child.position}, mesh={mf.sharedMesh.name}, mats={mr.sharedMaterials.Length}, active={child.gameObject.activeSelf}");
                }
                if (mf.sharedMesh.name.Contains("3_7") && checked37 < 3)
                {
                    checked37++;
                    lines.Add($"Child[{i}] '{child.name}': pos={child.position}, mesh={mf.sharedMesh.name}, mats={mr.sharedMaterials.Length}, active={child.gameObject.activeSelf}");
                }
            }
        }

        // Now: What does Unity actually draw when sub_Terrain0 is rendered?
        // Let's check MeshFilter.sharedMesh vs MeshFilter.mesh
        var mf0 = tdi.transform.GetChild(0).GetComponent<MeshFilter>();
        lines.Add($"mf0.sharedMesh == mf0.mesh: {mf0.sharedMesh == mf0.mesh}");

        File.WriteAllLines("Temp/submesh_render_test.txt", lines.ToArray());
        Debug.Log("TestSubmeshRender done!");
    }
}
