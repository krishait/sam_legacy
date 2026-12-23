using UnityEngine;
using UnityEditor;
using System.IO;

public class TestRenderWeaponPian
{
    public static void Run()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== TEST RENDER WEAPON PIAN ===");

        string prefabPath = "Assets/bundleresources/effect/weapon_shengji/prefabs/MoDaoShiWuQi_16.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null)
        {
            sb.AppendLine("Prefab not found at: " + prefabPath);
            File.WriteAllText("Temp/test_weapon_pian.txt", sb.ToString());
            return;
        }

        GameObject inst = Object.Instantiate(prefab);
        inst.name = "Test_MoDaoShiWuQi_16";

        // Find weapon_pian
        Transform t = inst.transform.Find("GameObject/weapon_pian");
        if (t == null)
        {
            foreach (var child in inst.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "weapon_pian") { t = child; break; }
            }
        }

        if (t == null)
        {
            sb.AppendLine("weapon_pian not found in instance!");
            Object.DestroyImmediate(inst);
            File.WriteAllText("Temp/test_weapon_pian.txt", sb.ToString());
            return;
        }

        MeshRenderer mr = t.GetComponent<MeshRenderer>();
        MeshFilter mf = t.GetComponent<MeshFilter>();
        Material mat = mr != null ? mr.sharedMaterial : null;

        sb.AppendLine("Found weapon_pian: " + t.name);
        sb.AppendLine("Material: " + (mat != null ? mat.name : "null"));
        sb.AppendLine("Shader: " + (mat != null && mat.shader != null ? mat.shader.name : "null"));
        sb.AppendLine("Shader isSupported: " + (mat != null && mat.shader != null ? mat.shader.isSupported.ToString() : "false"));
        sb.AppendLine("Mesh: " + (mf != null && mf.sharedMesh != null ? mf.sharedMesh.name : "null"));
        if (mf != null && mf.sharedMesh != null)
        {
            sb.AppendLine("  verts: " + mf.sharedMesh.vertexCount);
            sb.AppendLine("  has colors: " + (mf.sharedMesh.colors != null && mf.sharedMesh.colors.Length > 0));
        }

        // Create a test camera to render weapon_pian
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
        Color c1 = tex.GetPixel(50, 50);
        Color c2 = tex.GetPixel(70, 70);
        sb.AppendLine(string.Format("Rendered test pixel colors: center=({0:F3},{1:F3},{2:F3}), c1=({3:F3},{4:F3},{5:F3})",
            center.r, center.g, center.b, c1.r, c1.g, c1.b));

        bool isPink = (center.r > 0.9f && center.g < 0.1f && center.b > 0.9f) ||
                      (c1.r > 0.9f && c1.g < 0.1f && c1.b > 0.9f) ||
                      (c2.r > 0.9f && c2.g < 0.1f && c2.b > 0.9f);
        sb.AppendLine("IS_PINK: " + isPink);

        // Also save image
        byte[] png = tex.EncodeToPNG();
        File.WriteAllBytes("Temp/test_weapon_pian.png", png);

        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(camGo);
        Object.DestroyImmediate(inst);

        File.WriteAllText("Temp/test_weapon_pian.txt", sb.ToString());
        Debug.Log("Wrote Temp/test_weapon_pian.txt");
    }
}
