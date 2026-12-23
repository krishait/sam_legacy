using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class CheckAllChunkUVs
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();

        List<string> lines = new List<string>();
        lines.Add("=== CHECKING ALL CHUNK UV DISCREPANCIES ===");

        int badCount = 0;
        int goodCount = 0;

        for (int i = 0; i < tdi.mChunkList.Count; i++)
        {
            var chunk = tdi.mChunkList[i];
            var child = tdi.transform.Find(chunk.ChunkName);
            var mf = child != null ? child.GetComponent<MeshFilter>() : null;
            var m = mf != null ? mf.sharedMesh : null;
            if (m != null && m.uv != null && m.uv.Length > 0)
            {
                // Compare m.uv[0] with expected UV based on chunk.mOffset
                // In Unity terrain chunk grid:
                // Expected U at chunk center = (m.bounds.center.x + 192) / 384
                // Expected V at chunk center = (m.bounds.center.z + 256) / 512
                float expU = (m.bounds.center.x + 192f) / 384f;
                float expV = (m.bounds.center.z + 256f) / 512f;

                // Actual average UV
                Vector2 avgUV = Vector2.zero;
                foreach (var uv in m.uv) avgUV += uv;
                avgUV /= m.uv.Length;

                float diffU = Mathf.Abs(avgUV.x - expU);
                float diffV = Mathf.Abs(avgUV.y - expV);

                if (diffU > 0.05f || diffV > 0.05f)
                {
                    badCount++;
                    if (badCount <= 10)
                    {
                        lines.Add($"Bad Chunk[{i}] '{chunk.ChunkName}': Center=({m.bounds.center.x:F1}, {m.bounds.center.z:F1}) -> ExpUV=({expU:F3}, {expV:F3}), ActualUV=({avgUV.x:F3}, {avgUV.y:F3}), diff=({diffU:F3}, {diffV:F3})");
                    }
                }
                else
                {
                    goodCount++;
                }
            }
        }

        lines.Add($"Total checked: Good={goodCount}, Bad={badCount}");
        File.WriteAllLines("Temp/chunk_uv_check.txt", lines.ToArray());
        Debug.Log($"CheckAllChunkUVs: Good={goodCount}, Bad={badCount}");
    }
}
