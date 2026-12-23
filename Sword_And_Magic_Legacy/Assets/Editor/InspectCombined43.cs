using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class InspectCombined43
{
    public static void Run()
    {
        Mesh mesh43 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 4_3.asset");
        Mesh mesh37 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 3_7.asset");

        List<string> lines = new List<string>();
        lines.Add($"Mesh 4_3: submeshCount={mesh43.subMeshCount}, vertexCount={mesh43.vertexCount}, bounds={mesh43.bounds}");
        lines.Add($"Mesh 3_7: submeshCount={mesh37.subMeshCount}, vertexCount={mesh37.vertexCount}, bounds={mesh37.bounds}");

        // Inspect first 20 submeshes of mesh 4_3
        Vector3[] verts = mesh43.vertices;
        lines.Add("\n--- Mesh 4_3 Submeshes (0 to 30) ---");
        for (int i = 0; i < Mathf.Min(30, mesh43.subMeshCount); i++)
        {
            var sm = mesh43.GetSubMesh(i);
            int[] indices = mesh43.GetIndices(i);
            Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
            for (int k = 0; k < indices.Length; k++)
            {
                Vector3 v = verts[indices[k]];
                min = Vector3.Min(min, v);
                max = Vector3.Max(max, v);
            }
            lines.Add($"SubMesh[{i}]: indexCount={sm.indexCount}, min={min.ToString("F1")}, max={max.ToString("F1")}");
        }

        lines.Add("\n--- Mesh 4_3 Submeshes (last 10) ---");
        for (int i = Mathf.Max(0, mesh43.subMeshCount - 10); i < mesh43.subMeshCount; i++)
        {
            var sm = mesh43.GetSubMesh(i);
            int[] indices = mesh43.GetIndices(i);
            Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
            for (int k = 0; k < indices.Length; k++)
            {
                Vector3 v = verts[indices[k]];
                min = Vector3.Min(min, v);
                max = Vector3.Max(max, v);
            }
            lines.Add($"SubMesh[{i}]: indexCount={sm.indexCount}, min={min.ToString("F1")}, max={max.ToString("F1")}");
        }

        File.WriteAllLines("Temp/inspect_combined_43.txt", lines.ToArray());
        Debug.Log("InspectCombined43 done!");
    }
}
