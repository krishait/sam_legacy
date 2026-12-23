using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;

public class InspectCameraDetail
{
    public static void Run()
    {
        List<string> lines = new List<string>();
        lines.Add("=== CAMERA DETAIL INSPECTION ===");

        Camera cam = Camera.main;
        if (cam == null)
        {
            foreach (var c in Camera.allCameras)
            {
                if (c.name == "camera") { cam = c; break; }
            }
        }

        if (cam == null)
        {
            lines.Add("Main camera NOT FOUND!");
            File.WriteAllLines("Temp/inspect_camera_detail.txt", lines.ToArray());
            return;
        }

        lines.Add(string.Format("Camera '{0}': pos={1}, rot={2}, fov={3}, near={4}, far={5}",
            cam.name, cam.transform.position, cam.transform.eulerAngles, cam.fieldOfView, cam.nearClipPlane, cam.farClipPlane));
        lines.Add(string.Format("clearFlags={0}, bg={1}, cullingMask={2}", cam.clearFlags, cam.backgroundColor, cam.cullingMask));

        // CommandBuffers
        CommandBuffer[] cbs = cam.GetCommandBuffers(CameraEvent.BeforeForwardOpaque);
        lines.Add("CommandBuffers (BeforeForwardOpaque): " + (cbs != null ? cbs.Length : 0));
        foreach (CameraEvent ce in System.Enum.GetValues(typeof(CameraEvent)))
        {
            CommandBuffer[] b = cam.GetCommandBuffers(ce);
            if (b != null && b.Length > 0)
            {
                lines.Add(string.Format("  CB Event {0}: {1} buffers", ce, b.Length));
                foreach (var cmd in b)
                {
                    lines.Add(string.Format("    CB Name: '{0}', size: {1}", cmd.name, cmd.sizeInBytes));
                }
            }
        }

        // All components on camera GameObject and parents/children
        lines.Add("\n--- Camera Components ---");
        Component[] comps = cam.GetComponents<Component>();
        foreach (var comp in comps)
        {
            if (comp == null) continue;
            lines.Add(string.Format("  Comp: {0} (type={1})", comp.GetType().Name, comp.GetType().FullName));
            if (comp is MonoBehaviour mb)
            {
                lines.Add(string.Format("    enabled={0}, gameObject.activeSelf={1}", mb.enabled, mb.gameObject.activeSelf));
            }
        }

        // Now test rendering with DIFFERENT cullingMasks to see what layer is pink!
        lines.Add("\n--- Layer-by-layer Pink Testing ---");
        int originalMask = cam.cullingMask;
        for (int layer = 0; layer < 32; layer++)
        {
            if ((originalMask & (1 << layer)) != 0)
            {
                cam.cullingMask = (1 << layer);
                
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

                Color c = tex.GetPixel(32, 32);
                Object.DestroyImmediate(tex);

                bool isPink = (c.r > 0.9f && c.g < 0.1f && c.b > 0.9f);
                string layerName = LayerMask.LayerToName(layer);
                if (string.IsNullOrEmpty(layerName)) layerName = "Layer " + layer;
                lines.Add(string.Format("  Layer {0} ('{1}'): center=({2:F2},{3:F2},{4:F2}) -> IS_PINK={5}",
                    layer, layerName, c.r, c.g, c.b, isPink));
            }
        }

        // Test with cullingMask = 0 (nothing rendered)
        {
            cam.cullingMask = 0;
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

            Color c = tex.GetPixel(32, 32);
            Object.DestroyImmediate(tex);

            bool isPink = (c.r > 0.9f && c.g < 0.1f && c.b > 0.9f);
            lines.Add(string.Format("  Layer NONE (cullingMask=0): center=({0:F2},{1:F2},{2:F2}) -> IS_PINK={3}",
                c.r, c.g, c.b, isPink));
        }

        // Restore original mask
        cam.cullingMask = originalMask;

        File.WriteAllLines("Temp/inspect_camera_detail.txt", lines.ToArray());
        Debug.Log("Wrote Temp/inspect_camera_detail.txt");
    }
}
