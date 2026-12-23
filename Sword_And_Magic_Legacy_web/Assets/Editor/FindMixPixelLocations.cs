using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class FindMixPixelLocations
{
    public static void Run()
    {
        string texPath = "Assets/Texture2D/J2_mixTexture.png";
        byte[] bytes = File.ReadAllBytes(texPath);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(bytes);

        List<string> lines = new List<string>();
        lines.Add($"Texture size: {tex.width}x{tex.height}");

        int minGreenY = tex.height, maxGreenY = 0;
        int minGreenX = tex.width, maxGreenX = 0;
        int minBlueY = tex.height, maxBlueY = 0;
        int minBlueX = tex.width, maxBlueX = 0;

        for (int y = 0; y < tex.height; y++)
        {
            for (int x = 0; x < tex.width; x++)
            {
                Color c = tex.GetPixel(x, y);
                if (c.g > 0.05f)
                {
                    minGreenY = Mathf.Min(minGreenY, y);
                    maxGreenY = Mathf.Max(maxGreenY, y);
                    minGreenX = Mathf.Min(minGreenX, x);
                    maxGreenX = Mathf.Max(maxGreenX, x);
                }
                if (c.b > 0.05f)
                {
                    minBlueY = Mathf.Min(minBlueY, y);
                    maxBlueY = Mathf.Max(maxBlueY, y);
                    minBlueX = Mathf.Min(minBlueX, x);
                    maxBlueX = Mathf.Max(maxBlueX, x);
                }
            }
        }

        lines.Add($"Green bounds in texture: X=[{minGreenX}, {maxGreenX}] ({minGreenX/(float)tex.width:F3}..{maxGreenX/(float)tex.width:F3}), Y=[{minGreenY}, {maxGreenY}] ({minGreenY/(float)tex.height:F3}..{maxGreenY/(float)tex.height:F3})");
        lines.Add($"Blue bounds in texture:  X=[{minBlueX}, {maxBlueX}] ({minBlueX/(float)tex.width:F3}..{maxBlueX/(float)tex.width:F3}), Y=[{minBlueY}, {maxBlueY}] ({minBlueY/(float)tex.height:F3}..{maxBlueY/(float)tex.height:F3})");

        File.WriteAllLines("Temp/mix_pixel_bounds.txt", lines.ToArray());
        Debug.Log("FindMixPixelLocations done!");
    }
}
