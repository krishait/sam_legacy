// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using System.Reflection;

public class ShaderDiagnostic
{
    // [MenuItem removed by user request]

    public static void RunDiagnosis()
    {
        Debug.Log("=== SHADER DIAGNOSTIC START ===");
        
        string shaderDir = "Assets/Resources/shader";
        string[] shaderFiles = Directory.GetFiles(shaderDir, "*.shader", SearchOption.AllDirectories);
        
        int totalShaders = shaderFiles.Length;
        int unsupportedCount = 0;
        int errorCount = 0;
        int successCount = 0;

        List<string> report = new List<string>();

        MethodInfo getErrors = typeof(ShaderUtil).GetMethod("GetShaderErrors", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        MethodInfo getErrorCount = typeof(ShaderUtil).GetMethod("GetShaderErrorCount", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);

        foreach (string file in shaderFiles)
        {
            string assetPath = file.Replace('\\', '/');
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(assetPath);
            if (shader == null)
            {
                report.Add("COULD NOT LOAD SHADER: " + assetPath);
                continue;
            }

            int errCount = 0;
            if (getErrorCount != null)
            {
                errCount = (int)getErrorCount.Invoke(null, new object[] { shader });
            }

            bool isSupported = shader.isSupported;

            if (errCount > 0)
            {
                errorCount++;
                string errDetails = "";
                if (getErrors != null)
                {
                    System.Array errArr = getErrors.Invoke(null, new object[] { shader }) as System.Array;
                    if (errArr != null && errArr.Length > 0)
                    {
                        object firstErr = errArr.GetValue(0);
                        if (firstErr != null)
                        {
                            var fPlat = firstErr.GetType().GetField("platform");
                            var fLine = firstErr.GetType().GetField("line");
                            var fMsg = firstErr.GetType().GetField("message");
                            var fDet = firstErr.GetType().GetField("messageDetails");
                            errDetails = string.Format("[Plat: {0}, Line: {1}, Msg: {2}, Details: {3}]",
                                fPlat != null ? fPlat.GetValue(firstErr) : "?",
                                fLine != null ? fLine.GetValue(firstErr) : "?",
                                fMsg != null ? fMsg.GetValue(firstErr) : "?",
                                fDet != null ? fDet.GetValue(firstErr) : "?");
                        }
                    }
                }
                string msg = string.Format("ERROR ({0} errors) in {1} ({2}) {3}", errCount, shader.name, assetPath, errDetails);
                report.Add(msg);
                Debug.LogError(msg);
            }
            else if (!isSupported)
            {
                unsupportedCount++;
                report.Add(string.Format("UNSUPPORTED: {0} ({1})", shader.name, assetPath));
                Debug.LogWarning(string.Format("Shader Unsupported: {0} ({1})", shader.name, assetPath));
            }
            else
            {
                Shader foundByName = Shader.Find(shader.name);
                if (foundByName == null)
                {
                    report.Add("Shader.Find FAILED for: " + shader.name);
                    Debug.LogWarning("Shader.Find FAILED for: " + shader.name);
                }

                try
                {
                    Material mat = new Material(shader);
                    int passCount = mat.passCount;
                    for (int p = 0; p < passCount; p++)
                    {
                        bool passOk = mat.SetPass(p);
                        if (!passOk)
                        {
                            report.Add(string.Format("SetPass({0}) returned false for: {1}", p, shader.name));
                        }
                    }
                    GameObject.DestroyImmediate(mat);
                    successCount++;
                }
                catch (System.Exception ex)
                {
                    report.Add(string.Format("EXCEPTION on {0}: {1}", shader.name, ex.Message));
                    Debug.LogError(string.Format("EXCEPTION on {0}: {1}", shader.name, ex.Message));
                }
            }
        }

        report.Insert(0, string.Format("=== SHADERS SUMMARY: Total: {0}, Supported: {1}, Unsupported: {2}, Errors: {3} ===",
            totalShaders, successCount, unsupportedCount, errorCount));

        // DIAGNOSE ALL MATERIALS
        string[] matFiles = Directory.GetFiles("Assets", "*.mat", SearchOption.AllDirectories);
        int totalMats = matFiles.Length;
        int nullShaderMats = 0;
        int errorShaderMats = 0;
        int unsupportedShaderMats = 0;
        int validMats = 0;
        Dictionary<string, int> shaderUsage = new Dictionary<string, int>();

        foreach (string file in matFiles)
        {
            string assetPath = file.Replace('\\', '/');
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (mat == null) continue;

            if (mat.shader == null)
            {
                nullShaderMats++;
                report.Add("MATERIAL WITH NULL SHADER: " + assetPath);
            }
            else if (mat.shader.name == "Hidden/InternalErrorShader")
            {
                errorShaderMats++;
                report.Add("MATERIAL WITH InternalErrorShader: " + assetPath);
            }
            else if (!mat.shader.isSupported)
            {
                unsupportedShaderMats++;
                report.Add(string.Format("MATERIAL WITH UNSUPPORTED SHADER: {0} (shader: {1})", assetPath, mat.shader.name));
            }
            else
            {
                validMats++;
                int cnt = 0;
                shaderUsage.TryGetValue(mat.shader.name, out cnt);
                shaderUsage[mat.shader.name] = cnt + 1;
            }
        }

        report.Add(string.Format("=== MATERIALS SUMMARY: Total: {0}, Valid: {1}, NullShader: {2}, InternalError: {3}, Unsupported: {4} ===",
            totalMats, validMats, nullShaderMats, errorShaderMats, unsupportedShaderMats));

        // DIAGNOSE SCENES
        string[] scenes = new string[] { "Assets/Client/Main.unity", "Assets/Resources/update/Transition.unity" };
        foreach (string scenePath in scenes)
        {
            if (!File.Exists(scenePath)) continue;
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var renderers = Object.FindObjectsOfType<Renderer>();
            int sceneRenderers = renderers.Length;
            int scenePinkRenderers = 0;
            foreach (var r in renderers)
            {
                foreach (var m in r.sharedMaterials)
                {
                    if (m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader" || !m.shader.isSupported)
                    {
                        scenePinkRenderers++;
                        report.Add(string.Format("SCENE {0} -> Object {1} has invalid mat: {2}", 
                            scenePath, r.gameObject.name, m == null ? "null" : (m.shader == null ? "null shader" : m.shader.name)));
                        break;
                    }
                }
            }
            report.Add(string.Format("=== SCENE {0}: Renderers: {1}, Problem Renderers: {2} ===", scenePath, sceneRenderers, scenePinkRenderers));
        }

        string reportPath = "Assets/ShaderDiagnosticReport.txt";
        File.WriteAllLines(reportPath, report.ToArray());
        Debug.Log("Wrote diagnosis report to " + reportPath);
    }

    private static string GetTextureAlphaStats(Texture t)
    {
        if (t == null) return "null";
        try
        {
            RenderTexture rt = RenderTexture.GetTemporary(Mathf.Min(t.width, 128), Mathf.Min(t.height, 128), 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(t, rt);
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D rTex = new Texture2D(rt.width, rt.height, TextureFormat.ARGB32, false);
            rTex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            rTex.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            Color[] px = rTex.GetPixels();
            float minA = 1f, maxA = 0f, minR = 1f, maxR = 0f;
            int zeroA = 0, zeroR = 0;
            for (int i = 0; i < px.Length; i++)
            {
                float a = px[i].a;
                if (a < minA) minA = a;
                if (a > maxA) maxA = a;
                if (a < 0.1f) zeroA++;

                float r = px[i].r;
                if (r < minR) minR = r;
                if (r > maxR) maxR = r;
                if (r < 0.1f) zeroR++;
            }
            Object.DestroyImmediate(rTex);
            return string.Format("minA={0:F2},maxA={1:F2},zeroA={2:P1} | minR={3:F2},maxR={4:F2},zeroR={5:P1}", minA, maxA, (float)zeroA / px.Length, minR, maxR, (float)zeroR / px.Length);
        }
        catch (System.Exception ex)
        {
            return "err: " + ex.Message;
        }
    }

    // [MenuItem removed by user request]

    public static void InspectModelBundles()
    {
        List<string> lines = new List<string>();
        lines.Add("=== INSPECTING MODEL BUNDLES ===");
        string userProfile = System.Environment.GetEnvironmentVariable("USERPROFILE");
        string updateDir = Path.Combine(userProfile, @"AppData\LocalLow\UEGame\Sword and Magic\Update");
        string shaderBundlePath = Path.Combine(updateDir, "assets&resources&shader.bundle");

        AssetBundle sb = AssetBundle.LoadFromFile(shaderBundlePath);
        lines.Add("Shader bundle loaded: " + (sb != null));

        string[] testBundles = new string[]
        {
            "assets&resources&model&weapon&player&archer.bundle",
            "assets&resources&model&weapon&player&warrior.bundle",
            "assets&resources&model&weapon&monster&ailikawuqi.bundle",
            "assets&resources&model&player&armor&female&archer&youxianv20.bundle",
            "assets&resources&model&npc&monster&ailinboss.bundle"
        };

        foreach (string bName in testBundles)
        {
            string bPath = Path.Combine(updateDir, bName);
            if (!File.Exists(bPath))
            {
                lines.Add("BUNDLE NOT FOUND: " + bName);
                continue;
            }
            AssetBundle mb = AssetBundle.LoadFromFile(bPath);
            if (mb == null)
            {
                lines.Add("FAILED TO LOAD BUNDLE: " + bName);
                continue;
            }
            lines.Add("\n--- BUNDLE: " + bName + " ---");
            string[] assetNames = mb.GetAllAssetNames();
            int prefabCount = 0;
            foreach (string aName in assetNames)
            {
                if (aName.EndsWith(".prefab"))
                {
                    prefabCount++;
                    GameObject go = mb.LoadAsset<GameObject>(aName);
                    if (go != null)
                    {
                        lines.Add(string.Format("Prefab: '{0}' ({1})", go.name, aName));
                        Renderer[] rends = go.GetComponentsInChildren<Renderer>(true);
                        foreach (var r in rends)
                        {
                            lines.Add(string.Format("  Rend: '{0}' (type: {1}, layer: {2})", r.name, r.GetType().Name, LayerMask.LayerToName(r.gameObject.layer)));
                            if (r.sharedMaterials != null)
                            {
                                for (int mi = 0; mi < r.sharedMaterials.Length; mi++)
                                {
                                    Material m = r.sharedMaterials[mi];
                                    if (m == null)
                                    {
                                        lines.Add(string.Format("    Mat[{0}]: NULL", mi));
                                        continue;
                                    }
                                    string beforeS = m.shader != null ? m.shader.name : "NULL";
                                    UEEngine.UEGameObjectUtil.FixMaterialShader(m, r);
                                    string afterS = m.shader != null ? m.shader.name : "NULL";
                                    lines.Add(string.Format("    Mat[{0}]: '{1}' | Shader: '{2}' -> Fixed: '{3}' | RQ: {4} | KW: {5}",
                                        mi, m.name, beforeS, afterS, m.renderQueue, string.Join(",", m.shaderKeywords)));
                                    
                                    // Check texture properties
                                    string[] texProps = new string[] { "_MainTex", "_ChannelMap", "_ReflectMap", "_NormalMap", "_effectMap", "_NoiseTex", "_Mask", "_AlphaTex" };
                                    foreach (var tp in texProps)
                                    {
                                        if (m.HasProperty(tp))
                                        {
                                            Texture t = m.GetTexture(tp);
                                            Texture2D t2d = t as Texture2D;
                                            string tinfo = t != null ? string.Format("{0} ({1}x{2}, fmt={3}, alpha=[{4}])", t.name, t.width, t.height, t2d != null ? t2d.format.ToString() : "?", GetTextureAlphaStats(t)) : "null";
                                            lines.Add(string.Format("      Tex {0}: {1}", tp, tinfo));
                                        }
                                    }

                                    // Check color/vector properties
                                    string[] colProps = new string[] { "_Color", "_weaponTintColor", "_tintColor", "_flashColor", "_SpecColor", "_RimColor", "_lightPos", "_glowColor" };
                                    foreach (var cp in colProps)
                                    {
                                        if (m.HasProperty(cp))
                                        {
                                            lines.Add(string.Format("      Col/Vec {0}: {1}", cp, m.GetVector(cp)));
                                        }
                                    }

                                    // Check float properties
                                    string[] fltProps = new string[] { "_Cutoff", "_Alpha", "_flash", "_shineness", "_ambientFactor", "_RimPower", "_ForceX", "_ForceY" };
                                    foreach (var fp in fltProps)
                                    {
                                        if (m.HasProperty(fp))
                                        {
                                            lines.Add(string.Format("      Float {0}: {1}", fp, m.GetFloat(fp)));
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (prefabCount >= 4) break;
                }
            }
            mb.Unload(true);
        }

        if (sb != null)
        {
            sb.Unload(true);
        }

        File.WriteAllLines("Temp/model_bundles_inspection.txt", lines.ToArray());
        Debug.Log("Model bundles inspection written to Temp/model_bundles_inspection.txt");
    }
}

