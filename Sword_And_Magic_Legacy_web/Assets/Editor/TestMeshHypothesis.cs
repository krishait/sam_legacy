using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class TestMeshHypothesis
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        Mesh mesh43 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 4_3.asset");
        Mesh mesh37 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 3_7.asset");

        List<string> lines = new List<string>();
        lines.Add("=== TESTING MESH HYPOTHESIS ===");

        // Check chunk 0 vs chunk 4 vs chunk 5
        // Both use mesh 4_3. Do they have the exact same rendered mesh?
        var c0 = tdi.transform.GetChild(0).GetComponent<MeshFilter>();
        var c4 = tdi.transform.GetChild(4).GetComponent<MeshFilter>();
        lines.Add($"Child[0] mesh: {c0.sharedMesh.name}");
        lines.Add($"Child[4] mesh: {c4.sharedMesh.name}");

        // Now, what if we extract each submesh of mesh 4_3?
        // How many submeshes in mesh 4_3 have 384 indices?
        int quadCount = 0;
        for (int i = 0; i < mesh43.subMeshCount; i++)
        {
            var sm = mesh43.GetSubMesh(i);
            if (sm.indexCount == 384) quadCount++;
        }
        lines.Add($"Mesh 4_3: total submeshes={mesh43.subMeshCount}, submeshes with 384 indices={quadCount}");

        // And what about mesh 3_7?
        quadCount = 0;
        for (int i = 0; i < mesh37.subMeshCount; i++)
        {
            var sm = mesh37.GetSubMesh(i);
            if (sm.indexCount == 384) quadCount++;
        }
        lines.Add($"Mesh 3_7: total submeshes={mesh37.subMeshCount}, submeshes with 384 indices={quadCount}");

        File.WriteAllLines("Temp/mesh_hypothesis.txt", lines.ToArray());
        Debug.Log("TestMeshHypothesis done!");
    }
}
