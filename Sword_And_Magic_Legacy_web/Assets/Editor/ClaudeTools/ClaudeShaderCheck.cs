// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
// Claude: Editor-only diagnostics. "Claude/Check Shaders (Play)" lists every live material whose shader is not a
// project asset (e.g. a copy loaded from an Android asset bundle, which renders magenta in the DX11 editor), then runs
// UEGameObjectUtil.FixObjectShaders on all renderers and lists what is still not fixed.
// Output: <project>/ClaudeCLI/logs/shader_check.txt
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ClaudeShaderCheck
{
    [MenuItem("Claude/Check Shaders (Play)")]
    public static void Check()
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== Shader check " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " playing=" + Application.isPlaying);
        var renderers = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        sb.AppendLine("--- BEFORE fix");
        int before = Report(sb, renderers);
        foreach (var r in renderers)
        {
            if (r != null) UEEngine.UEGameObjectUtil.FixObjectShaders(r.gameObject);
        }
        sb.AppendLine("--- AFTER UEGameObjectUtil.FixObjectShaders");
        int after = Report(sb, renderers);
        string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ClaudeCLI", "logs"));
        Directory.CreateDirectory(dir);
        string file = Path.Combine(dir, "shader_check.txt");
        File.WriteAllText(file, sb.ToString(), new UTF8Encoding(false));
        Debug.Log("[ClaudeShaderCheck] non-project shaders before=" + before + " after=" + after + " -> " + file);
    }

    private static int Report(StringBuilder sb, Renderer[] renderers)
    {
        var seen = new HashSet<Material>();
        int n = 0;
        foreach (var r in renderers)
        {
            if (r == null) continue;
            foreach (var m in r.sharedMaterials)
            {
                if (m == null || !seen.Add(m)) continue;
                Shader s = m.shader;
                string path = s != null ? AssetDatabase.GetAssetPath(s) : "<null>";
                bool project = !string.IsNullOrEmpty(path) && path.StartsWith("Assets/");
                bool builtin = !string.IsNullOrEmpty(path) && !project; // Resources/unity_builtin_extra etc.
                if (project || builtin) continue;
                n++;
                sb.AppendLine("  MAT '" + m.name + "' shader='" + (s != null ? s.name : "<null>") + "' supported=" + (s != null && s.isSupported)
                    + " path='" + path + "' project-shader-exists=" + (s != null && FindProject(s.name) != null)
                    + " renderer=" + PathOf(r.transform) + " (" + r.GetType().Name + ")");
            }
        }
        sb.AppendLine("  total: " + n);
        return n;
    }

    private static Dictionary<string, Shader> s_Project;
    private static Shader FindProject(string name)
    {
        if (s_Project == null)
        {
            s_Project = new Dictionary<string, Shader>();
            foreach (var s in Resources.LoadAll<Shader>("shader"))
            {
                if (s != null && !s_Project.ContainsKey(s.name)) s_Project[s.name] = s;
            }
        }
        Shader r;
        return s_Project.TryGetValue(name, out r) ? r : null;
    }

    private static string PathOf(Transform t)
    {
        var parts = new List<string>();
        while (t != null && parts.Count < 7) { parts.Add(t.name); t = t.parent; }
        parts.Reverse();
        return string.Join("/", parts);
    }
}
