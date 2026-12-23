using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class InspectCharacterMat
{
    public static void Run()
    {
        List<string> lines = new List<string>();
        lines.Add("=== INSPECT CHARACTER PREFAB MATERIALS ===");

        string[] guids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/bundleresources/model/player" });
        lines.Add("Found prefabs: " + guids.Length);

        int count = 0;
        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;

            Renderer[] rends = prefab.GetComponentsInChildren<Renderer>(true);
            foreach (var r in rends)
            {
                if (r == null || r.sharedMaterials == null) continue;
                foreach (var m in r.sharedMaterials)
                {
                    if (m == null) continue;
                    lines.Add(string.Format("Prefab '{0}' Rend '{1}': Mat='{2}', Shader='{3}'",
                        prefab.name, r.name, m.name, m.shader != null ? m.shader.name : "null"));
                    
                    if (m.HasProperty("_flash"))
                        lines.Add("    _flash = " + m.GetFloat("_flash"));
                    if (m.HasProperty("_flashColor"))
                        lines.Add("    _flashColor = " + m.GetColor("_flashColor"));
                    if (m.HasProperty("_ambientFactor"))
                        lines.Add("    _ambientFactor = " + m.GetFloat("_ambientFactor"));
                    if (m.HasProperty("_lightPos"))
                        lines.Add("    _lightPos = " + m.GetVector("_lightPos"));
                    if (m.HasProperty("_MainTex"))
                        lines.Add("    _MainTex = " + (m.GetTexture("_MainTex") != null ? m.GetTexture("_MainTex").name : "null"));
                    if (m.HasProperty("_AlphaTex"))
                        lines.Add("    _AlphaTex = " + (m.GetTexture("_AlphaTex") != null ? m.GetTexture("_AlphaTex").name : "null"));
                    if (m.HasProperty("_Cutoff"))
                        lines.Add("    _Cutoff = " + m.GetFloat("_Cutoff"));

                    count++;
                    if (count >= 10) break;
                }
                if (count >= 10) break;
            }
            if (count >= 10) break;
        }

        File.WriteAllLines("Temp/inspect_character_mat.txt", lines.ToArray());
        Debug.Log("Wrote Temp/inspect_character_mat.txt");
    }
}
