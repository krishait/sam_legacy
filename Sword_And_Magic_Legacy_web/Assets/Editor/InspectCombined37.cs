using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class InspectCombined37
{
    public static void Run()
    {
        Mesh mesh37 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 3_7.asset");

        List<string> lines = new List<string>();
        lines.Add($"Mesh 3_7: submeshCount={mesh37.subMeshCount}, vertexCount={mesh37.vertexCount}, bounds={mesh37.bounds}");

        Vector3[] verts = mesh37.vertices;
        lines.Add("\n--- Mesh 3_7 Submeshes (0 to 20) ---");
        for (int i = 0; i < Mathf.Min(20, mesh37.subMeshCount); i++)
        {
            var sm = mesh37.GetSubMesh(i);
            int[] indices = mesh37.GetIndices(i);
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

        File.WriteAllLines("Temp/inspect_combined_37.txt", lines.ToArray());
        Debug.Log("InspectCombined37 done!");
    }
}
