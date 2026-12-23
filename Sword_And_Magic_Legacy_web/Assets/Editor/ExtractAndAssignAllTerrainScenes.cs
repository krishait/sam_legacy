using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class ExtractAndAssignAllTerrainScenes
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
        string[] maps = new string[] { "J6", "J10", "J12", "J18", "J20", "J3", "J7", "J16", "J17" };
        List<string> logs = new List<string>();
        logs.Add("=== EXTRACT AND ASSIGN TERRAIN MESHES FOR ALL SCENES ===");

        foreach (var m in maps)
        {
            string p = $"Assets/bundleresources/MapRes/{m}/{m}.unity";
            if (!File.Exists(p))
            {
                logs.Add($"Scene not found: {p}");
                continue;
            }

            var scene = EditorSceneManager.OpenScene(p, OpenSceneMode.Single);
            var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
            if (tdi == null)
            {
                logs.Add($"Scene {m}: No TerrainDataInfo");
                continue;
            }

            float sizeX = tdi.GetTerrainXSize();
            float sizeZ = tdi.GetTerrainZSize();
            float minX = -sizeX / 2f;
            float minZ = -sizeZ / 2f;

            string outDir = $"Assets/Mesh/Terrain/{m}";
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            // Collect all unique meshes
            HashSet<Mesh> uniqueMeshes = new HashSet<Mesh>();
            for (int i = 0; i < tdi.transform.childCount; i++)
            {
                var mf = tdi.transform.GetChild(i).GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null) uniqueMeshes.Add(mf.sharedMesh);
            }

            // Collect submeshes
            List<SubmeshInfo> submeshes = new List<SubmeshInfo>();
            foreach (var mesh in uniqueMeshes)
            {
                Vector3[] verts = mesh.vertices;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    int[] indices = mesh.GetIndices(s);
                    if (indices == null || indices.Length == 0) continue;
                    Vector3 sMin = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
                    Vector3 sMax = new Vector3(float.MinValue, float.MinValue, float.MinValue);
                    for (int k = 0; k < indices.Length; k++)
                    {
                        Vector3 v = verts[indices[k]];
                        sMin = Vector3.Min(sMin, v);
                        sMax = Vector3.Max(sMax, v);
                    }
                    SubmeshInfo info = new SubmeshInfo();
                    info.mesh = mesh;
                    info.submeshIndex = s;
                    info.min = sMin;
                    info.max = sMax;
                    submeshes.Add(info);
                }
            }

            int extracted = 0;
            int total = tdi.mChunkList.Count;

            for (int i = 0; i < total; i++)
            {
                var chunk = tdi.mChunkList[i];
                float cxMin = chunk.mOffset.x;
                float cxMax = chunk.mOffset.x + chunk.MaxChunk.x;
                float czMin = chunk.mOffset.y;
                float czMax = chunk.mOffset.y + chunk.MaxChunk.y;

                SubmeshInfo bestMatch = null;
                float bestDist = float.MaxValue;
                foreach (var sm in submeshes)
                {
                    float dXMin = Mathf.Abs(sm.min.x - cxMin);
                    float dXMax = Mathf.Abs(sm.max.x - cxMax);
                    float dZMin = Mathf.Abs(sm.min.z - czMin);
                    float dZMax = Mathf.Abs(sm.max.z - czMax);

                    if (dXMin < 1.5f && dXMax < 1.5f && dZMin < 1.5f && dZMax < 1.5f)
                    {
                        float dist = dXMin + dXMax + dZMin + dZMax;
                        if (dist < bestDist)
                        {
                            bestDist = dist;
                            bestMatch = sm;
                        }
                    }
                }

                if (bestMatch != null)
                {
                    string assetPath = $"{outDir}/{chunk.ChunkName}.asset";
                    Mesh chunkMesh = ExtractSubmeshWithContinuousUV(bestMatch.mesh, bestMatch.submeshIndex, chunk.ChunkName, minX, minZ, sizeX, sizeZ);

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
                    extracted++;
                }
            }

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            logs.Add($"Scene {m}: Processed {extracted} / {total} chunks successfully. Scene saved.");
        }

        File.WriteAllLines("Temp/extract_all_scenes_result.txt", logs.ToArray());
        Debug.Log("ExtractAndAssignAllTerrainScenes complete!");
    }

    private static Mesh ExtractSubmeshWithContinuousUV(Mesh source, int submeshIdx, string name, float minX, float minZ, float sizeX, float sizeZ)
    {
        int[] subIndices = source.GetIndices(submeshIdx);
        Vector3[] srcVerts = source.vertices;
        Vector3[] srcNorms = source.normals;
        Color[] srcCols = source.colors;

        Dictionary<int, int> oldToNew = new Dictionary<int, int>();
        List<Vector3> newVerts = new List<Vector3>();
        List<Vector3> newNorms = srcNorms != null && srcNorms.Length > 0 ? new List<Vector3>() : null;
        List<Vector2> newUv = new List<Vector2>();
        List<Vector2> newUv2 = new List<Vector2>();
        List<Color> newCols = srcCols != null && srcCols.Length > 0 ? new List<Color>() : null;
        int[] newIndices = new int[subIndices.Length];

        for (int k = 0; k < subIndices.Length; k++)
        {
            int oldIdx = subIndices[k];
            if (!oldToNew.TryGetValue(oldIdx, out int newIdx))
            {
                newIdx = newVerts.Count;
                oldToNew[oldIdx] = newIdx;
                Vector3 v = srcVerts[oldIdx];
                newVerts.Add(v);
                if (newNorms != null) newNorms.Add(srcNorms[oldIdx]);

                // Continuous mathematical UV from position
                Vector2 continuousUV = new Vector2((v.x - minX) / sizeX, (v.z - minZ) / sizeZ);
                newUv.Add(continuousUV);
                newUv2.Add(continuousUV);

                if (newCols != null) newCols.Add(srcCols[oldIdx]);
            }
            newIndices[k] = newIdx;
        }

        Mesh m = new Mesh();
        m.name = name;
        m.SetVertices(newVerts);
        if (newNorms != null && newNorms.Count > 0) m.SetNormals(newNorms);
        else m.RecalculateNormals();

        m.SetUVs(0, newUv);
        m.SetUVs(1, newUv2);
        if (newCols != null && newCols.Count > 0) m.SetColors(newCols);

        m.SetTriangles(newIndices, 0);
        m.RecalculateBounds();
        return m;
    }
}
