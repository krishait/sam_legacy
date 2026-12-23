using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class ExtractTerrainMeshes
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
        var scene = EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        Mesh mesh43 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 4_3.asset");
        Mesh mesh37 = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/Combined Mesh (root_ scene) 3_7.asset");

        List<SubmeshInfo> terrainSubmeshes = new List<SubmeshInfo>();
        CollectTerrainSubmeshes(mesh43, terrainSubmeshes);
        CollectTerrainSubmeshes(mesh37, terrainSubmeshes);

        List<string> lines = new List<string>();
        lines.Add($"Collected {terrainSubmeshes.Count} terrain submeshes.");

        int extractedCount = 0;

        for (int i = 0; i < tdi.mChunkList.Count; i++)
        {
            var chunk = tdi.mChunkList[i];
            float cxMin = chunk.mOffset.x;
            float cxMax = chunk.mOffset.x + chunk.MaxChunk.x;
            float czMin = chunk.mOffset.y;
            float czMax = chunk.mOffset.y + chunk.MaxChunk.y;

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
                Mesh chunkMesh = ExtractSingleSubmesh(match.mesh, match.submeshIndex, chunk.ChunkName);
                string assetPath = $"Assets/Mesh/{chunk.ChunkName}.asset";
                
                // Replace or create asset
                Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
                if (existing != null)
                {
                    existing.Clear();
                    EditorUtility.CopySerialized(chunkMesh, existing);
                    AssetDatabase.SaveAssets();
                    chunkMesh = existing;
                }
                else
                {
                    AssetDatabase.CreateAsset(chunkMesh, assetPath);
                }

                var child = tdi.transform.Find(chunk.ChunkName);
                if (child == null) child = tdi.transform.GetChild(i);
                if (child != null)
                {
                    var mf = child.GetComponent<MeshFilter>();
                    var mr = child.GetComponent<MeshRenderer>();
                    if (mf != null) mf.sharedMesh = chunkMesh;
                    if (mr != null)
                    {
                        mr.lightmapIndex = tdi.LightMapIndex;
                        mr.lightmapScaleOffset = new Vector4(1f, 1f, 0f, 0f);
                    }
                }

                extractedCount++;
            }
            else
            {
                lines.Add($"Failed to match chunk[{i}] '{chunk.ChunkName}'");
            }
        }

        lines.Add($"Successfully extracted and assigned {extractedCount} / {tdi.mChunkList.Count} chunk meshes!");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        lines.Add("Scene saved successfully!");

        File.WriteAllLines("Temp/extract_terrain_result.txt", lines.ToArray());
        Debug.Log($"ExtractTerrainMeshes complete! {extractedCount} chunks processed.");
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

    private static Mesh ExtractSingleSubmesh(Mesh source, int submeshIdx, string name)
    {
        int[] subIndices = source.GetIndices(submeshIdx);
        Vector3[] srcVerts = source.vertices;
        Vector3[] srcNorms = source.normals;
        Vector2[] srcUv = source.uv;
        Vector2[] srcUv2 = source.uv2;
        Color[] srcCols = source.colors;

        Dictionary<int, int> oldToNew = new Dictionary<int, int>();
        List<Vector3> newVerts = new List<Vector3>();
        List<Vector3> newNorms = srcNorms != null && srcNorms.Length > 0 ? new List<Vector3>() : null;
        List<Vector2> newUv = srcUv != null && srcUv.Length > 0 ? new List<Vector2>() : null;
        List<Vector2> newUv2 = srcUv2 != null && srcUv2.Length > 0 ? new List<Vector2>() : null;
        List<Color> newCols = srcCols != null && srcCols.Length > 0 ? new List<Color>() : null;
        int[] newIndices = new int[subIndices.Length];

        for (int k = 0; k < subIndices.Length; k++)
        {
            int oldIdx = subIndices[k];
            if (!oldToNew.TryGetValue(oldIdx, out int newIdx))
            {
                newIdx = newVerts.Count;
                oldToNew[oldIdx] = newIdx;
                newVerts.Add(srcVerts[oldIdx]);
                if (newNorms != null) newNorms.Add(srcNorms[oldIdx]);
                if (newUv != null) newUv.Add(srcUv[oldIdx]);
                if (newUv2 != null) newUv2.Add(srcUv2[oldIdx]);
                if (newCols != null) newCols.Add(srcCols[oldIdx]);
            }
            newIndices[k] = newIdx;
        }

        Mesh m = new Mesh();
        m.name = name;
        m.SetVertices(newVerts);
        if (newNorms != null && newNorms.Count > 0) m.SetNormals(newNorms);
        else m.RecalculateNormals();

        if (newUv != null && newUv.Count > 0) m.SetUVs(0, newUv);
        if (newUv2 != null && newUv2.Count > 0) m.SetUVs(1, newUv2);
        if (newCols != null && newCols.Count > 0) m.SetColors(newCols);

        m.SetTriangles(newIndices, 0);
        m.RecalculateBounds();
        return m;
    }
}
