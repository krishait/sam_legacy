using UnityEngine;
using UnityEditor;
using System.IO;

public class InspectLMTextureDetails
{
    public static void Run()
    {
        var lms = LightmapSettings.lightmaps;
        var lines = new System.Collections.Generic.List<string>();
        for (int i = 0; i < lms.Length; i++)
        {
            var c = lms[i].lightmapColor;
            if (c != null)
            {
                lines.Add($"LM[{i}]: name={c.name}, format={c.format}, width={c.width}, height={c.height}, mipmaps={c.mipmapCount}, filterMode={c.filterMode}, aniso={c.anisoLevel}");
            }
        }
        File.WriteAllLines("Temp/inspect_lm_details.txt", lines.ToArray());
        Debug.Log("InspectLMTextureDetails finished!");
    }
}
