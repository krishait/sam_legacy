using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class MatchTerrainSubmeshes
{
    public class SubmeshInfo
    {
        public Mesh mesh;
        public int submeshIndex;
        public Vector3 min;
        public Vector3 max;
    }

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        Mesh mesh43 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 4_3.asset");
        Mesh mesh37 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 3_7.asset");

        List<SubmeshInfo> terrainSubmeshes = new List<SubmeshInfo>();

        CollectTerrainSubmeshes(mesh43, terrainSubmeshes);
        CollectTerrainSubmeshes(mesh37, terrainSubmeshes);

        List<string> lines = new List<string>();
        lines.Add($"Total terrain-sized submeshes found in combined meshes: {terrainSubmeshes.Count}");

        int matchedCount = 0;
        int unmatchedCount = 0;

        for (int i = 0; i < tdi.mChunkList.Count; i++)
        {
            var chunk = tdi.mChunkList[i];
            float cxMin = chunk.mOffset.x;
            float cxMax = chunk.mOffset.x + chunk.MaxChunk.x;
            float czMin = chunk.mOffset.y;
            float czMax = chunk.mOffset.y + chunk.MaxChunk.y;

            // Find matching submesh
            SubmeshInfo match = null;
            foreach (var sm in terrainSubmeshes)
            {
                if (Mathf.Abs(sm.min.x - cxMin) < 1f && Mathf.Abs(sm.max.x - cxMax) < 1f &&
                    Mathf.Abs(sm.min.z - czMin) < 1f && Mathf.Abs(sm.max.z - czMax) < 1f)
                {
                    match = sm;
                    break;
                }
            }

            if (match != null)
            {
                matchedCount++;
            }
            else
            {
                unmatchedCount++;
                if (unmatchedCount <= 5)
                {
                    lines.Add($"Unmatched chunk[{i}] '{chunk.ChunkName}': X=[{cxMin}, {cxMax}], Z=[{czMin}, {czMax}]");
                }
            }
        }

        lines.Add($"\nMATCHING RESULTS: Matched={matchedCount} / {tdi.mChunkList.Count}, Unmatched={unmatchedCount}");
        File.WriteAllLines("Temp/match_terrain_submeshes.txt", lines.ToArray());
        Debug.Log($"MatchTerrainSubmeshes completed: matched={matchedCount}, unmatched={unmatchedCount}");
    }

    private static void CollectTerrainSubmeshes(Mesh mesh, List<SubmeshInfo> list)
    {
        Vector3[] verts = mesh.vertices;
        for (int i = 0; i < mesh.subMeshCount; i++)
        {
            var desc = mesh.GetSubMesh(i);
            if (desc.indexCount == 384)
            {
                int[] indices = mesh.GetIndices(i);
                Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
                Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
                for (int k = 0; k < indices.Length; k++)
                {
                    Vector3 v = verts[indices[k]];
                    min = Vector3.Min(min, v);
                    max = Vector3.Max(max, v);
                }

                // Check if dimensions are roughly 16x16
                float dx = max.x - min.x;
                float dz = max.z - min.z;
                if (Mathf.Abs(dx - 16f) < 1f && Mathf.Abs(dz - 16f) < 1f)
                {
                    SubmeshInfo info = new SubmeshInfo();
                    info.mesh = mesh;
                    info.submeshIndex = i;
                    info.min = min;
                    info.max = max;
                    list.Add(info);
                }
            }
        }
    }
}
