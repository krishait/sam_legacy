using UnityEngine;
using UnityEditor;
using System.IO;

public class FixMixTextureImporter
{
    public static void Run()
    {
        string[] textures = new string[] {
            "Assets/Texture2D/J2_mixTexture.png",
            "Assets/Texture2D/J3_mixTexture.png",
            "Assets/Texture2D/mixTexture.png",
            "Assets/Texture2D/mixTexture_0.png",
            "Assets/Texture2D/mixTexture_1.png",
            "Assets/Texture2D/mixTexture_2.png",
            "Assets/Texture2D/mixTexture_3.png",
            "Assets/Texture2D/mixTexture_4.png",
            "Assets/Texture2D/mixTexture_5.png",
            "Assets/Texture2D/mixTexture_6.png"
        };

        var lines = new System.Collections.Generic.List<string>();
        foreach (var path in textures)
        {
            if (File.Exists(path))
            {
                TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti != null)
                {
                    bool changed = false;
                    if (ti.alphaIsTransparency)
                    {
                        ti.alphaIsTransparency = false;
                        changed = true;
                    }
                    if (ti.sRGBTexture)
                    {
                        ti.sRGBTexture = false;
                        changed = true;
                    }
                    if (changed)
                    {
                        ti.SaveAndReimport();
                        lines.Add($"Fixed & Reimported: {path} (alphaIsTransparency=false, sRGB=false)");
                    }
                    else
                    {
                        lines.Add($"Already OK: {path}");
                    }
                }
            }
        }

        File.WriteAllLines("Temp/fix_mix_importers.txt", lines.ToArray());
        Debug.Log("FixMixTextureImporter finished!");
    }
}
