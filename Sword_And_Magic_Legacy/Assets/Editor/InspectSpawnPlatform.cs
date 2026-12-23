// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class InspectSpawnPlatform
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        List<string> lines = new List<string>();
        var spawn1 = GameObject.Find("shamochushengdian_01");
        if (spawn1 != null)
        {
            lines.Add($"Found shamochushengdian_01 at Pos={spawn1.transform.position}, Rot={spawn1.transform.eulerAngles}, Scale={spawn1.transform.localScale}");
            var mr = spawn1.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                lines.Add($"MeshRenderer: enabled={mr.enabled}, shadowCastingMode={mr.shadowCastingMode}, receiveShadows={mr.receiveShadows}");
                lines.Add($"LightmapIndex={mr.lightmapIndex}, LightmapScaleOffset={mr.lightmapScaleOffset}");
                for (int i = 0; i < mr.sharedMaterials.Length; i++)
                {
                    var m = mr.sharedMaterials[i];
                    if (m != null)
                    {
                        lines.Add($"Material[{i}]: {m.name}, Shader: {m.shader.name}");
                        foreach (var prop in new string[] { "_MainTex", "_LightMap", "_Control", "_Splat0", "_Splat1", "_Splat2", "_Splat3" })
                        {
                            if (m.HasProperty(prop))
                            {
                                var t = m.GetTexture(prop);
                                lines.Add($"  {prop}: {(t != null ? t.name : "null")}");
                            }
                        }
                    }
                }
            }

            var mf = spawn1.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
            {
                lines.Add($"Mesh: {mf.sharedMesh.name}, subMeshes={mf.sharedMesh.subMeshCount}, vertexCount={mf.sharedMesh.vertexCount}");
                lines.Add($"Mesh bounds: {mf.sharedMesh.bounds}");
            }

            // Inspect all children
            foreach (Transform child in spawn1.transform)
            {
                lines.Add($"Child: {child.name} at {child.position}");
            }
        }

        var spawn2 = GameObject.Find("shamochushengdian_02");
        if (spawn2 != null)
        {
            lines.Add($"\nFound shamochushengdian_02 at Pos={spawn2.transform.position}");
            var mr = spawn2.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                lines.Add($"LightmapIndex={mr.lightmapIndex}, LightmapScaleOffset={mr.lightmapScaleOffset}");
                for (int i = 0; i < mr.sharedMaterials.Length; i++)
                {
                    var m = mr.sharedMaterials[i];
                    if (m != null)
                    {
                        lines.Add($"Material[{i}]: {m.name}, Shader: {m.shader.name}");
                    }
                }
            }
        }

        // Now let's look for all renderers within 30 meters of shamochushengdian_01
        if (spawn1 != null)
        {
            Vector3 center = spawn1.transform.position;
            lines.Add($"\n--- All renderers within 35m of shamochushengdian_01 ({center}) ---");
            foreach (var r in Object.FindObjectsOfType<MeshRenderer>(true))
            {
                if (Vector3.Distance(r.transform.position, center) < 35f)
                {
                    lines.Add($"Renderer: {r.gameObject.name} at {r.transform.position}, LMIndex={r.lightmapIndex}, bounds={r.bounds}");
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m != null)
                            lines.Add($"   Mat: {m.name} (Shader: {m.shader.name})");
                    }
                }
            }
        }

        File.WriteAllLines("Temp/inspect_spawn_platform.txt", lines.ToArray());
        Debug.Log("InspectSpawnPlatform completed!");
    }
}
