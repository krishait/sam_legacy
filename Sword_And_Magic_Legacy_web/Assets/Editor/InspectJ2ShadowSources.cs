using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Text;

public class InspectJ2ShadowSources
{
    // [MenuItem removed by user request]

    public static void Inspect()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== J2 SHADOW DIAGNOSTIC ===");
        sb.AppendLine("Current QualityLevel: " + QualitySettings.GetQualityLevel());
        sb.AppendLine("QualitySettings.shadows: " + QualitySettings.shadows);
        sb.AppendLine("QualitySettings.shadowDistance: " + QualitySettings.shadowDistance);
        sb.AppendLine("QualitySettings.shadowCascades: " + QualitySettings.shadowCascades);
        sb.AppendLine("QualitySettings.shadowResolution: " + QualitySettings.shadowResolution);
        sb.AppendLine("RenderSettings.subtractiveShadowColor: " + RenderSettings.subtractiveShadowColor);
        sb.AppendLine("RenderSettings.ambientMode: " + RenderSettings.ambientMode);
        sb.AppendLine("RenderSettings.ambientLight: " + RenderSettings.ambientLight);
        sb.AppendLine("RenderSettings.ambientSkyColor: " + RenderSettings.ambientSkyColor);

        // Find all lights
        var lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include);
        sb.AppendLine("\n--- Lights (" + lights.Length + ") ---");
        foreach (var l in lights)
        {
            sb.AppendLine(string.Format("Light '{0}' (GO: {1}, active: {2}) type: {3}, color: {4}, intensity: {5}, shadows: {6}, bakeType: {7}",
                l.name, l.gameObject.name, l.gameObject.activeInHierarchy && l.enabled, l.type, l.color, l.intensity, l.shadows, l.lightmapBakeType));
        }

        // Render from camera position (8, 6, 210) with different shadow states
        GameObject camGo = GameObject.Find("DiagCam");
        if (camGo == null) camGo = new GameObject("DiagCam");
        Camera cam = camGo.GetComponent<Camera>();
        if (cam == null) cam = camGo.AddComponent<Camera>();
        cam.transform.position = new Vector3(8f, 6f, 210f);
        cam.transform.rotation = Quaternion.Euler(10f, -60f, 0f);
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;

        // Apply terrain lightmaps
        var tdi = UnityEngine.Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi != null)
        {
            for (int i = 0; i < tdi.transform.childCount; i++)
            {
                var r = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
                if (r != null) r.lightmapIndex = tdi.LightMapIndex;
            }
        }

        // Test 1: Realtime Shadows ON (shadows=All, distance=500, directional light shadows=Hard)
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.shadowDistance = 500;
        foreach (var l in lights)
        {
            if (l.type == LightType.Directional && l.name == "Directional light")
            {
                l.shadows = LightShadows.Hard;
            }
        }
        RenderCam(cam, "Temp/J2_ShadowTest_RealtimeON_500m.png");

        // Test 2: Realtime Shadows ON with shadowDistance=50
        QualitySettings.shadowDistance = 50;
        RenderCam(cam, "Temp/J2_ShadowTest_RealtimeON_50m.png");

        // Test 3: Realtime Shadows completely OFF (shadows=Disable)
        QualitySettings.shadows = ShadowQuality.Disable;
        QualitySettings.shadowDistance = 0;
        foreach (var l in lights)
        {
            l.shadows = LightShadows.None;
        }
        RenderCam(cam, "Temp/J2_ShadowTest_RealtimeOFF.png");

        // Test 4: Find which objects near camera have shadowCastingMode != Off
        sb.AppendLine("\n--- Renderers near camera (dist < 100) casting shadows ---");
        var renderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
        foreach (var r in renderers)
        {
            float dist = Vector3.Distance(r.bounds.center, cam.transform.position);
            if (dist < 100f && r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off)
            {
                sb.AppendLine(string.Format("Renderer '{0}' (GO: {1}, dist: {2:F1}): shadowCasting={3}, receiveShadows={4}, lightmapIdx={5}",
                    r.name, r.gameObject.name, dist, r.shadowCastingMode, r.receiveShadows, r.lightmapIndex));
            }
        }

        File.WriteAllText("Temp/J2_ShadowDiagnostic.txt", sb.ToString());
        Debug.Log("J2 Shadow Diagnostic complete!");
    }

    private static void RenderCam(Camera cam, string path)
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
