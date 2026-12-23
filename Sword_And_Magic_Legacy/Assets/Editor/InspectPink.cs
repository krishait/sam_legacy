// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class InspectPink
{
    public static void Run()
    {
        List<string> lines = new List<string>();
        lines.Add("=== DIAGNOSING PINK SOURCE ===");

        Camera[] cams = Camera.allCameras;
        lines.Add("Total cameras: " + cams.Length);

        // Test each camera by rendering into a 64x64 RenderTexture
        foreach (Camera cam in cams)
        {
            if (!cam.enabled || !cam.gameObject.activeInHierarchy)
            {
                lines.Add(string.Format("Camera '{0}' is inactive/disabled", cam.name));
                continue;
            }

            RenderTexture rt = new RenderTexture(64, 64, 24);
            RenderTexture prevRt = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = prevRt;

            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(64, 64, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 64, 64), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            Object.DestroyImmediate(rt);

            Color centerCol = tex.GetPixel(32, 32);
            Color cornerCol = tex.GetPixel(4, 4);
            Object.DestroyImmediate(tex);

            bool isPink = (centerCol.r > 0.9f && centerCol.g < 0.1f && centerCol.b > 0.9f) ||
                          (cornerCol.r > 0.9f && cornerCol.g < 0.1f && cornerCol.b > 0.9f);

            lines.Add(string.Format("Camera '{0}': center=({1:F2},{2:F2},{3:F2}) corner=({4:F2},{5:F2},{6:F2}) -> IS_PINK={7} (depth={8}, clearFlags={9}, mask={10})",
                cam.name, centerCol.r, centerCol.g, centerCol.b, cornerCol.r, cornerCol.g, cornerCol.b, isPink, cam.depth, cam.clearFlags, cam.cullingMask));
        }

        // Check all UI panels and widgets
        lines.Add("\n--- Inspecting UI Panels & Drawcalls ---");
        UIPanel[] panels = Object.FindObjectsOfType<UIPanel>();
        lines.Add("UIPanel count: " + panels.Length);
        foreach (var p in panels)
        {
            lines.Add(string.Format("Panel '{0}' (active={1}, drawCalls={2}, clipCount={3})",
                p.name, p.gameObject.activeInHierarchy, p.drawCalls != null ? p.drawCalls.Count : 0, p.clipCount));
            if (p.drawCalls != null)
            {
                foreach (var dc in p.drawCalls)
                {
                    if (dc == null) continue;
                    Material dm = dc.dynamicMaterial;
                    string sName = dm != null && dm.shader != null ? dm.shader.name : "null";
                    bool supp = dm != null && dm.shader != null && dm.shader.isSupported;
                    lines.Add(string.Format("    DrawCall '{0}': mat='{1}', shader='{2}' (supp={3}), widgetCount={4}, mainTex='{5}'",
                        dc.name, dm != null ? dm.name : "null", sName, supp, dc.widgetCount, dc.mainTexture != null ? dc.mainTexture.name : "null"));
                }
            }
        }

        // Check all Renderers
        lines.Add("\n--- Inspecting All Scene Renderers ---");
        Renderer[] rends = Object.FindObjectsOfType<Renderer>();
        lines.Add("Renderer count: " + rends.Length);
        foreach (var r in rends)
        {
            if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
            Material[] mats = r.sharedMaterials;
            if (mats == null) continue;
            foreach (var m in mats)
            {
                if (m == null)
                {
                    lines.Add(string.Format("  Renderer '{0}': NULL Material!", r.name));
                    continue;
                }
                string sName = m.shader != null ? m.shader.name : "null";
                bool supp = m.shader != null && m.shader.isSupported;
                if (!supp || sName == "Hidden/InternalErrorShader")
                {
                    lines.Add(string.Format("  !!! BROKEN SHADER on Renderer '{0}' (layer={1}): Mat='{2}', Shader='{3}' (supp={4})",
                        r.name, LayerMask.LayerToName(r.gameObject.layer), m.name, sName, supp));
                }
            }
        }

        File.WriteAllLines("Temp/inspect_pink_result.txt", lines.ToArray());
        Debug.Log("Wrote Temp/inspect_pink_result.txt");
    }
}
