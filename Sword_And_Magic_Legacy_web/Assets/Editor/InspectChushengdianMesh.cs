using UnityEngine;
using UnityEditor;
using System.IO;

public class InspectChushengdianMesh
{
    public static void Run()
    {
        Mesh m1 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/shamochushengdian_01.asset");
        Mesh m2 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/shamochushengdian_02.asset");

        var lines = new System.Collections.Generic.List<string>();
        if (m1 != null)
        {
            lines.Add($"m1: name={m1.name}, verts={m1.vertexCount}, submeshes={m1.subMeshCount}, bounds={m1.bounds}");
        }
        if (m2 != null)
        {
            lines.Add($"m2: name={m2.name}, verts={m2.vertexCount}, submeshes={m2.subMeshCount}, bounds={m2.bounds}");
        }

        File.WriteAllLines("Temp/inspect_chusheng_mesh.txt", lines.ToArray());
        Debug.Log("InspectChushengdianMesh finished!");
    }
}
