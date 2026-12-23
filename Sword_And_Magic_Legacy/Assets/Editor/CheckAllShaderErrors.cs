using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

[InitializeOnLoad]
public class CheckAllShaderErrors
{
    static CheckAllShaderErrors()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        if (File.Exists("Temp/check_shaders.trigger"))
        {
            try { File.Delete("Temp/check_shaders.trigger"); } catch {}
            Run();
        }
    }

    public static void Run()
    {
        List<string> lines = new List<string>();
        lines.Add("=== CHECKING ALL SHADERS IN PROJECT ===");

        string[] guids = AssetDatabase.FindAssets("t:Shader");
        lines.Add("Found " + guids.Length + " shaders in AssetDatabase.");

        int brokenCount = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Shader s = AssetDatabase.LoadAssetAtPath<Shader>(path);
            if (s == null) continue;

            int msgCount = ShaderUtil.GetShaderMessageCount(s);
            bool supp = s.isSupported;

            if (msgCount > 0 || !supp)
            {
                brokenCount++;
                lines.Add(string.Format("BROKEN/WARN: '{0}' ({1}) supp={2}, msgs={3}", s.name, path, supp, msgCount));
                var msgs = ShaderUtil.GetShaderMessages(s);
                foreach (var m in msgs)
                {
                    lines.Add(string.Format("   [{0}] line {1}: {2}", m.severity, m.line, m.message));
                }
            }
        }

        lines.Add("\nTotal broken/warn shaders: " + brokenCount);
        File.WriteAllLines("Temp/all_shader_errors.txt", lines.ToArray());
        Debug.Log("Wrote Temp/all_shader_errors.txt");
    }
}
