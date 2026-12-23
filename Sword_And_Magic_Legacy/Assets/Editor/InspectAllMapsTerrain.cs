using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class InspectAllMapsTerrain
{
    public static void Run()
    {
        string[] scenes = Directory.GetFiles("Assets/bundleresources/MapRes", "*.unity", SearchOption.AllDirectories);
        List<string> lines = new List<string>();

        foreach (string sc in scenes)
        {
            string p = sc.Replace('\\', '/');
            var scene = EditorSceneManager.OpenScene(p, OpenSceneMode.Single);
            var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
            if (tdi != null)
            {
                float xSize = tdi.GetTerrainXSize();
                float zSize = tdi.GetTerrainZSize();
                float minX = -xSize / 2f;
                float minZ = -zSize / 2f;
                string matNames = "";
                HashSet<string> shaderNames = new HashSet<string>();
                for (int i = 0; i < tdi.transform.childCount; i++)
                {
                    var mr = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
                    if (mr != null && mr.sharedMaterial != null)
                    {
                        if (!matNames.Contains(mr.sharedMaterial.name))
                            matNames += mr.sharedMaterial.name + ", ";
                        if (mr.sharedMaterial.shader != null)
                            shaderNames.Add(mr.sharedMaterial.shader.name);
                    }
                }
                lines.Add($"Scene: {Path.GetFileName(p)} | Chunks: {tdi.transform.childCount} ({tdi.mChunkXCount}x{tdi.mChunkZCount}) | Bounds: Min=({minX}, {minZ}) Size=({xSize}, {zSize}) | Mats: {matNames} | Shaders: {string.Join(", ", shaderNames)}");
            }
            else
            {
                lines.Add($"Scene: {Path.GetFileName(p)} | No TerrainDataInfo");
            }
        }

        File.WriteAllLines("Temp/all_maps_terrain.txt", lines.ToArray());
        Debug.Log("InspectAllMapsTerrain complete!");
    }
}
