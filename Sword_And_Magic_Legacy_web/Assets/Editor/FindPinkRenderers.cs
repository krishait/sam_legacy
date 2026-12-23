// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using System.IO;
using System.Collections.Generic;
using UnityEngine;

public class FindPinkRenderers
{
    public static void Run()
    {
        List<string> lines = new List<string>();
        lines.Add("=== TESTING INDIVIDUAL RENDERERS ON LAYER 0 AND 8 ===");

        Camera cam = Camera.main;
        if (cam == null)
        {
            foreach (var c in Camera.allCameras)
            {
                if (c.name == "camera") { cam = c; break; }
            }
        }

        Renderer[] allRends = Object.FindObjectsOfType<Renderer>();
        lines.Add("Total scene renderers: " + allRends.Length);

        // Turn all renderers off first
        Dictionary<Renderer, bool> origState = new Dictionary<Renderer, bool>();
        foreach (var r in allRends)
        {
            origState[r] = r.enabled;
            r.enabled = false;
        }

        RenderTexture rt = new RenderTexture(64, 64, 24);

        // Test each renderer individually
        foreach (var r in allRends)
        {
            if (r.gameObject.layer == 16) continue; // skip 2D UI

            r.enabled = true;

            RenderTexture prevRt = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = prevRt;

            r.enabled = false;

            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(64, 64, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 64, 64), 0, 0);
            tex.Apply();
            RenderTexture.active = null;

            Color center = tex.GetPixel(32, 32);
            Color corner = tex.GetPixel(4, 4);
            Object.DestroyImmediate(tex);

            bool isPink = (center.r > 0.9f && center.g < 0.1f && center.b > 0.9f) ||
                          (corner.r > 0.9f && corner.g < 0.1f && corner.b > 0.9f);

            string matInfo = "";
            if (r.sharedMaterials != null)
            {
                foreach (var m in r.sharedMaterials)
                {
                    if (m != null)
                    {
                        matInfo += string.Format("[{0} | shader={1} (supp={2}) | renderQueue={3}] ",
                            m.name, m.shader != null ? m.shader.name : "null", m.shader != null && m.shader.isSupported, m.renderQueue);
                    }
                }
            }

            lines.Add(string.Format("Rend '{0}' (layer={1}): IS_PINK={2}, center=({3:F2},{4:F2},{5:F2}), Mats={6}",
                r.gameObject.name, r.gameObject.layer, isPink, center.r, center.g, center.b, matInfo));
        }

        Object.DestroyImmediate(rt);

        // Restore original states
        foreach (var kvp in origState)
        {
            if (kvp.Key != null) kvp.Key.enabled = kvp.Value;
        }

        File.WriteAllLines("Temp/pink_renderers.txt", lines.ToArray());
        Debug.Log("Wrote Temp/pink_renderers.txt");
    }
}
