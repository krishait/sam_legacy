// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class FindWhatIsThatSand
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        // In spawn_view_0:
        // camGo.transform.position = spawnPos + new Vector3(0, 10, -20);
        // camGo.transform.LookAt(spawnPos + new Vector3(0, 1, 0));
        var spawn1 = GameObject.Find("shamochushengdian_01");
        Vector3 spawnPos = spawn1.transform.position; // (-62.66, 28.79, -188.99)
        Vector3 camPos = spawnPos + new Vector3(0, 10, -20);
        Vector3 targetPos = spawnPos + new Vector3(0, 1, 0);
        Vector3 rayDir = (targetPos - camPos).normalized;

        List<string> lines = new List<string>();
        lines.Add($"CamPos: {camPos}, Target: {targetPos}");

        // Find all objects within 25 units of spawnPos
        Collider[] colliders = Physics.OverlapSphere(targetPos, 20f);
        lines.Add($"Colliders near target: {colliders.Length}");
        foreach (var c in colliders)
        {
            lines.Add($"Collider: {c.gameObject.name} on {c.transform.parent?.name}");
        }

        // Raycast from camPos
        Ray ray = new Ray(camPos, rayDir);
        RaycastHit[] hits = Physics.RaycastAll(ray, 100f);
        lines.Add($"Raycast hits: {hits.Length}");
        foreach (var h in hits)
        {
            lines.Add($"Hit: {h.collider.gameObject.name} at {h.point}");
            var mr = h.collider.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                lines.Add($"   LMIndex: {mr.lightmapIndex}, LMScaleOffset: {mr.lightmapScaleOffset}");
                foreach (var m in mr.sharedMaterials)
                {
                    if (m != null)
                    {
                        lines.Add($"   Material: {m.name}, Shader: {m.shader.name}");
                    }
                }
            }
        }

        // Also find all MeshRenderers whose bounds contain points near targetPos
        var allRenderers = Object.FindObjectsOfType<MeshRenderer>(true);
        lines.Add("\nRenderers with bounds containing or near targetPos:");
        foreach (var r in allRenderers)
        {
            if (r.bounds.Contains(targetPos) || Vector3.Distance(r.bounds.ClosestPoint(targetPos), targetPos) < 5f)
            {
                lines.Add($"Renderer: {r.gameObject.name}, bounds={r.bounds}, LMIndex={r.lightmapIndex}, LMScale={r.lightmapScaleOffset}");
                foreach (var m in r.sharedMaterials)
                {
                    if (m != null)
                    {
                        lines.Add($"   Mat: {m.name}, Shader: {m.shader.name}");
                        if (m.shader.name.Contains("Terrain"))
                        {
                            lines.Add("   -> IS TERRAIN MATERIAL!");
                        }
                    }
                }
            }
        }

        // Check the light sources in J2!
        lines.Add("\n--- ALL LIGHTS IN J2 ---");
        var lights = Object.FindObjectsOfType<Light>(true);
        foreach (var l in lights)
        {
            lines.Add($"Light: {l.gameObject.name}, type={l.type}, color={l.color}, intensity={l.intensity}, shadows={l.shadows}, cullingMask={l.cullingMask}, lightmapBakeType={l.bakingOutput.lightmapBakeType}");
        }

        // Check RenderSettings
        lines.Add("\n--- RENDER SETTINGS ---");
        lines.Add($"AmbientMode: {RenderSettings.ambientMode}");
        lines.Add($"AmbientSkyColor: {RenderSettings.ambientSkyColor}");
        lines.Add($"AmbientEquatorColor: {RenderSettings.ambientEquatorColor}");
        lines.Add($"AmbientGroundColor: {RenderSettings.ambientGroundColor}");
        lines.Add($"AmbientLight: {RenderSettings.ambientLight}");
        lines.Add($"AmbientIntensity: {RenderSettings.ambientIntensity}");

        // Check Lightmaps
        lines.Add("\n--- LIGHTMAP SETTINGS ---");
        lines.Add($"Lightmaps count: {LightmapSettings.lightmaps.Length}");
        for (int i = 0; i < LightmapSettings.lightmaps.Length; i++)
        {
            var lm = LightmapSettings.lightmaps[i];
            lines.Add($"LM[{i}]: color={(lm.lightmapColor != null ? lm.lightmapColor.name : "null")}, dir={(lm.lightmapDir != null ? lm.lightmapDir.name : "null")}");
        }

        File.WriteAllLines("Temp/find_what_is_sand.txt", lines.ToArray());
        Debug.Log("FindWhatIsThatSand completed!");
    }
}
