using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Text;

public class InspectDuneChunks
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== DUNE CHUNKS AT Z=19..21, X=7..13 ===");

        for (int i = 0; i < tdi.mChunkList.Count; i++)
        {
            var chunk = tdi.mChunkList[i];
            int ix = Mathf.RoundToInt((chunk.mOffset.x + 192f) / 16f);
            int iz = Mathf.RoundToInt((chunk.mOffset.y + 256f) / 16f);

            if (iz >= 19 && iz <= 21 && ix >= 7 && ix <= 13)
            {
                var child = tdi.transform.Find(chunk.ChunkName);
                var mf = child != null ? child.GetComponent<MeshFilter>() : null;
                var mr = child != null ? child.GetComponent<MeshRenderer>() : null;
                Mesh m = mf != null ? mf.sharedMesh : null;

                sb.AppendLine($"Chunk[{i}] '{chunk.ChunkName}': ix={ix}, iz={iz}, Offset=({chunk.mOffset.x:F1}, {chunk.mOffset.y:F1})");
                if (m != null)
                {
                    sb.AppendLine($"   Mesh={m.name}, verts={m.vertexCount}");
                    sb.AppendLine($"   uv[0]={m.uv[0]}, uv[mid]={m.uv[m.uv.Length/2]}, uv[last]={m.uv[m.uv.Length-1]}");
                    sb.AppendLine($"   uv2[0]={m.uv2[0]}, uv2[mid]={m.uv2[m.uv2.Length/2]}, uv2[last]={m.uv2[m.uv2.Length-1]}");
                }
            }
        }

        File.WriteAllText("Temp/inspect_dune_chunks.txt", sb.ToString());
        Debug.Log("InspectDuneChunks completed!");
    }
}
