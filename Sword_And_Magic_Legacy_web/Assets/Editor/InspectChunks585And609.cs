using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Text;

public class InspectChunks585And609
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();

        StringBuilder sb = new StringBuilder();
        int[] chunkIndices = new int[] { 585, 586, 587, 609, 610, 611, 633, 634, 635 };

        foreach (int idx in chunkIndices)
        {
            var chunk = tdi.mChunkList[idx];
            var child = tdi.transform.Find(chunk.ChunkName);
            var mf = child != null ? child.GetComponent<MeshFilter>() : null;
            var mr = child != null ? child.GetComponent<MeshRenderer>() : null;
            Mesh m = mf != null ? mf.sharedMesh : null;

            sb.AppendLine($"--- Chunk[{idx}] '{chunk.ChunkName}' (mOffset={chunk.mOffset}) ---");
            if (m == null)
            {
                sb.AppendLine("  Mesh: null");
                continue;
            }

            sb.AppendLine($"  Mesh name: {m.name}, verts: {m.vertexCount}, submeshes: {m.subMeshCount}, bounds: {m.bounds}");
            sb.AppendLine($"  Materials: {(mr != null && mr.sharedMaterial != null ? mr.sharedMaterial.name : "null")}");
            sb.AppendLine($"  Shader: {(mr != null && mr.sharedMaterial != null ? mr.sharedMaterial.shader.name : "null")}");
            sb.AppendLine($"  Lightmap: index={mr.lightmapIndex}, scaleOffset={mr.lightmapScaleOffset}");

            if (m.colors != null && m.colors.Length > 0)
                sb.AppendLine($"  Colors[0..2]: {m.colors[0]}, {m.colors[1]}, {m.colors[2]}");
            else
                sb.AppendLine("  Colors: null/empty");

            if (m.uv != null && m.uv.Length > 0)
                sb.AppendLine($"  UV[0]={m.uv[0]}, UV[mid]={m.uv[m.uv.Length/2]}, UV[last]={m.uv[m.uv.Length-1]}");
            else
                sb.AppendLine("  UV: null/empty");

            if (m.uv2 != null && m.uv2.Length > 0)
                sb.AppendLine($"  UV2[0]={m.uv2[0]}, UV2[mid]={m.uv2[m.uv2.Length/2]}, UV2[last]={m.uv2[m.uv2.Length-1]}");
            else
                sb.AppendLine("  UV2: null/empty");
        }

        File.WriteAllText("Temp/inspect_chunks_585_609.txt", sb.ToString());
        Debug.Log("InspectChunks585And609 done!");
    }
}
