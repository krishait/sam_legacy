using UnityEngine;
using UnityEditor;
using System.IO;

[InitializeOnLoad]
public class InspectAlphaPng
{
    static InspectAlphaPng()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        if (File.Exists("Temp/inspect_alpha.trigger"))
        {
            try { File.Delete("Temp/inspect_alpha.trigger"); } catch {}
            Run();
        }
    }

    public static void Run()
    {
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/Alpha.png");
        if (tex != null)
        {
            Debug.Log(string.Format("Alpha.png: {0}x{1}, format={2}", tex.width, tex.height, tex.format));
            // Read pixels if possible or make readable
            string path = AssetDatabase.GetAssetPath(tex);
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null && !ti.isReadable)
            {
                ti.isReadable = true;
                ti.SaveAndReimport();
            }
            Color[] pix = tex.GetPixels();
            Debug.Log(string.Format("Alpha.png pix[0]={0}, pix[mid]={1}, pix[last]={2}", pix[0], pix[pix.Length/2], pix[pix.Length-1]));
        }
        else
        {
            Debug.Log("Alpha.png is null!");
        }
    }
}
