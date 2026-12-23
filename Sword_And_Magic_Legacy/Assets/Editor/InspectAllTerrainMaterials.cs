using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class InspectAllTerrainMaterials
{
    public static void Run()
    {
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi == null)
        {
            Debug.LogError("No TerrainDataInfo found!");
            return;
        }

        Dictionary<string, int> matCounts = new Dictionary<string, int>();
        Dictionary<string, int> meshCounts = new Dictionary<string, int>();

        for (int i = 0; i < tdi.transform.childCount; i++)
        {
            var child = tdi.transform.GetChild(i);
            var mr = child.GetComponent<MeshRenderer>();
            var mf = child.GetComponent<MeshFilter>();

            string matName = (mr != null && mr.sharedMaterial != null) ? mr.sharedMaterial.name : "null";
            if (!matCounts.ContainsKey(matName)) matCounts[matName] = 0;
            matCounts[matName]++;

            string meshName = (mf != null && mf.sharedMesh != null) ? mf.sharedMesh.name : "null";
            if (!meshCounts.ContainsKey(meshName)) meshCounts[meshName] = 0;
            meshCounts[meshName]++;
        }

        List<string> lines = new List<string>();
        lines.Add("=== TERRAIN CHUNKS SUMMARY ===");
        lines.Add("Total chunks: " + tdi.transform.childCount);
        lines.Add("\nMaterials:");
        foreach (var kv in matCounts) lines.Add(string.Format("  {0}: {1} chunks", kv.Key, kv.Value));
        lines.Add("\nMeshes:");
        foreach (var kv in meshCounts) lines.Add(string.Format("  {0}: {1} chunks", kv.Key, kv.Value));

        File.WriteAllLines("Temp/TerrainChunksSummary.txt", lines.ToArray());
        Debug.Log("[InspectAllTerrainMaterials] Written to Temp/TerrainChunksSummary.txt");
    }
}
