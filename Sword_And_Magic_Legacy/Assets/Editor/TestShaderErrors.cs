using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class TestShaderErrors
{
    public static void Run()
    {
        List<string> lines = new List<string>();
        lines.Add("=== TESTING SHADER COMPILATION ERRORS ===");

        string[] shadersToCheck = new string[]
        {
            "UE/Scene/Sky_Surround",
            "UE/Scene/Sky_Cap",
            "UE/Effect/Effect_additive",
            "UE/Scene/Scene_reflection_blend",
            "Custom/SimpleBlur",
            "RealSky/RealSky",
            "UE/Character/Player_Normal",
            "UE/Character/Player_Normal_pointLight",
            "UE/Character/Player_Add",
            "UE/Weapon/Weapon",
            "UE/Weapon/Weapon_cull_off",
            "UE/Scene/After lightMap/normal scn obj",
            "UE/Scene/No lightMap/normal scn obj",
            "Unlit/Transparent Colored",
            "Unlit/Text",
            "Unlit/Texture Eraser",
            "UE/UI/UI_mask",
            "UE/UI/UI_Portrait",
            "Mobile/Particles/Additive(Top)",
            "Terrain/3DText"
        };

        foreach (var name in shadersToCheck)
        {
            Shader s = Shader.Find(name);
            if (s == null)
            {
                lines.Add(string.Format("Shader '{0}': NOT FOUND via Shader.Find", name));
                continue;
            }

            int count = ShaderUtil.GetShaderMessageCount(s);
            lines.Add(string.Format("Shader '{0}' (supp={1}, messages={2}):", name, s.isSupported, count));
            if (count > 0)
            {
                var msgs = ShaderUtil.GetShaderMessages(s);
                foreach (var msg in msgs)
                {
                    lines.Add(string.Format("  [{0}] Line {1}: {2} (platform={3})",
                        msg.severity, msg.line, msg.message, msg.platform));
                }
            }
        }

        File.WriteAllLines("Temp/shader_errors.txt", lines.ToArray());
        Debug.Log("Wrote Temp/shader_errors.txt");
    }
}
