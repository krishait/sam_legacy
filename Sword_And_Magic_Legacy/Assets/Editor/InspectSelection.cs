// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using System;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public static class InspectSelection
{
    static InspectSelection()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        string trigger = "Temp/inspect_selection.trigger";
        if (File.Exists(trigger))
        {
            try { File.Delete(trigger); } catch {}
            Run();
        }
    }

    public static void Run()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== INSPECT SELECTED OBJECT ===");

        GameObject go = Selection.activeGameObject;
        Renderer rend = null;
        if (go == null)
        {
            sb.AppendLine("Selection.activeGameObject is NULL!");
        }
        else
        {
            sb.AppendLine("Selected GameObject: " + go.name);
            sb.AppendLine("Path: " + GetHierarchyPath(go.transform));
            sb.AppendLine("Position: " + go.transform.position);

            rend = go.GetComponent<Renderer>();
            if (rend == null) rend = go.GetComponentInChildren<Renderer>();

            if (rend == null)
            {
                sb.AppendLine("No Renderer found on object or children!");
            }
            else
            {
                sb.AppendLine("Renderer type: " + rend.GetType().Name);
                sb.AppendLine("LightmapIndex: " + rend.lightmapIndex);
                sb.AppendLine("LightmapScaleOffset: " + rend.lightmapScaleOffset);
                sb.AppendLine("Materials count: " + rend.sharedMaterials.Length);
                for (int i = 0; i < rend.sharedMaterials.Length; i++)
                {
                    Material mat = rend.sharedMaterials[i];
                    if (mat == null)
                    {
                        sb.AppendLine($"  [{i}] Material is NULL");
                        continue;
                    }

                    sb.AppendLine($"  [{i}] Material: {mat.name} (Asset: {AssetDatabase.GetAssetPath(mat)})");
                    Shader s = mat.shader;
                    sb.AppendLine($"       Shader: {(s != null ? s.name : "NULL")}");

                    if (s != null)
                    {
                        int propCount = ShaderUtil.GetPropertyCount(s);
                        sb.AppendLine($"       Shader Properties ({propCount}):");
                        for (int p = 0; p < propCount; p++)
                        {
                            string propName = ShaderUtil.GetPropertyName(s, p);
                            var propType = ShaderUtil.GetPropertyType(s, p);
                            string val = "";
                            try
                            {
                                switch (propType)
                                {
                                    case ShaderUtil.ShaderPropertyType.Color:
                                        val = mat.GetColor(propName).ToString();
                                        break;
                                    case ShaderUtil.ShaderPropertyType.Vector:
                                        val = mat.GetVector(propName).ToString();
                                        break;
                                    case ShaderUtil.ShaderPropertyType.Float:
                                    case ShaderUtil.ShaderPropertyType.Range:
                                        val = mat.GetFloat(propName).ToString();
                                        break;
                                    case ShaderUtil.ShaderPropertyType.TexEnv:
                                        Texture t = mat.GetTexture(propName);
                                        val = t != null ? $"{t.name} ({AssetDatabase.GetAssetPath(t)})" : "null";
                                        break;
                                }
                            }
                            catch (Exception ex) { val = "Error: " + ex.Message; }
                            sb.AppendLine($"         - {propName} ({propType}): {val}");
                        }
                    }
                }
            }
        }

        string result = sb.ToString();
        File.WriteAllText("Temp/selection_info.txt", result);
        Debug.Log(result);

        if (go != null && rend != null)
        {
            RenderCloseUp(rend, "Temp/gold_preview.png");
        }
    }

    private static void RenderCloseUp(Renderer rend, string outputPath)
    {
        Bounds b = rend.bounds;
        GameObject camGo = new GameObject("CloseUpCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.12f, 0.18f, 1f);
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 100f;

        float maxDim = Mathf.Max(b.size.x, b.size.y, b.size.z);
        if (maxDim < 0.5f) maxDim = 2.0f;
        float dist = maxDim * 1.5f;
        cam.transform.position = b.center + new Vector3(dist * 0.7f, dist * 0.7f, -dist * 0.7f);
        cam.transform.LookAt(b.center);

        RenderTexture rt = new RenderTexture(512, 512, 24);
        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(512, 512, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 512, 512), 0, 0);
        tex.Apply();

        File.WriteAllBytes(outputPath, tex.EncodeToPNG());

        cam.targetTexture = null;
        RenderTexture.active = null;
        UnityEngine.Object.DestroyImmediate(rt);
        UnityEngine.Object.DestroyImmediate(tex);
        UnityEngine.Object.DestroyImmediate(camGo);
        Debug.Log("[InspectSelection] Rendered close-up to " + outputPath);
    }

    private static string GetHierarchyPath(Transform t)
    {
        if (t == null) return "";
        string path = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }
        return path;
    }
}
