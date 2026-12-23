using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class FixTerrainMeshes
{
    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi == null)
        {
            Debug.LogError("TerrainDataInfo not found in J2.unity!");
            return;
        }

        List<string> lines = new List<string>();
        lines.Add("=== FIXING ALL 768 sub_Terrain MESH ASSIGNMENTS ===");

        int fixedCount = 0;
        int missingAssets = 0;

        for (int i = 0; i < tdi.transform.childCount; i++)
        {
            var child = tdi.transform.GetChild(i);
            var mf = child.GetComponent<MeshFilter>();
            var mr = child.GetComponent<MeshRenderer>();

            string meshPath = $"Assets/Mesh/{child.name}.asset";
            Mesh m = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (m != null)
            {
                if (mf != null)
                {
                    mf.sharedMesh = m;
                    fixedCount++;
                }
                if (mr != null)
                {
                    mr.lightmapIndex = tdi.LightMapIndex;
                    mr.lightmapScaleOffset = new Vector4(1, 1, 0, 0);
                }
            }
            else
            {
                missingAssets++;
                lines.Add($"Missing mesh asset: {meshPath}");
            }
        }

        lines.Add($"Fixed {fixedCount} GameObjects! Missing assets: {missingAssets}");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        lines.Add("Scene saved successfully!");

        File.WriteAllLines("Temp/fix_terrain_meshes.txt", lines.ToArray());
        Debug.Log($"FixTerrainMeshes completed: fixed={fixedCount}, missing={missingAssets}");
    }
}
