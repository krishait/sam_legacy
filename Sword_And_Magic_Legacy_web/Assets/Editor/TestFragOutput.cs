using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class TestFragOutput
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();

        string texPath = "Assets/Texture2D/J2_mixTexture.png";
        byte[] bytes = File.ReadAllBytes(texPath);
        Texture2D mixTex = new Texture2D(2, 2);
        mixTex.LoadImage(bytes);

        // Let's sample UVs of chunk 585 (which looks yellow) and chunk 609 (which looks brown)
        var c585 = tdi.transform.Find("sub_Terrain585").GetComponent<MeshFilter>().sharedMesh;
        var c609 = tdi.transform.Find("sub_Terrain609").GetComponent<MeshFilter>().sharedMesh;
        var c587 = tdi.transform.Find("sub_Terrain587").GetComponent<MeshFilter>().sharedMesh;

        System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string>();

        lines.Add("=== CHUNK 585 UVs and MixTex samples ===");
        for (int i = 0; i < c585.vertexCount; i += 20)
        {
            Vector2 uv = c585.uv[i];
            Color ctrl = mixTex.GetPixelBilinear(uv.x, uv.y);
            lines.Add($"  vert[{i}]: uv=({uv.x:F3}, {uv.y:F3}) -> ctrl=({ctrl.r:F2}, {ctrl.g:F2}, {ctrl.b:F2}, {ctrl.a:F2})");
        }

        lines.Add("\n=== CHUNK 609 UVs and MixTex samples ===");
        for (int i = 0; i < c609.vertexCount; i += 20)
        {
            Vector2 uv = c609.uv[i];
            Color ctrl = mixTex.GetPixelBilinear(uv.x, uv.y);
            lines.Add($"  vert[{i}]: uv=({uv.x:F3}, {uv.y:F3}) -> ctrl=({ctrl.r:F2}, {ctrl.g:F2}, {ctrl.b:F2}, {ctrl.a:F2})");
        }

        lines.Add("\n=== CHUNK 587 UVs and MixTex samples ===");
        for (int i = 0; i < c587.vertexCount; i += 20)
        {
            Vector2 uv = c587.uv[i];
            Color ctrl = mixTex.GetPixelBilinear(uv.x, uv.y);
            lines.Add($"  vert[{i}]: uv=({uv.x:F3}, {uv.y:F3}) -> ctrl=({ctrl.r:F2}, {ctrl.g:F2}, {ctrl.b:F2}, {ctrl.a:F2})");
        }

        File.WriteAllLines("Temp/test_frag_output.txt", lines.ToArray());
        Debug.Log("TestFragOutput done!");
    }
}
