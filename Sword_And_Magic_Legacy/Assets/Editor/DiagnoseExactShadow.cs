// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;
using System.Collections.Generic;

public class DiagnoseExactShadow
{
    public static void Run()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== DIAGNOSE EXACT SHADOW ===");

        var sv = SceneView.lastActiveSceneView;
        Vector3 camPos = sv.pivot - sv.rotation * Vector3.forward * sv.size;
        Quaternion camRot = sv.rotation;

        GameObject go = GameObject.Find("ExactCam");
        if (go == null) go = new GameObject("ExactCam");
        Camera cam = go.GetComponent<Camera>();
        if (cam == null) cam = go.AddComponent<Camera>();
        cam.transform.position = camPos;
        cam.transform.rotation = camRot;
        cam.fieldOfView = 60f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;
        cam.clearFlags = CameraClearFlags.Skybox;

        // Baseline render
        RenderCam(cam, "Temp/Test_Baseline.png");

        // TEST 1: Disable ALL lights
        var allLights = Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        List<bool> origLightEnabled = new List<bool>();
        List<LightShadows> origShadows = new List<LightShadows>();
        foreach (var l in allLights)
        {
            origLightEnabled.Add(l.enabled);
            origShadows.Add(l.shadows);
            l.enabled = false;
            l.shadows = LightShadows.None;
        }
        RenderCam(cam, "Temp/Test_1_NoLights.png");

        // Restore lights
        for (int i = 0; i < allLights.Length; i++)
        {
            allLights[i].enabled = origLightEnabled[i];
            allLights[i].shadows = origShadows[i];
        }

        // TEST 2: Disable Realtime Shadows in QualitySettings
        var origShadowQ = QualitySettings.shadows;
        var origShadowDist = QualitySettings.shadowDistance;
        QualitySettings.shadows = ShadowQuality.Disable;
        QualitySettings.shadowDistance = 0;
        RenderCam(cam, "Temp/Test_2_QualityShadowsDisabled.png");
        QualitySettings.shadows = origShadowQ;
        QualitySettings.shadowDistance = origShadowDist;

        // TEST 3: Hide ALL non-terrain objects
        var allRenderers = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        List<Renderer> disabledRenderers = new List<Renderer>();
        foreach (var r in allRenderers)
        {
            if (r.GetComponentInParent<TerrainDataInfo>() == null && r.gameObject.name != "ExactCam")
            {
                r.enabled = false;
                disabledRenderers.Add(r);
            }
        }
        RenderCam(cam, "Temp/Test_3_OnlyTerrain.png");

        // Restore renderers
        foreach (var r in disabledRenderers)
        {
            r.enabled = true;
        }

        // TEST 4: Clear LightmapSettings.lightmaps
        var origLMs = LightmapSettings.lightmaps;
        LightmapSettings.lightmaps = new LightmapData[0];
        RenderCam(cam, "Temp/Test_4_NoLightmapSettings.png");
        LightmapSettings.lightmaps = origLMs;

        // TEST 5: Set all terrain chunk lightmapIndex = -1
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi != null)
        {
            for (int i = 0; i < tdi.transform.childCount; i++)
            {
                var r = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
                if (r != null) r.lightmapIndex = -1;
            }
        }
        RenderCam(cam, "Temp/Test_5_TerrainLightmapMinus1.png");

        // TEST 6: Check what shader is used on terrain_material_4
        if (tdi != null && tdi.transform.childCount > 0)
        {
            var r = tdi.transform.GetChild(0).GetComponent<MeshRenderer>();
            if (r != null && r.sharedMaterial != null)
            {
                sb.AppendLine("Terrain sharedMaterial: " + r.sharedMaterial.name);
                sb.AppendLine("Terrain shader: " + r.sharedMaterial.shader.name);
                sb.AppendLine("Terrain shader path: " + AssetDatabase.GetAssetPath(r.sharedMaterial.shader));
                sb.AppendLine("Terrain material path: " + AssetDatabase.GetAssetPath(r.sharedMaterial));
            }
        }

        // TEST 7: Find which visible objects are in frustum
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);
        sb.AppendLine("\nRenderers inside camera frustum:");
        foreach (var r in allRenderers)
        {
            if (GeometryUtility.TestPlanesAABB(planes, r.bounds))
            {
                sb.AppendLine(string.Format("  FrustumRenderer: '{0}' (GO: {1}, isTerrain={2}), bounds={3}",
                    r.name, r.gameObject.name, r.GetComponentInParent<TerrainDataInfo>() != null, r.bounds));
            }
        }

        File.WriteAllText("Temp/DiagnoseExactShadow.txt", sb.ToString());
        Debug.Log("[DiagnoseExactShadow] All 5 tests completed!");
    }

    private static void RenderCam(Camera cam, string path)
    {
        RenderTexture rt = RenderTexture.GetTemporary(1280, 720, 24);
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
    }
}
