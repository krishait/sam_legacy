using UnityEngine;
using UnityEditor;
using System.IO;

public class TestBundleWeaponPian
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== TEST BUNDLE WEAPON PIAN ===");

        string userProfile = System.Environment.GetEnvironmentVariable("USERPROFILE");
        string updateDir = Path.Combine(userProfile, @"AppData\LocalLow\UEGame\Sword and Magic\Update");
        string bundlePath = Path.Combine(updateDir, "assets&resources&effect&weapon_shengji.bundle");

        if (!File.Exists(bundlePath))
        {
            sb.AppendLine("Bundle not found: " + bundlePath);
            File.WriteAllText("Temp/test_bundle_pian.txt", sb.ToString());
            return;
        }

        AssetBundle b = AssetBundle.LoadFromFile(bundlePath);
        if (b == null)
        {
            sb.AppendLine("Failed to load bundle: " + bundlePath);
            File.WriteAllText("Temp/test_bundle_pian.txt", sb.ToString());
            return;
        }

        GameObject prefab = b.LoadAsset<GameObject>("MoDaoShiWuQi_16.prefab");
        if (prefab == null)
        {
            foreach (var name in b.GetAllAssetNames())
            {
                if (name.Contains("modaoshiwuqi_16"))
                {
                    prefab = b.LoadAsset<GameObject>(name);
                    break;
                }
            }
        }

        if (prefab == null)
        {
            sb.AppendLine("MoDaoShiWuQi_16 not found in bundle!");
            b.Unload(true);
            File.WriteAllText("Temp/test_bundle_pian.txt", sb.ToString());
            return;
        }

        GameObject inst = Object.Instantiate(prefab);
        Transform t = inst.transform.Find("GameObject/weapon_pian");
        if (t == null)
        {
            foreach (var child in inst.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "weapon_pian") { t = child; break; }
            }
        }

        MeshRenderer mr = t != null ? t.GetComponent<MeshRenderer>() : null;
        Material mat = mr != null ? mr.sharedMaterial : null;

        sb.AppendLine("From bundle - Material: " + (mat != null ? mat.name : "null"));
        sb.AppendLine("From bundle - Shader: " + (mat != null && mat.shader != null ? mat.shader.name : "null"));
        sb.AppendLine("From bundle - Shader isSupported: " + (mat != null && mat.shader != null ? mat.shader.isSupported.ToString() : "false"));

        // Now test FixObjectShaders
        UEEngine.UEGameObjectUtil.FixObjectShaders(inst);
        Material matAfter = mr != null ? mr.sharedMaterial : null;
        sb.AppendLine("After FixObjectShaders - Material: " + (matAfter != null ? matAfter.name : "null"));
        sb.AppendLine("After FixObjectShaders - Shader: " + (matAfter != null && matAfter.shader != null ? matAfter.shader.name : "null"));
        sb.AppendLine("After FixObjectShaders - Shader isSupported: " + (matAfter != null && matAfter.shader != null ? matAfter.shader.isSupported.ToString() : "false"));

        // Render with camera
        GameObject camGo = new GameObject("TestCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.transform.position = t.position - t.forward * 2f;
        cam.transform.LookAt(t.position);

        RenderTexture rt = new RenderTexture(128, 128, 24);
        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(128, 128, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 128, 128), 0, 0);
        tex.Apply();
        RenderTexture.active = null;

        Color center = tex.GetPixel(64, 64);
        sb.AppendLine(string.Format("Rendered bundle pixel color: center=({0:F3},{1:F3},{2:F3})", center.r, center.g, center.b));
        bool isPink = (center.r > 0.9f && center.g < 0.1f && center.b > 0.9f);
        sb.AppendLine("IS_PINK: " + isPink);

        byte[] png = tex.EncodeToPNG();
        File.WriteAllBytes("Temp/test_bundle_pian.png", png);

        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(camGo);
        Object.DestroyImmediate(inst);
        b.Unload(true);

        File.WriteAllText("Temp/test_bundle_pian.txt", sb.ToString());
        Debug.Log("Wrote Temp/test_bundle_pian.txt");
    }
}
