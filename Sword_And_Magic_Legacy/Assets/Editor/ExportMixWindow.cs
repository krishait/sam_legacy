using UnityEngine;
using UnityEditor;
using System.IO;

public class ExportMixWindow
{
    public static void Run()
    {
        string texPath = "Assets/Texture2D/J2_mixTexture.png";
        byte[] bytes = File.ReadAllBytes(texPath);
        Texture2D mixTex = new Texture2D(2, 2);
        mixTex.LoadImage(bytes);

        // Window: U in [0.30, 0.55], V in [0.58, 0.72]
        int xMin = Mathf.FloorToInt(0.30f * mixTex.width);
        int xMax = Mathf.CeilToInt(0.55f * mixTex.width);
        int yMin = Mathf.FloorToInt(0.58f * mixTex.height);
        int yMax = Mathf.CeilToInt(0.72f * mixTex.height);

        int w = xMax - xMin;
        int h = yMax - yMin;

        Texture2D crop = new Texture2D(w, h, TextureFormat.RGB24, false);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                Color c = mixTex.GetPixel(xMin + x, yMin + y);
                crop.SetPixel(x, y, new Color(c.r, c.g, c.b, 1f));
            }
        }
        crop.Apply();

        File.WriteAllBytes("Temp/mix_window.png", crop.EncodeToPNG());
        Debug.Log($"ExportMixWindow saved {w}x{h} to Temp/mix_window.png!");
    }
}
