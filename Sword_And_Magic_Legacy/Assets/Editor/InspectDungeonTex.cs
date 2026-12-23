using UnityEngine;
using UnityEditor;
using System.IO;

[InitializeOnLoad]
public class InspectDungeonTex
{
    static InspectDungeonTex()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        if (File.Exists("Temp/inspect_dungeon_tex.trigger"))
        {
            try { File.Delete("Temp/inspect_dungeon_tex.trigger"); } catch {}
            Run();
        }
    }

    public static void Run()
    {
        string p = File.Exists("Assets/BundleResources/interface/atlas/textures/source_dungeon/dungeon_inlist_img_bg1.tga")
            ? "Assets/BundleResources/interface/atlas/textures/source_dungeon/dungeon_inlist_img_bg1.tga"
            : "Assets/Resources/interface/atlas/textures/source_dungeon/dungeon_inlist_img_bg1.tga";
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        if (tex != null)
        {
            Debug.Log(string.Format("bg1.tga: {0}x{1}, format={2}", tex.width, tex.height, tex.format));
            string path = AssetDatabase.GetAssetPath(tex);
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null && !ti.isReadable)
            {
                ti.isReadable = true;
                ti.SaveAndReimport();
            }
            Color[] pix = tex.GetPixels();
            Debug.Log(string.Format("bg1.tga pix[0]={0}, pix[mid]={1}", pix[0], pix[pix.Length/2]));
        }
    }
}
