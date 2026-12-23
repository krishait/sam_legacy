using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class InspectMixPatch
{
    public static void Run()
    {
        string texPath = "Assets/Texture2D/J2_mixTexture.png";
        byte[] bytes = File.ReadAllBytes(texPath);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(bytes);

        List<string> lines = new List<string>();
        lines.Add($"J2_mixTexture: {tex.width}x{tex.height}, format={tex.format}");

        // Sample area U in [0.35, 0.48], V in [0.12, 0.22]
        int xMin = Mathf.FloorToInt(0.35f * tex.width);
        int xMax = Mathf.CeilToInt(0.48f * tex.width);
        int yMin = Mathf.FloorToInt(0.12f * tex.height);
        int yMax = Mathf.CeilToInt(0.22f * tex.height);

        lines.Add($"Sample window: X=[{xMin}, {xMax}], Y=[{yMin}, {yMax}]");

        Color[] pixels = tex.GetPixels(xMin, yMin, xMax - xMin, yMax - yMin);
        float minR = 1, maxR = 0, minG = 1, maxG = 0, minB = 1, maxB = 0, minA = 1, maxA = 0;
        foreach (var c in pixels)
        {
            minR = Mathf.Min(minR, c.r); maxR = Mathf.Max(maxR, c.r);
            minG = Mathf.Min(minG, c.g); maxG = Mathf.Max(maxG, c.g);
            minB = Mathf.Min(minB, c.b); maxB = Mathf.Max(maxB, c.b);
            minA = Mathf.Min(minA, c.a); maxA = Mathf.Max(maxA, c.a);
        }
        lines.Add($"Window colors: R=[{minR:F2}, {maxR:F2}], G=[{minG:F2}, {maxG:F2}], B=[{minB:F2}, {maxB:F2}], A=[{minA:F2}, {maxA:F2}]");

        Color[] allPix = tex.GetPixels();
        int hasNonZeroAlpha = 0;
        int hasNonZeroBlue = 0;
        int hasNonZeroGreen = 0;
        foreach (var c in allPix)
        {
            if (c.a > 0.05f) hasNonZeroAlpha++;
            if (c.b > 0.05f) hasNonZeroBlue++;
            if (c.g > 0.05f) hasNonZeroGreen++;
        }
        lines.Add($"Whole texture: total={allPix.Length}, nonZeroA={hasNonZeroAlpha}, nonZeroB={hasNonZeroBlue}, nonZeroG={hasNonZeroGreen}");

        // Now inspect the UV of chunks around X = -60..0, Z = -200..-140
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        for (int i = 0; i < tdi.mChunkList.Count; i++)
        {
            var chunk = tdi.mChunkList[i];
            if (chunk.mOffset.x >= -60 && chunk.mOffset.x <= 0 && chunk.mOffset.y >= -200 && chunk.mOffset.y <= -140)
            {
                var child = tdi.transform.Find(chunk.ChunkName);
                var mf = child != null ? child.GetComponent<MeshFilter>() : null;
                var m = mf != null ? mf.sharedMesh : null;
                if (m != null)
                {
                    lines.Add($"Chunk[{i}] '{chunk.ChunkName}' (Offset={chunk.mOffset}): Mesh={m.name}, verts={m.vertexCount}, bounds={m.bounds}");
                    lines.Add($"  uv[0]={m.uv[0]}, uv[mid]={m.uv[m.uv.Length/2]}, uv[last]={m.uv[m.uv.Length-1]}");
                }
            }
        }

        File.WriteAllLines("Temp/inspect_mix_patch.txt", lines.ToArray());
        Debug.Log("InspectMixPatch done!");
    }
}
