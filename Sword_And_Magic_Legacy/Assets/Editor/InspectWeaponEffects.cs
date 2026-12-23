using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class InspectWeaponEffects
{
    public static void Run()
    {
        List<string> lines = new List<string>();
        lines.Add("=== INSPECT WEAPON EFFECTS START ===");

        string userProfile = System.Environment.GetEnvironmentVariable("USERPROFILE");
        string updateDir = Path.Combine(userProfile, @"AppData\LocalLow\UEGame\Sword and Magic\Update");
        string shaderBundlePath = Path.Combine(updateDir, "assets&resources&shader.bundle");

        AssetBundle sb = null;
        if (File.Exists(shaderBundlePath))
        {
            sb = AssetBundle.LoadFromFile(shaderBundlePath);
            lines.Add("Loaded shader bundle: " + (sb != null));
            if (sb != null)
            {
                var allShaders = sb.LoadAllAssets<Shader>();
                lines.Add("Shader count in bundle: " + allShaders.Length);
                foreach (var s in allShaders)
                {
                    lines.Add(string.Format("  Shader in bundle: '{0}' (isSupported: {1})", s.name, s.isSupported));
                }
            }
        }
        else
        {
            lines.Add("Shader bundle NOT FOUND at: " + shaderBundlePath);
        }

        lines.Add("\n--- Testing Shader.Find and UEMacroConf.GetShader ---");
        string[] testShaderNames = new string[]
        {
            "UE/Effect/Effect_additive",
            "UE/Effect/Effect_additive_LV1",
            "UE/Effect/Effect_additive_LV2",
            "UE/Effect/Effect_additive_LV3",
            "UE/Effect/Effect_blend",
            "UE/Effect/Effect_displacement_add",
            "UE/Scene/After lightMap/normal scn obj",
            "UE/Scene/No lightMap/normal scn obj"
        };

        foreach (var sn in testShaderNames)
        {
            Shader sf = Shader.Find(sn);
            Shader sg = UEMacroConf.GetShader(sn);
            lines.Add(string.Format("Shader '{0}': Shader.Find={1} (supp={2}), UEMacroConf.GetShader={3} (supp={4})",
                sn,
                sf != null ? sf.name : "NULL",
                sf != null ? sf.isSupported.ToString() : "N/A",
                sg != null ? sg.name : "NULL",
                sg != null ? sg.isSupported.ToString() : "N/A"
            ));
        }

        string weaponBundlePath = Path.Combine(updateDir, "assets&resources&effect&weapon_shengji.bundle");
        if (File.Exists(weaponBundlePath))
        {
            AssetBundle wb = AssetBundle.LoadFromFile(weaponBundlePath);
            lines.Add("\n--- Loaded weapon_shengji.bundle: " + (wb != null) + " ---");
            if (wb != null)
            {
                string[] prefabsToTest = new string[]
                {
                    "MoDaoShiWuQi_10.prefab",
                    "WuNiangWuQi_10.prefab",
                    "WuNiangWuQi_01.prefab",
                    "Archer_10.prefab",
                    "ZS_WuQiShengJi_10.prefab"
                };

                foreach (var pName in prefabsToTest)
                {
                    lines.Add("\n--- Testing Prefab: " + pName + " ---");
                    GameObject go = wb.LoadAsset<GameObject>(pName);
                    if (go == null)
                    {
                        // Try full path
                        foreach (var an in wb.GetAllAssetNames())
                        {
                            if (an.EndsWith(pName.ToLowerInvariant()))
                            {
                                go = wb.LoadAsset<GameObject>(an);
                                break;
                            }
                        }
                    }

                    if (go == null)
                    {
                        lines.Add("  FAILED to load prefab: " + pName);
                        continue;
                    }

                    Renderer[] rends = go.GetComponentsInChildren<Renderer>(true);
                    lines.Add(string.Format("  Prefab '{0}' has {1} renderers", go.name, rends.Length));
                    foreach (var r in rends)
                    {
                        lines.Add(string.Format("    Renderer '{0}' ({1}):", r.name, r.GetType().Name));
                        if (r.sharedMaterials != null)
                        {
                            for (int mi = 0; mi < r.sharedMaterials.Length; mi++)
                            {
                                Material m = r.sharedMaterials[mi];
                                if (m == null)
                                {
                                    lines.Add(string.Format("      Mat[{0}]: NULL", mi));
                                    continue;
                                }
                                string beforeS = m.shader != null ? m.shader.name : "NULL";
                                bool beforeSupp = m.shader != null && m.shader.isSupported;
                                bool fixedOk = UEEngine.UEGameObjectUtil.FixMaterialShader(m, r);
                                string afterS = m.shader != null ? m.shader.name : "NULL";
                                bool afterSupp = m.shader != null && m.shader.isSupported;
                                lines.Add(string.Format("      Mat[{0}] '{1}': Shader '{2}' (supp={3}) -> Fix={4} -> '{5}' (supp={6})",
                                    mi, m.name, beforeS, beforeSupp, fixedOk, afterS, afterSupp));
                            }
                        }
                    }
                }
                wb.Unload(true);
            }
        }
        else
        {
            lines.Add("\nweapon_shengji.bundle NOT FOUND at: " + weaponBundlePath);
        }

        string dancerWeaponBundlePath = Path.Combine(updateDir, "assets&resources&model&weapon&player&dancer.bundle");
        if (File.Exists(dancerWeaponBundlePath))
        {
            AssetBundle dwb = AssetBundle.LoadFromFile(dancerWeaponBundlePath);
            lines.Add("\n--- Loaded dancer weapon bundle: " + (dwb != null) + " ---");
            if (dwb != null)
            {
                foreach (string an in dwb.GetAllAssetNames())
                {
                    if (an.Contains("wuniangwuqi80") && an.EndsWith(".prefab"))
                    {
                        GameObject go = dwb.LoadAsset<GameObject>(an);
                        lines.Add("  Testing asset: " + an + " (loaded=" + (go != null) + ")");
                        if (go != null)
                        {
                            Renderer[] rends = go.GetComponentsInChildren<Renderer>(true);
                            lines.Add(string.Format("    Renderer count: {0}", rends.Length));
                            foreach (var r in rends)
                            {
                                if (r.sharedMaterials != null)
                                {
                                    for (int mi = 0; mi < r.sharedMaterials.Length; mi++)
                                    {
                                        Material m = r.sharedMaterials[mi];
                                        if (m == null) continue;
                                        string beforeS = m.shader != null ? m.shader.name : "NULL";
                                        bool beforeSupp = m.shader != null && m.shader.isSupported;
                                        bool fixedOk = UEEngine.UEGameObjectUtil.FixMaterialShader(m, r);
                                        string afterS = m.shader != null ? m.shader.name : "NULL";
                                        bool afterSupp = m.shader != null && m.shader.isSupported;
                                        lines.Add(string.Format("      Renderer '{0}' Mat[{1}] '{2}': '{3}' (supp={4}) -> Fix={5} -> '{6}' (supp={7})",
                                            r.name, mi, m.name, beforeS, beforeSupp, fixedOk, afterS, afterSupp));
                                    }
                                }
                            }
                        }
                    }
                }
                dwb.Unload(true);
            }
        }

        if (sb != null)
        {
            sb.Unload(true);
        }

        lines.Add("\n=== INSPECT WEAPON EFFECTS END ===");
        File.WriteAllLines("Temp/inspect_weapon_effects.txt", lines.ToArray());
        Debug.Log("Wrote Temp/inspect_weapon_effects.txt");
    }
}
