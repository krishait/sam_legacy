using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Text;

public class SampleDuneMixTexture
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();

        string texPath = "Assets/Texture2D/J2_mixTexture.png";
        byte[] bytes = File.ReadAllBytes(texPath);
        Texture2D mixTex = new Texture2D(2, 2);
        mixTex.LoadImage(bytes);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== MIX TEXTURE SAMPLES AT DUNE CHUNKS ===");

        int[] list = new int[] { 
            248, 249, 250, 251, 252,
            272, 273, 274, 275, 276,
            296, 297, 298, 299, 300 
        };

        foreach (int idx in list)
        {
            var chunk = tdi.mChunkList[idx];
            var child = tdi.transform.Find(chunk.ChunkName);
            var m = child.GetComponent<MeshFilter>().sharedMesh;

            Vector2 centerUV = m.uv[m.uv.Length / 2];
            Color c = mixTex.GetPixelBilinear(centerUV.x, centerUV.y);

            sb.AppendLine($"Chunk[{idx}] '{chunk.ChunkName}': Offset=({chunk.mOffset.x:F0}, {chunk.mOffset.y:F0}), centerUV=({centerUV.x:F3}, {centerUV.y:F3}) -> RGBA=({c.r:F2}, {c.g:F2}, {c.b:F2}, {c.a:F2})");
        }

        File.WriteAllText("Temp/sample_dune_mix.txt", sb.ToString());
        Debug.Log("SampleDuneMixTexture done!");
    }
}
