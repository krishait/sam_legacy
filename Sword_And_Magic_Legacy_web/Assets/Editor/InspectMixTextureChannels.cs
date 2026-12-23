using UnityEngine;
using System.IO;

public class InspectMixTextureChannels
{
    public static void Run()
    {
        string path = "Assets/Texture2D/J2_mixTexture.png";
        byte[] bytes = File.ReadAllBytes(path);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(bytes);

        Color32[] pix = tex.GetPixels32();
        long rSum = 0, gSum = 0, bSum = 0, aSum = 0;
        int rOnly = 0, gNonZero = 0, bNonZero = 0, aNonZero = 0;

        for (int i = 0; i < pix.Length; i++)
        {
            rSum += pix[i].r;
            gSum += pix[i].g;
            bSum += pix[i].b;
            aSum += pix[i].a;
            if (pix[i].g > 10) gNonZero++;
            if (pix[i].b > 10) bNonZero++;
            if (pix[i].a < 240) aNonZero++;
        }

        var lines = new System.Collections.Generic.List<string>();
        lines.Add($"J2_mixTexture.png: size=({tex.width}x{tex.height}), format={tex.format}");
        lines.Add($"Average: R={rSum/(float)pix.Length:F1}, G={gSum/(float)pix.Length:F1}, B={bSum/(float)pix.Length:F1}, A={aSum/(float)pix.Length:F1}");
        lines.Add($"gNonZero (>10): {gNonZero} ({gNonZero * 100f / pix.Length:F1}%)");
        lines.Add($"bNonZero (>10): {bNonZero} ({bNonZero * 100f / pix.Length:F1}%)");
        lines.Add($"aNon255 (<240): {aNonZero} ({aNonZero * 100f / pix.Length:F1}%)");

        File.WriteAllLines("Temp/inspect_mix_channels.txt", lines.ToArray());
        Debug.Log("InspectMixTextureChannels finished!");
    }
}
