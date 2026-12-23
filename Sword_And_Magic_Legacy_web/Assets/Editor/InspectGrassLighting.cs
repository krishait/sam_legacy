// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class InspectGrassLighting
{
    public static void Run()
    {
        try
        {
            string outPath = "Temp/inspect_grass_lighting.txt";
            using (StreamWriter sw = new StreamWriter(outPath))
            {
                sw.WriteLine("=== INSPECT J6 LIGHTING ===");
                var scene = EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J6/J6.unity", OpenSceneMode.Single);
                sw.WriteLine("Opened Scene: " + scene.path);

                MeshRenderer[] renderers = Object.FindObjectsOfType<MeshRenderer>(true);
                sw.WriteLine("Total MeshRenderers: " + renderers.Length);
                sw.WriteLine("Lightmaps Count: " + LightmapSettings.lightmaps.Length);
                sw.WriteLine("LightProbes Count: " + (LightmapSettings.lightProbes != null ? LightmapSettings.lightProbes.count : 0));
                sw.WriteLine("QualitySettings.shadows: " + QualitySettings.shadows + ", shadowDistance: " + QualitySettings.shadowDistance);
                sw.WriteLine("RenderSettings.ambientMode: " + RenderSettings.ambientMode);
                sw.WriteLine("RenderSettings.ambientLight: " + RenderSettings.ambientLight);
                sw.WriteLine("RenderSettings.ambientSkyColor: " + RenderSettings.ambientSkyColor);
                sw.WriteLine("RenderSettings.ambientEquatorColor: " + RenderSettings.ambientEquatorColor);
                sw.WriteLine("RenderSettings.ambientGroundColor: " + RenderSettings.ambientGroundColor);

                HashSet<string> seen = new HashSet<string>();
                foreach (var r in renderers)
                {
                    if (r.sharedMaterial != null)
                    {
                        string rName = r.name.ToLowerInvariant();
                        string mName = r.sharedMaterial.name.ToLowerInvariant();
                        string sName = (r.sharedMaterial.shader != null ? r.sharedMaterial.shader.name : "null");
                        string info = $"{r.name} | Mat: {r.sharedMaterial.name} | Shader: {sName} | LM: idx={r.lightmapIndex}, scOff={r.lightmapScaleOffset} | RecvShad: {r.receiveShadows} | Probes: {r.lightProbeUsage}";
                        
                        if (rName.Contains("grass") || rName.Contains("cao") || mName.Contains("grass") || mName.Contains("cao") || sName.ToLowerInvariant().Contains("grass"))
                        {
                            sw.WriteLine("[GRASS] " + info);
                            MeshFilter mf = r.GetComponent<MeshFilter>();
                            if (mf != null && mf.sharedMesh != null)
                            {
                                sw.WriteLine($"        Mesh: {mf.sharedMesh.name}, uv2: {mf.sharedMesh.uv2 != null && mf.sharedMesh.uv2.Length > 0}, colors: {mf.sharedMesh.colors != null && mf.sharedMesh.colors.Length > 0}");
                            }
                        }
                        else if (seen.Add(mName + "->" + sName))
                        {
                            sw.WriteLine("[SCENE] " + info);
                        }
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            File.WriteAllText("Temp/inspect_error.txt", ex.ToString());
        }
        Debug.Log("InspectGrassLighting finished for J6.");
    }
}
