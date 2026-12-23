// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class SceneDiagnostic
{
    public static void InspectScene(string scenePath, string outFileName)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== SCENE DIAGNOSTIC: " + scenePath + " ===");
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        // RenderSettings
        sb.AppendLine("--- RenderSettings ---");
        sb.AppendLine("ambientMode: " + RenderSettings.ambientMode);
        sb.AppendLine("ambientLight: " + RenderSettings.ambientLight);
        sb.AppendLine("ambientSkyColor: " + RenderSettings.ambientSkyColor);
        sb.AppendLine("ambientEquatorColor: " + RenderSettings.ambientEquatorColor);
        sb.AppendLine("ambientGroundColor: " + RenderSettings.ambientGroundColor);
        sb.AppendLine("ambientIntensity: " + RenderSettings.ambientIntensity);
        sb.AppendLine("subtractiveShadowColor: " + RenderSettings.subtractiveShadowColor);
        sb.AppendLine("fog: " + RenderSettings.fog);
        sb.AppendLine("fogColor: " + RenderSettings.fogColor);
        sb.AppendLine("fogMode: " + RenderSettings.fogMode);
        sb.AppendLine("fogDensity: " + RenderSettings.fogDensity);
        sb.AppendLine("fogStartDistance: " + RenderSettings.fogStartDistance);
        sb.AppendLine("fogEndDistance: " + RenderSettings.fogEndDistance);

        // QualitySettings
        sb.AppendLine("--- QualitySettings & PlayerSettings ---");
        sb.AppendLine("activeColorSpace: " + QualitySettings.activeColorSpace);
        sb.AppendLine("shadows: " + QualitySettings.shadows);
        sb.AppendLine("shadowResolution: " + QualitySettings.shadowResolution);
        sb.AppendLine("shadowDistance: " + QualitySettings.shadowDistance);

        // Lights
        sb.AppendLine("--- Lights in Scene ---");
        var lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include);
        foreach (var l in lights)
        {
            sb.AppendLine(string.Format("Light '{0}' type={1} color={2} intensity={3} shadowType={4} bakeType={5} enabled={6} rot={7}",
                l.name, l.type, l.color, l.intensity, l.shadows, l.lightmapBakeType, l.enabled, l.transform.rotation.eulerAngles));
        }

        // Lightmaps
        sb.AppendLine("--- Lightmaps ---");
        var lms = LightmapSettings.lightmaps;
        sb.AppendLine("Lightmaps count: " + lms.Length);
        for (int i = 0; i < lms.Length; i++)
        {
            var lm = lms[i];
            string cName = lm.lightmapColor != null ? lm.lightmapColor.name : "null";
            string cFmt = lm.lightmapColor != null ? lm.lightmapColor.format.ToString() : "none";
            int cW = lm.lightmapColor != null ? lm.lightmapColor.width : 0;
            int cH = lm.lightmapColor != null ? lm.lightmapColor.height : 0;
            sb.AppendLine(string.Format("  [{0}] color={1} ({2}, {3}x{4}) dir={5} shadowMask={6}", i, cName, cFmt, cW, cH, lm.lightmapDir != null ? lm.lightmapDir.name : "null", lm.shadowMask != null ? lm.shadowMask.name : "null"));
        }

        // Shaders used
        sb.AppendLine("--- Shaders Used in Scene ---");
        var renderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
        var shaderCounts = new Dictionary<string, int>();
        foreach (var r in renderers)
        {
            foreach (var m in r.sharedMaterials)
            {
                if (m != null && m.shader != null)
                {
                    string sn = m.shader.name;
                    if (!shaderCounts.ContainsKey(sn)) shaderCounts[sn] = 0;
                    shaderCounts[sn]++;
                }
            }
        }
        foreach (var kv in shaderCounts)
        {
            sb.AppendLine(string.Format("  {0}: {1}", kv.Key, kv.Value));
        }

        File.WriteAllText(outFileName, sb.ToString());
    }

    // [MenuItem removed by user request]

    public static void InspectJ2andJ3()
    {
        InspectScene("Assets/bundleresources/MapRes/J2/J2.unity", "Temp/SceneDiagnostic_J2.txt");
        InspectScene("Assets/bundleresources/MapRes/J3/J3.unity", "Temp/SceneDiagnostic_J3.txt");
    }

    // [MenuItem removed by user request]

    public static void InspectScenesDeeply()
    {
        InspectSceneDeeply("Assets/bundleresources/MapRes/J2/J2.unity", "J2");
        InspectSceneDeeply("Assets/bundleresources/MapRes/J3/J3.unity", "J3");
    }

    private static void InspectSceneDeeply(string scenePath, string sceneTag)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== DEEP DIAGNOSTIC: " + scenePath + " ===");
        
        sb.AppendLine("QualityLevel: " + QualitySettings.GetQualityLevel() + " (" + QualitySettings.names[QualitySettings.GetQualityLevel()] + ")");
        sb.AppendLine("Shadows: " + QualitySettings.shadows);
        sb.AppendLine("ShadowDistance: " + QualitySettings.shadowDistance);
        sb.AppendLine("AmbientMode: " + RenderSettings.ambientMode);
        sb.AppendLine("AmbientLight: " + RenderSettings.ambientLight);
        sb.AppendLine("SubtractiveShadowColor: " + RenderSettings.subtractiveShadowColor);
        sb.AppendLine("Fog: " + RenderSettings.fog + ", color: " + RenderSettings.fogColor + ", start: " + RenderSettings.fogStartDistance + ", end: " + RenderSettings.fogEndDistance);

        // Export lightmaps
        var lms = LightmapSettings.lightmaps;
        sb.AppendLine("Lightmaps count: " + lms.Length);
        for (int i = 0; i < lms.Length; i++)
        {
            var lm = lms[i];
            if (lm.lightmapColor != null)
            {
                RenderTexture rt = RenderTexture.GetTemporary(lm.lightmapColor.width, lm.lightmapColor.height, 0, RenderTextureFormat.ARGB32);
                Graphics.Blit(lm.lightmapColor, rt);
                RenderTexture prev = RenderTexture.active;
                RenderTexture.active = rt;
                Texture2D readableTex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
                readableTex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                readableTex.Apply();
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);

                string outPath = string.Format("Temp/{0}_Lightmap-{1}.png", sceneTag, i);
                File.WriteAllBytes(outPath, readableTex.EncodeToPNG());
                sb.AppendLine(string.Format("  Exported lightmap [{0}]: {1} ({2}x{3}) -> {4}", i, lm.lightmapColor.name, lm.lightmapColor.width, lm.lightmapColor.height, outPath));
            }
        }

        // Check renderers
        var renderers = UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include);
        sb.AppendLine("Total MeshRenderers: " + renderers.Length);
        var lmIndexCounts = new Dictionary<int, int>();
        foreach (var r in renderers)
        {
            int idx = r.lightmapIndex;
            if (!lmIndexCounts.ContainsKey(idx)) lmIndexCounts[idx] = 0;
            lmIndexCounts[idx]++;
        }
        sb.AppendLine("LightmapIndex distribution:");
        foreach (var kv in lmIndexCounts)
        {
            sb.AppendLine(string.Format("  Index {0}: {1} renderers", kv.Key, kv.Value));
        }

        // Show terrain details
        sb.AppendLine("--- Terrain Sample Details ---");
        int terrShown = 0;
        foreach (var r in renderers)
        {
            if (r.name.Contains("Terrain") || (r.sharedMaterial != null && r.sharedMaterial.name.ToLower().Contains("terrain")))
            {
                var mf = r.GetComponent<MeshFilter>();
                Mesh mesh = mf != null ? mf.sharedMesh : null;
                if (mesh != null)
                {
                    Vector2 minUv = Vector2.one * 999999f, maxUv = Vector2.one * -999999f;
                    Vector2 minUv2 = Vector2.one * 999999f, maxUv2 = Vector2.one * -999999f;
                    var uvs = mesh.uv;
                    var uv2s = mesh.uv2;
                    if (uvs != null && uvs.Length > 0)
                    {
                        foreach (var u in uvs) { minUv = Vector2.Min(minUv, u); maxUv = Vector2.Max(maxUv, u); }
                    }
                    if (uv2s != null && uv2s.Length > 0)
                    {
                        foreach (var u in uv2s) { minUv2 = Vector2.Min(minUv2, u); maxUv2 = Vector2.Max(maxUv2, u); }
                    }
                    sb.AppendLine(string.Format("  Terrain '{0}': pos={1}, uvCount={2} [{3}..{4}], uv2Count={5} [{6}..{7}], lmIdx={8}, scaleOffset={9}",
                        r.name, r.transform.position, uvs != null ? uvs.Length : 0, minUv, maxUv, uv2s != null ? uv2s.Length : 0, minUv2, maxUv2, r.lightmapIndex, r.lightmapScaleOffset));
                    terrShown++;
                    if (terrShown >= 5) break;
                }
            }
        }

        File.WriteAllText(string.Format("Temp/{0}_DeepDiagnostic.txt", sceneTag), sb.ToString());
    }

    // [MenuItem removed by user request]

    public static void RenderJ2Test()
    {
        var scene = EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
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
        if (tdi != null)
        {
            for (int i = 0; i < tdi.transform.childCount; i++)
            {
                var r = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
                if (r != null) r.lightmapIndex = tdi.LightMapIndex;
            }
        }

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

        File.WriteAllBytes("Temp/J2_Render_WithLightmap1.png", tex.EncodeToPNG());
        
        StringBuilder obSb = new StringBuilder();
        var allGos = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Exclude);
        foreach (var g in allGos)
        {
            if (g.transform.parent == null || g.name.Contains("Born") || g.name.Contains("NPC") || g.name.Contains("Monster") || g.name.Contains("zujian") || g.name.Contains("chuanghu") || g.name.Contains("shamo"))
            {
                obSb.AppendLine(string.Format("'{0}' pos={1} rot={2}", g.name, g.transform.position, g.transform.rotation.eulerAngles));
            }
        }
        Debug.Log("Saved Temp/J2_Render_Current.png, cam pos: " + cam.transform.position);
    }

    // [MenuItem removed by user request]

    public static void RenderJ3Test()
    {
        var scene = EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J3/J3.unity", OpenSceneMode.Single);
        GameObject camGo = GameObject.Find("DiagCam");
        if (camGo == null) camGo = new GameObject("DiagCam");
        Camera cam = camGo.GetComponent<Camera>();
        if (cam == null) cam = camGo.AddComponent<Camera>();
        
        cam.transform.position = new Vector3(-50f, 4f, 70f);
        cam.transform.rotation = Quaternion.Euler(5f, 10f, 0f);
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;

        var tdi = UnityEngine.Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi != null)
        {
            for (int i = 0; i < tdi.transform.childCount; i++)
            {
                var r = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
                if (r != null) r.lightmapIndex = tdi.LightMapIndex;
            }
        }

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

        File.WriteAllBytes("Temp/J3_Render_Current.png", tex.EncodeToPNG());
        
        StringBuilder obSb = new StringBuilder();
        var allGos = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Exclude);
        foreach (var g in allGos)
        {
            if (g.transform.parent == null || g.name.Contains("Born") || g.name.Contains("NPC") || g.name.Contains("Monster") || g.name.Contains("zujian") || g.name.Contains("mujiazi") || g.name.Contains("shamo") || g.name.Contains("yang"))
            {
                obSb.AppendLine(string.Format("'{0}' pos={1} rot={2}", g.name, g.transform.position, g.transform.rotation.eulerAngles));
            }
        }
        Debug.Log("Saved Temp/J3_Render_Current.png, cam pos: " + cam.transform.position);
    }

    // [MenuItem removed by user request]

    public static void InspectJ4()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== SCENE J4 DIAGNOSTIC ===");
        var scene = EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J4/J4.unity", OpenSceneMode.Single);
        sb.AppendLine("Scene: " + scene.path);

        // RenderSettings
        sb.AppendLine("--- RenderSettings ---");
        sb.AppendLine("ambientMode: " + RenderSettings.ambientMode);
        sb.AppendLine("ambientLight: " + RenderSettings.ambientLight);
        sb.AppendLine("ambientSkyColor: " + RenderSettings.ambientSkyColor);
        sb.AppendLine("ambientEquatorColor: " + RenderSettings.ambientEquatorColor);
        sb.AppendLine("ambientGroundColor: " + RenderSettings.ambientGroundColor);
        sb.AppendLine("ambientIntensity: " + RenderSettings.ambientIntensity);
        sb.AppendLine("subtractiveShadowColor: " + RenderSettings.subtractiveShadowColor);
        sb.AppendLine("defaultReflectionMode: " + RenderSettings.defaultReflectionMode);
        sb.AppendLine("defaultReflectionResolution: " + RenderSettings.defaultReflectionResolution);
        try { sb.AppendLine("customReflection: " + (RenderSettings.customReflection != null ? RenderSettings.customReflection.name : "null")); } catch (Exception e) { sb.AppendLine("customReflection error: " + e.Message); }

        // QualitySettings
        sb.AppendLine("--- QualitySettings & PlayerSettings ---");
        sb.AppendLine("activeColorSpace: " + QualitySettings.activeColorSpace);
        sb.AppendLine("colorSpace (PlayerSettings): " + PlayerSettings.colorSpace);
        sb.AppendLine("shadows: " + QualitySettings.shadows);
        sb.AppendLine("shadowResolution: " + QualitySettings.shadowResolution);
        sb.AppendLine("shadowDistance: " + QualitySettings.shadowDistance);

        // Lights
        sb.AppendLine("--- Lights in Scene ---");
        var lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include);
        foreach (var l in lights)
        {
            sb.AppendLine(string.Format("Light '{0}' type={1} color={2} intensity={3} bounceIntensity={4} shadowType={5} lightmapBakeType={6} enabled={7} rot={8}",
                l.name, l.type, l.color, l.intensity, l.bounceIntensity, l.shadows, l.lightmapBakeType, l.enabled, l.transform.rotation.eulerAngles));
        }

        // Lightmaps
        sb.AppendLine("--- LightmapSettings.lightmaps ---");
        var lms = LightmapSettings.lightmaps;
        sb.AppendLine("Lightmaps count: " + lms.Length);
        for (int i = 0; i < lms.Length; i++)
        {
            var lm = lms[i];
            string cName = lm.lightmapColor != null ? lm.lightmapColor.name : "null";
            string cFmt = lm.lightmapColor != null ? lm.lightmapColor.format.ToString() : "none";
            int cW = lm.lightmapColor != null ? lm.lightmapColor.width : 0;
            int cH = lm.lightmapColor != null ? lm.lightmapColor.height : 0;
            string dName = lm.lightmapDir != null ? lm.lightmapDir.name : "null";
            string sName = lm.shadowMask != null ? lm.shadowMask.name : "null";
            sb.AppendLine(string.Format("  [{0}] color={1} ({2}, {3}x{4}) dir={5} shadowMask={6}", i, cName, cFmt, cW, cH, dName, sName));
        }

        // Renderers sample (especially ground / terrain / road)
        sb.AppendLine("--- Sample MeshRenderers ---");
        var renderers = UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include);
        sb.AppendLine("Total MeshRenderers: " + renderers.Length);
        int sampleCount = 0;
        foreach (var r in renderers)
        {
            if (r.name.ToLower().Contains("road") || r.name.ToLower().Contains("ground") || r.name.ToLower().Contains("floor") || r.name.ToLower().Contains("dimian") || r.name.ToLower().Contains("bridge") || sampleCount < 10)
            {
                string matNames = "";
                string shaderNames = "";
                foreach (var m in r.sharedMaterials)
                {
                    if (m != null)
                    {
                        matNames += m.name + ", ";
                        shaderNames += (m.shader != null ? m.shader.name : "null") + ", ";
                    }
                }
                sb.AppendLine(string.Format("  Renderer '{0}' (parent={1}): lmIdx={2}, scaleOffset={3}, mats=[{4}], shaders=[{5}]",
                    r.name, r.transform.parent != null ? r.transform.parent.name : "none", r.lightmapIndex, r.lightmapScaleOffset, matNames, shaderNames));
                sampleCount++;
                if (sampleCount >= 25) break;
            }
        }

        File.WriteAllText("Temp/SceneDiagnostic_J4.txt", sb.ToString());
        Debug.Log("Diagnostic written to Temp/SceneDiagnostic_J4.txt");
    }

    // [MenuItem removed by user request]

    public static void InspectWings()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== WINGS SEARCH & DIAGNOSTIC ===");

        // Search for wing assets, materials, prefabs, textures
        string[] allGuids = AssetDatabase.FindAssets("wing");
        sb.AppendLine("Found " + allGuids.Length + " assets with 'wing' in name");
        foreach (var g in allGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            if (path.EndsWith(".mat") || path.EndsWith(".prefab") || path.EndsWith(".shader"))
            {
                sb.AppendLine("  " + path);
                if (path.EndsWith(".mat"))
                {
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (mat != null)
                    {
                        sb.AppendLine(string.Format("    shader: {0}, renderQueue: {1}", mat.shader != null ? mat.shader.name : "null", mat.renderQueue));
                        if (mat.HasProperty("_Color")) sb.AppendLine("    _Color: " + mat.GetColor("_Color"));
                        if (mat.HasProperty("_TintColor")) sb.AppendLine("    _TintColor: " + mat.GetColor("_TintColor"));
                    }
                }
            }
        }

        // Also search for "chibang" (Chinese for wings)
        string[] chibangGuids = AssetDatabase.FindAssets("chibang");
        sb.AppendLine("\nFound " + chibangGuids.Length + " assets with 'chibang' in name");
        foreach (var g in chibangGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            if (path.EndsWith(".mat") || path.EndsWith(".prefab") || path.EndsWith(".shader"))
            {
                sb.AppendLine("  " + path);
                if (path.EndsWith(".mat"))
                {
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (mat != null)
                    {
                        sb.AppendLine(string.Format("    shader: {0}, renderQueue: {1}", mat.shader != null ? mat.shader.name : "null", mat.renderQueue));
                        if (mat.HasProperty("_Color")) sb.AppendLine("    _Color: " + mat.GetColor("_Color"));
                        if (mat.HasProperty("_TintColor")) sb.AppendLine("    _TintColor: " + mat.GetColor("_TintColor"));
                    }
                }
            }
        }

        File.WriteAllText("Temp/WingsDiagnostic.txt", sb.ToString());
        Debug.Log("Diagnostic written to Temp/WingsDiagnostic.txt");
    }

    // [MenuItem removed by user request]

    public static void RunAllDiagnostics()
    {
        InspectJ4();
        InspectWings();
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== QUALITY SETTINGS ===");
        string[] names = QualitySettings.names;
        for (int i = 0; i < names.Length; i++)
        {
            QualitySettings.SetQualityLevel(i, false);
            sb.AppendLine(string.Format("Level {0} ({1}): shadows={2}, dist={3}, res={4}",
                i, names[i], QualitySettings.shadows, QualitySettings.shadowDistance, QualitySettings.shadowResolution));
        }

        // Check shaders in shader bundle or shader asset
        sb.AppendLine("\n=== SHADER MAP CHECK ===");
        sb.AppendLine("Scene_cubemap shader in Resources: " + (Shader.Find("UE/Scene/After lightMap/Scene_cubemap") != null ? "Found" : "NULL"));
        sb.AppendLine("normal scn obj shader in Resources: " + (Shader.Find("UE/Scene/After lightMap/normal scn obj") != null ? "Found" : "NULL"));

        File.WriteAllText("Temp/DetailedDiagnostic.txt", sb.ToString());
    }

    // [MenuItem removed by user request]

    public static void InspectWingTextures()
    {
        var texAlpha = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/anheichibanghong_Alpha.png");
        var texRGB = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/anheichibanghong_RGB.png");
        var texCh = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/anheichibanghongbianse.png");
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/anheichibanghong_Android.mat");

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== WING TEXTURES & MATERIAL ===");
        if (texAlpha != null) sb.AppendLine(string.Format("Alpha: fmt={0} size={1}x{2}", texAlpha.format, texAlpha.width, texAlpha.height));
        if (texRGB != null) sb.AppendLine(string.Format("RGB: fmt={0} size={1}x{2}", texRGB.format, texRGB.width, texRGB.height));
        if (texCh != null) sb.AppendLine(string.Format("Channel: fmt={0} size={1}x{2}", texCh.format, texCh.width, texCh.height));
        if (mat != null)
        {
            sb.AppendLine("Material: " + mat.name + " shader=" + (mat.shader != null ? mat.shader.name : "null"));
            foreach (var prop in new string[] { "_MainTex", "_AlphaTex", "_ChannelMap", "_ReflectMap", "_highLightMap" })
            {
                var t = mat.GetTexture(prop);
                sb.AppendLine("  " + prop + ": " + (t != null ? t.name : "null"));
            }
            foreach (var prop in new string[] { "_highLightFactor", "_highLightAniSpeed", "_alpha", "_addFactor" })
            {
                if (mat.HasProperty(prop)) sb.AppendLine("  " + prop + ": " + mat.GetFloat(prop));
            }
        }
        File.WriteAllText("Temp/WingDetails.txt", sb.ToString());
    }

    // [MenuItem removed by user request]

    public static void ExportJ4Lightmaps()
    {
        for (int i = 0; i <= 2; i++)
        {
            string path = string.Format("Assets/bundleresources/MapRes/J4/J4/Lightmap-{0}_comp_light.texture2D", i);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex != null)
            {
                RenderTexture rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32);
                Graphics.Blit(tex, rt);
                RenderTexture prev = RenderTexture.active;
                RenderTexture.active = rt;
                Texture2D readableTex = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
                readableTex.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
                readableTex.Apply();
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);

                byte[] pngBytes = readableTex.EncodeToPNG();
                string outPath = string.Format("Temp/Lightmap-{0}.png", i);
                File.WriteAllBytes(outPath, pngBytes);
                Debug.Log("Exported " + outPath);
            }
        }
    }

    // [MenuItem removed by user request]

    public static void RenderCameraToPng()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J4/J4.unity", OpenSceneMode.Single);
        Camera cam = null;
        if (cam == null)
        {
            cam = UnityEngine.Object.FindAnyObjectByType<Camera>();
        }
        if (cam == null)
        {
            GameObject camGo = new GameObject("DiagCam");
            cam = camGo.AddComponent<Camera>();
            cam.transform.position = new Vector3(-15.05f, 20f, 60f);
            cam.transform.rotation = Quaternion.Euler(15f, 0f, 0f);
        }

        RenderTexture rt = new RenderTexture(1024, 768, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(1024, 768, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1024, 768), 0, 0);
        tex.Apply();
        cam.targetTexture = null;
        RenderTexture.active = null;
        UnityEngine.Object.DestroyImmediate(rt);

        File.WriteAllBytes("Temp/J4_Editor_Render.png", tex.EncodeToPNG());
        Debug.Log("Rendered to Temp/J4_Editor_Render.png");
    }

    public static string InspectPrefab(string path)
    {
        var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (go == null) return "Prefab not found: " + path;
        var rs = go.GetComponentsInChildren<Renderer>(true);
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Prefab: " + path);
        foreach (var r in rs)
        {
            sb.Append("  Renderer '" + r.name + "': ");
            foreach (var m in r.sharedMaterials)
            {
                if (m != null)
                {
                    sb.Append(string.Format("{0} [shader={1}, Q={2}, color={3}] ",
                        m.name,
                        m.shader != null ? m.shader.name : "null",
                        m.renderQueue,
                        m.HasProperty("_Color") ? m.GetColor("_Color").ToString() : "no_color"));
                }
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
