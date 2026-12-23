using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class DiagnoseBlending
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        List<string> lines = new List<string>();
        lines.Add("=== DIAGNOSE TERRAIN BLENDING ===");

        // Let's inspect terrain_material_4
        Material mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/terrain_material_4.mat");
        if (mat != null)
        {
            lines.Add("Material: " + mat.name + ", Shader: " + mat.shader.name);
            Texture ctrl = mat.GetTexture("_Control");
            Texture s0 = mat.GetTexture("_Splat0");
            Texture s1 = mat.GetTexture("_Splat1");
            Texture s2 = mat.GetTexture("_Splat2");
            Texture s3 = mat.GetTexture("_Splat3");
            lines.Add($"_Control: {(ctrl != null ? ctrl.name + " (" + AssetDatabase.GetAssetPath(ctrl) + ")" : "null")}");
            lines.Add($"_Splat0: {(s0 != null ? s0.name + " (" + AssetDatabase.GetAssetPath(s0) + ")" : "null")}");
            lines.Add($"_Splat1: {(s1 != null ? s1.name + " (" + AssetDatabase.GetAssetPath(s1) + ")" : "null")}");
            lines.Add($"_Splat2: {(s2 != null ? s2.name + " (" + AssetDatabase.GetAssetPath(s2) + ")" : "null")}");
            lines.Add($"_Splat3: {(s3 != null ? s3.name + " (" + AssetDatabase.GetAssetPath(s3) + ")" : "null")}");

            // Texture importer settings
            if (ctrl != null)
            {
                TextureImporter ti = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(ctrl)) as TextureImporter;
                if (ti != null)
                {
                    lines.Add($"_Control Importer: sRGB={ti.sRGBTexture}, alphaSource={ti.alphaSource}, alphaIsTransparency={ti.alphaIsTransparency}, wrapMode={ti.wrapMode}, filterMode={ti.filterMode}, npotScale={ti.npotScale}");
                }
            }
        }

        // Let's check all terrain materials used across the scene
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        HashSet<Material> mats = new HashSet<Material>();
        for (int i = 0; i < tdi.transform.childCount; i++)
        {
            var mr = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
            if (mr != null && mr.sharedMaterial != null)
            {
                mats.Add(mr.sharedMaterial);
            }
        }
        lines.Add($"\nTotal unique materials on {tdi.transform.childCount} terrain chunks: {mats.Count}");
        foreach (var m in mats)
        {
            lines.Add($"  Mat: {m.name}, Shader: {m.shader.name}");
        }

        File.WriteAllLines("Temp/diagnose_blending.txt", lines.ToArray());
        Debug.Log("DiagnoseBlending completed!");
    }
}
