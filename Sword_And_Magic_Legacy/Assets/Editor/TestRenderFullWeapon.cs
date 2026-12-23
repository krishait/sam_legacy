using UnityEngine;
using UnityEditor;
using System.IO;

public class TestRenderFullWeapon
{
    public static void Run()
    {
        string prefabPath = "Assets/bundleresources/effect/weapon_shengji/prefabs/MoDaoShiWuQi_16.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        GameObject inst = Object.Instantiate(prefab);

        // Fix all shaders
        UEEngine.UEGameObjectUtil.FixObjectShaders(inst);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== RENDER FULL WEAPON ===");
        var rends = inst.GetComponentsInChildren<Renderer>(true);
        foreach (var r in rends)
        {
            sb.AppendLine(string.Format("Rend: '{0}' ({1}) enabled={2}", r.name, r.GetType().Name, r.enabled));
            if (r.sharedMaterials != null)
            {
                foreach (var m in r.sharedMaterials)
                {
                    if (m != null)
                        sb.AppendLine(string.Format("   Mat: '{0}', shader='{1}', supp={2}", m.name, m.shader != null ? m.shader.name : "null", m.shader != null && m.shader.isSupported));
                }
            }
        }

        // Camera from multiple angles
        GameObject camGo = new GameObject("FullWeaponCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.1f, 0.1f, 0.2f, 1f);

        RenderTexture rt = new RenderTexture(512, 512, 24);
        cam.targetTexture = rt;

        // Angle 1: looking at root
        cam.transform.position = inst.transform.position + new Vector3(0, 0, -2.5f);
        cam.transform.LookAt(inst.transform.position);
        cam.Render();

        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(512, 512, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 512, 512), 0, 0);
        tex.Apply();
        RenderTexture.active = null;

        File.WriteAllBytes("Temp/test_full_weapon.png", tex.EncodeToPNG());

        // Check if any pixels are magenta
        int pinkPixels = 0;
        for (int y = 0; y < 512; y += 4)
        {
            for (int x = 0; x < 512; x += 4)
            {
                Color c = tex.GetPixel(x, y);
                if (c.r > 0.9f && c.g < 0.1f && c.b > 0.9f) pinkPixels++;
            }
        }
        sb.AppendLine("Pink pixels count (sampled): " + pinkPixels);

        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(camGo);
        Object.DestroyImmediate(inst);

        File.WriteAllText("Temp/test_full_weapon.txt", sb.ToString());
        Debug.Log("Full weapon rendered. Pink pixels: " + pinkPixels);
    }
}
