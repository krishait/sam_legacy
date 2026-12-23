using UnityEngine;
using UnityEditor;
using System.IO;

public class InspectTextureColors
{
    public static void Run()
    {
        string[] names = new string[] {
            "Assets/Texture2D/J2_01_0.png",
            "Assets/Texture2D/J2_02_0.png",
            "Assets/Texture2D/J2_03_0.png",
            "Assets/Texture2D/J2_04_0.png",
            "Assets/Texture2D/yan_shamo_tuji01_0.png"
        };

        var lines = new System.Collections.Generic.List<string>();
        foreach (var path in names)
        {
            if (File.Exists(path))
            {
                byte[] bytes = File.ReadAllBytes(path);
                Texture2D t2 = new Texture2D(2, 2);
                t2.LoadImage(bytes);
                Color32[] pixels = t2.GetPixels32();
                double r = 0, g = 0, b = 0;
                for (int i = 0; i < pixels.Length; i++)
                {
                    r += pixels[i].r;
                    g += pixels[i].g;
                    b += pixels[i].b;
                }
                r /= pixels.Length;
                g /= pixels.Length;
                b /= pixels.Length;
                lines.Add($"{path}: size=({t2.width}x{t2.height}), avgRGB=({r:F1}, {g:F1}, {b:F1}), hex=#{((int)r):X2}{((int)g):X2}{((int)b):X2}");
            }
            else
            {
                lines.Add($"{path}: NOT FOUND");
            }
        }
        File.WriteAllLines("Temp/inspect_tex_colors.txt", lines.ToArray());
        Debug.Log("InspectTextureColors finished!");
    }
}
