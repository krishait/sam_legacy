// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
// Claude: Editor-only diagnostics. Menu "Claude/Dump Render Info" writes every material used by
// renderers in the running game (shader, queue, saved properties, textures, mesh attributes) to
// <project>/ClaudeCLI/logs/render_dump.txt and exports key textures to ClaudeCLI/logs/tex/*.png.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class ClaudeRenderDump
{
    private static readonly string[] ExportShaderKeys = { "Wing", "Mount", "Terrain", "Monster", "leaf", "grass", "Grass", "Skin_tint" };

    [MenuItem("Claude/Dump Render Info")]
    public static void Dump()
    {
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ClaudeCLI", "logs"));
        string texDir = Path.Combine(root, "tex");
        Directory.CreateDirectory(texDir);
        var sb = new StringBuilder();
        sb.AppendLine("=== Render dump " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " playing=" + Application.isPlaying);
        var cam = Camera.main;
        if (cam != null) sb.AppendLine("Main camera: " + cam.name + " pos=" + cam.transform.position + " rot=" + cam.transform.eulerAngles);
        sb.AppendLine("Active scenes: " + string.Join(", ", Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).name)));
        sb.AppendLine("Global floats: _globalDarkFactor=" + Shader.GetGlobalFloat("_globalDarkFactor") + " _power=" + Shader.GetGlobalFloat("_power")
            + " _Wind=" + Shader.GetGlobalVector("_Wind") + " _GrassWind=" + Shader.GetGlobalVector("_GrassWind"));
        sb.AppendLine("Fog: " + RenderSettings.fog + " mode=" + RenderSettings.fogMode + " start=" + RenderSettings.fogStartDistance + " end=" + RenderSettings.fogEndDistance + " color=" + RenderSettings.fogColor);
        sb.AppendLine("Lightmaps: " + LightmapSettings.lightmaps.Length + (LightmapSettings.lightmaps.Length > 0 && LightmapSettings.lightmaps[0].lightmapColor != null ? " fmt=" + LightmapSettings.lightmaps[0].lightmapColor.format : ""));

        var renderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        var byMat = new Dictionary<Material, List<Renderer>>();
        foreach (var r in renderers)
        {
            if (!r.enabled) continue;
            foreach (var m in r.sharedMaterials)
            {
                if (m == null) continue;
                if (!byMat.TryGetValue(m, out var list)) byMat[m] = list = new List<Renderer>();
                list.Add(r);
            }
        }
        sb.AppendLine("Renderers: " + renderers.Length + ", unique materials: " + byMat.Count);

        var exported = new HashSet<Texture>();
        foreach (var group in byMat.GroupBy(kv => kv.Key.shader != null ? kv.Key.shader.name : "<null>").OrderBy(g => g.Key))
        {
            sb.AppendLine();
            sb.AppendLine("##### SHADER " + group.Key + "  (materials: " + group.Count() + ", renderers: " + group.Sum(kv => kv.Value.Count) + ")");
            foreach (var kv in group)
            {
                Material m = kv.Key;
                sb.AppendLine("--- MAT '" + m.name + "' queue=" + m.renderQueue + " shaderSupported=" + (m.shader != null && m.shader.isSupported)
                    + " keywords=[" + string.Join(" ", m.shaderKeywords) + "]");
                AppendSavedProperties(sb, m);
                bool export = ExportShaderKeys.Any(k => group.Key.Contains(k));
                foreach (string tp in m.GetTexturePropertyNames())
                {
                    Texture t = m.GetTexture(tp);
                    if (t == null) continue;
                    string info = "    tex " + tp + " = '" + t.name + "' " + t.width + "x" + t.height + " " + DescribeTexture(t)
                        + " ST=" + m.GetTextureScale(tp) + "/" + m.GetTextureOffset(tp);
                    if (export && t is Texture2D && !exported.Contains(t))
                    {
                        string file = ExportTexture(t, texDir);
                        if (file != null) { exported.Add(t); info += " -> tex/" + Path.GetFileName(file); }
                    }
                    sb.AppendLine(info);
                }
                foreach (var r in kv.Value.Take(4))
                {
                    sb.AppendLine("    used by: " + PathOf(r.transform) + " (" + r.GetType().Name + ")" + DescribeRenderer(r));
                }
                if (kv.Value.Count > 4) sb.AppendLine("    ... +" + (kv.Value.Count - 4) + " more");
            }
        }
        string outFile = Path.Combine(root, "render_dump.txt");
        File.WriteAllText(outFile, sb.ToString(), new UTF8Encoding(false));
        Debug.Log("[ClaudeRenderDump] written " + outFile + ", textures exported: " + exported.Count);
    }

    private static void AppendSavedProperties(StringBuilder sb, Material m)
    {
        try
        {
            var so = new SerializedObject(m);
            var saved = so.FindProperty("m_SavedProperties");
            var floats = saved.FindPropertyRelative("m_Floats");
            var colors = saved.FindPropertyRelative("m_Colors");
            var parts = new List<string>();
            for (int i = 0; i < floats.arraySize; i++)
            {
                var e = floats.GetArrayElementAtIndex(i);
                parts.Add(e.FindPropertyRelative("first").stringValue + "=" + e.FindPropertyRelative("second").floatValue.ToString("0.###"));
            }
            for (int i = 0; i < colors.arraySize; i++)
            {
                var e = colors.GetArrayElementAtIndex(i);
                parts.Add(e.FindPropertyRelative("first").stringValue + "=" + e.FindPropertyRelative("second").colorValue.ToString("F3"));
            }
            sb.AppendLine("    props: " + string.Join("  ", parts));
        }
        catch (Exception ex)
        {
            sb.AppendLine("    props: <error " + ex.Message + ">");
        }
    }

    private static string DescribeTexture(Texture t)
    {
        var t2 = t as Texture2D;
        string s = t.GetType().Name + " wrap=" + t.wrapMode + " filter=" + t.filterMode + " mips=" + t.mipmapCount;
        if (t2 != null) s += " fmt=" + t2.format + " readable=" + t2.isReadable;
        return s;
    }

    private static string DescribeRenderer(Renderer r)
    {
        var sb = new StringBuilder();
        sb.Append(" lmIndex=" + r.lightmapIndex + " lmST=" + r.lightmapScaleOffset + " staticBatch=" + r.isPartOfStaticBatch);
        sb.Append(" scale=" + r.transform.lossyScale + " pos=" + r.transform.position);
        Mesh mesh = null;
        var mf = r.GetComponent<MeshFilter>();
        if (mf != null) mesh = mf.sharedMesh;
        var smr = r as SkinnedMeshRenderer;
        if (smr != null) mesh = smr.sharedMesh;
        if (mesh != null)
        {
            var attrs = new List<string>();
            foreach (VertexAttribute a in Enum.GetValues(typeof(VertexAttribute)))
            {
                if (mesh.HasVertexAttribute(a)) attrs.Add(a.ToString());
            }
            sb.Append(" mesh='" + mesh.name + "' verts=" + mesh.vertexCount + " readable=" + mesh.isReadable + " attrs=[" + string.Join(",", attrs) + "] bounds=" + mesh.bounds);
            if (mesh.isReadable && mesh.vertexCount > 0)
            {
                var uv = new List<Vector2>();
                mesh.GetUVs(0, uv);
                if (uv.Count > 0)
                    sb.Append(" uv0Range=(" + uv.Min(v => v.x).ToString("0.###") + ".." + uv.Max(v => v.x).ToString("0.###") + ", " + uv.Min(v => v.y).ToString("0.###") + ".." + uv.Max(v => v.y).ToString("0.###") + ")");
                var cols = new List<Color>();
                mesh.GetColors(cols);
                if (cols.Count > 0)
                    sb.Append(" colorAvg=" + new Color(cols.Average(c => c.r), cols.Average(c => c.g), cols.Average(c => c.b), cols.Average(c => c.a)).ToString("F2"));
            }
        }
        return sb.ToString();
    }

    private static string ExportTexture(Texture t, string dir)
    {
        try
        {
            int w = Mathf.Min(t.width, 1024), h = Mathf.Min(t.height, 1024);
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
            var prev = RenderTexture.active;
            Graphics.Blit(t, rt);
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            string safe = string.Join("_", t.name.Split(Path.GetInvalidFileNameChars()));
            string file = Path.Combine(dir, safe + "_" + t.GetHashCode().ToString("x") + ".png");
            File.WriteAllBytes(file, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            return file;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static string PathOf(Transform t)
    {
        var parts = new List<string>();
        while (t != null && parts.Count < 6) { parts.Add(t.name); t = t.parent; }
        parts.Reverse();
        return string.Join("/", parts);
    }
}
