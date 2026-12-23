// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class AnalyzeOrientationAndLightmap
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        List<string> lines = new List<string>();
        lines.Add("=== ANALYZING J2 TERRAIN, UV MAPPING, AND LANDMARKS ===");

        // Find terrain info
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi != null)
        {
            lines.Add($"TerrainDataInfo: chunks={tdi.transform.childCount}, LightMapIndex={tdi.LightMapIndex}");
            lines.Add($"ChunkXCount={tdi.mChunkXCount}, ChunkZCount={tdi.mChunkZCount}, MaxChunk={tdi.MaxChunk}, SizePerVert={tdi.SizePerVert}");

            // Calculate overall terrain bounds from all chunks
            Bounds totalBounds = new Bounds();
            bool hasBounds = false;
            for (int i = 0; i < tdi.transform.childCount; i++)
            {
                var r = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
                if (r != null)
                {
                    if (!hasBounds) { totalBounds = r.bounds; hasBounds = true; }
                    else totalBounds.Encapsulate(r.bounds);
                }
            }
            lines.Add($"Total Terrain Bounds: Center={totalBounds.center}, Min={totalBounds.min}, Max={totalBounds.max}, Size={totalBounds.size}");

            // Sample several vertices across chunks to find the exact relation between (worldX, worldZ) and (U, V)
            lines.Add("\n--- Vertex World Pos vs UV sample ---");
            for (int i = 0; i < tdi.transform.childCount; i += 80)
            {
                var mf = tdi.transform.GetChild(i).GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    var m = mf.sharedMesh;
                    var verts = m.vertices;
                    var uvs = m.uv;
                    var uv2s = m.uv2;
                    Transform tr = tdi.transform.GetChild(i);
                    for (int vi = 0; vi < Mathf.Min(3, verts.Length); vi += 1)
                    {
                        Vector3 worldPos = tr.TransformPoint(verts[vi]);
                        Vector2 uv = uvs.Length > vi ? uvs[vi] : Vector2.zero;
                        Vector2 uv2 = uv2s.Length > vi ? uv2s[vi] : Vector2.zero;
                        // Calculate normalized (0..1) coords from bounds
                        float normX = (worldPos.x - totalBounds.min.x) / totalBounds.size.x;
                        float normZ = (worldPos.z - totalBounds.min.z) / totalBounds.size.z;
                        lines.Add($"Chunk {i} v[{vi}]: World=({worldPos.x:F1}, {worldPos.z:F1}) | NormBounds=({normX:F3}, {normZ:F3}) | UV=({uv.x:F3}, {uv.y:F3}) | UV2=({uv2.x:F3}, {uv2.y:F3})");
                    }
                }
            }
        }

        // Find Landmarks
        lines.Add("\n--- Landmarks in J2 ---");
        string[] landmarkNames = new string[] {
            "shamo_shetou", "shamochushengdian_01", "shamochushengdian_02", "j2_liumianta_01", "shamo_rock01", "SurroundBack"
        };
        foreach (var name in landmarkNames)
        {
            var go = GameObject.Find(name);
            if (go != null)
            {
                var r = go.GetComponent<Renderer>();
                lines.Add($"Landmark '{name}': Pos={go.transform.position}, Bounds={(r != null ? r.bounds.ToString() : "no bounds")}");
            }
            else
            {
                lines.Add($"Landmark '{name}': NOT FOUND BY EXACT NAME");
            }
        }

        // Check all gameobjects with shetou, shegu, liumianta
        lines.Add("\n--- Dragon and Temple objects ---");
        foreach (var r in Object.FindObjectsOfType<Renderer>(true))
        {
            string n = r.gameObject.name.ToLower();
            if (n.Contains("shetou") || n.Contains("shegu") || n.Contains("liumianta") || n.Contains("chusheng"))
            {
                lines.Add($"Renderer '{r.gameObject.name}' at {r.transform.position}, LMIndex={r.lightmapIndex}, LMScaleOffset={r.lightmapScaleOffset}");
            }
        }

        File.WriteAllLines("Temp/analyze_orientation.txt", lines.ToArray());
        Debug.Log("AnalyzeOrientationAndLightmap finished!");
    }
}
