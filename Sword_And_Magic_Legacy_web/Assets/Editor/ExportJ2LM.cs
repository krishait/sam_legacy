using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Text;

public class ExportJ2LM
{
    // [MenuItem removed by user request]

    public static void Export()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var lms = LightmapSettings.lightmaps;
        Debug.Log("Exporting lightmaps, count: " + lms.Length);
        for (int i = 0; i < lms.Length; i++)
        {
            Texture2D tex = lms[i].lightmapColor;
            if (tex != null)
            {
                RenderTexture rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32);
                Graphics.Blit(tex, rt);
                RenderTexture prev = RenderTexture.active;
                RenderTexture.active = rt;
                Texture2D rTex = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
                rTex.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
                rTex.Apply();
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
                File.WriteAllBytes(string.Format("Temp/J2_Lightmap_{0}_{1}.png", i, tex.name), rTex.EncodeToPNG());
                Debug.Log(string.Format("Saved Temp/J2_Lightmap_{0}_{1}.png ({2}x{3})", i, tex.name, tex.width, tex.height));
            }
        }

        // Now test renders from screenshot camera position
        GameObject camGo = GameObject.Find("DiagCam");
        if (camGo == null) camGo = new GameObject("DiagCam");
        Camera cam = camGo.GetComponent<Camera>();
        if (cam == null) cam = camGo.AddComponent<Camera>();
        
        cam.transform.position = new Vector3(8f, 6f, 210f);
        cam.transform.rotation = Quaternion.Euler(10f, -60f, 0f);
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;

        var tdi = UnityEngine.Object.FindAnyObjectByType<TerrainDataInfo>();

        // Variant A: With lightmapIndex = LightMapIndex (1)
        SetTerrainLightmaps(tdi, 1);
        RenderToPng(cam, "Temp/J2_Variant_LM1.png");

        // Variant B: With lightmapIndex = -1 (65535, unlit/no lightmap)
        SetTerrainLightmaps(tdi, 65535);
        RenderToPng(cam, "Temp/J2_Variant_NoLM.png");

        // Variant C: With lightmapIndex = 0
        SetTerrainLightmaps(tdi, 0);
        RenderToPng(cam, "Temp/J2_Variant_LM0.png");

        // Variant D: With lightmapIndex = 2
        SetTerrainLightmaps(tdi, 2);
        RenderToPng(cam, "Temp/J2_Variant_LM2.png");

        // Also check if any Directional Light casts shadows
        var lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include);
        StringBuilder sb = new StringBuilder();
        foreach (var l in lights)
        {
            sb.AppendLine(string.Format("Light '{0}' type={1} enabled={2} shadows={3} col={4} rot={5}",
                l.name, l.type, l.enabled, l.shadows, l.color, l.transform.rotation.eulerAngles));
        }
        File.WriteAllText("Temp/J2_Lights_Info.txt", sb.ToString());
    }

    private static void SetTerrainLightmaps(TerrainDataInfo tdi, int lmIdx)
    {
        if (tdi == null) return;
        for (int i = 0; i < tdi.transform.childCount; i++)
        {
            var r = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
            if (r != null) r.lightmapIndex = lmIdx;
        }
    }

    private static void RenderToPng(Camera cam, string path)
    {
        RenderTexture rt = RenderTexture.GetTemporary(1024, 768, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        cam.targetTexture = null;
        RenderTexture.ReleaseTemporary(rt);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Debug.Log("Saved " + path);
    }
}
