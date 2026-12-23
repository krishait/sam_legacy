using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class TestShadowDistance {
    // [MenuItem removed by user request]

    public static void Run() {
        // --- TEST J3 ---
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J3/J3.unity", OpenSceneMode.Single);
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.shadowDistance = 60f;
        QualitySettings.shadowCascades = 2;

        GameObject camGo = GameObject.Find("DiagCam");
        if (camGo == null) camGo = new GameObject("DiagCam");
        Camera cam = camGo.GetComponent<Camera>();
        if (cam == null) cam = camGo.AddComponent<Camera>();
        cam.transform.position = new Vector3(-50f, 4f, 70f);
        cam.transform.rotation = Quaternion.Euler(5f, 10f, 0f);
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;

        RenderToPng(cam, "Temp/J3_Render_Shadows60m.png");

        // --- TEST J2 ---
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.shadowDistance = 60f;
        QualitySettings.shadowCascades = 2;

        var tdi = UnityEngine.Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi != null) {
            for (int i = 0; i < tdi.transform.childCount; i++) {
                var r = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
                if (r != null) r.lightmapIndex = tdi.LightMapIndex;
            }
        }

        camGo = GameObject.Find("DiagCam");
        if (camGo == null) camGo = new GameObject("DiagCam");
        cam = camGo.GetComponent<Camera>();
        if (cam == null) cam = camGo.AddComponent<Camera>();
        cam.transform.position = new Vector3(8f, 6f, 210f);
        cam.transform.rotation = Quaternion.Euler(10f, -60f, 0f);
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;

        RenderToPng(cam, "Temp/J2_Render_Shadows60m.png");

        // Also test J2 with shadowDistance = 0 (completely baked, no dynamic shadow artifacts)
        QualitySettings.shadows = ShadowQuality.Disable;
        QualitySettings.shadowDistance = 0;
        RenderToPng(cam, "Temp/J2_Render_ShadowsDisabled.png");
    }

    private static void RenderToPng(Camera cam, string path) {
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
