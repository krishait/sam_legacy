using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class TestSubmeshMatchingAllMaps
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
        List<string> lines = new List<string>();

        foreach (var m in maps)
        {
            string p = $"Assets/bundleresources/MapRes/{m}/{m}.unity";
            if (!File.Exists(p)) continue;
            var scene = EditorSceneManager.OpenScene(p, OpenSceneMode.Single);
            var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
            if (tdi == null)
            {
                lines.Add($"{m}: No TerrainDataInfo");
                continue;
            }

            // Find all unique meshes on children
            HashSet<Mesh> meshes = new HashSet<Mesh>();
            for (int i = 0; i < tdi.transform.childCount; i++)
            {
                var mf = tdi.transform.GetChild(i).GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    meshes.Add(mf.sharedMesh);
                }
            }

            // Collect submeshes
            List<SubmeshInfo> submeshes = new List<SubmeshInfo>();
            foreach (var mesh in meshes)
            {
                Vector3[] verts = mesh.vertices;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    int[] indices = mesh.GetIndices(s);
                    if (indices == null || indices.Length == 0) continue;
                    Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
                    Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
                    for (int k = 0; k < indices.Length; k++)
                    {
                        Vector3 v = verts[indices[k]];
                        min = Vector3.Min(min, v);
                        max = Vector3.Max(max, v);
                    }
                    SubmeshInfo info = new SubmeshInfo();
                    info.mesh = mesh;
                    info.submeshIndex = s;
                    info.min = min;
                    info.max = max;
                    submeshes.Add(info);
                }
            }

            // Test matching
            int matched = 0;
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

                if (bestMatch != null) matched++;
            }

            lines.Add($"Scene {m}: Unique Meshes={meshes.Count}, Total Submeshes={submeshes.Count}, Chunks={total}, Matched={matched}");
        }

        File.WriteAllLines("Temp/test_submesh_matching_all.txt", lines.ToArray());
        Debug.Log("TestSubmeshMatchingAllMaps completed!");
    }
}
