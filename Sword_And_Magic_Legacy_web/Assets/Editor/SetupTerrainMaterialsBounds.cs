using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class SetupTerrainMaterialsBounds
{
    public static void Run()
    {
        Dictionary<string, Vector4> boundsMap = new Dictionary<string, Vector4>()
        {
            { "Terrain_material_0", new Vector4(-128, -128, 256, 256) }, // J7
            { "Terrain_material_1", new Vector4(-256, -128, 512, 256) }, // J6
            { "Terrain_material_2", new Vector4(-192, -256, 384, 512) }, // J3
            { "Terrain_material_3", new Vector4(-192, -192, 384, 384) }, // J20
            { "terrain_material_4", new Vector4(-192, -256, 384, 512) }, // J2
            { "Terrain_material_6", new Vector4(-192, -192, 384, 384) }, // J18
            { "Terrain_material_7", new Vector4(-192, -192, 384, 384) }, // J17
            { "Terrain_material_8", new Vector4(-128, -128, 256, 256) }, // J16
            { "Terrain_material_10", new Vector4(-256, -192, 512, 384) }, // J12
            { "Terrain_material_11", new Vector4(-256, -256, 512, 512) }, // J10
        };

        List<string> logs = new List<string>();
        foreach (var kv in boundsMap)
        {
            string matPath = $"Assets/Material/{kv.Key}.mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (m != null)
            {
                m.SetVector("_TerrainBounds", kv.Value);
                EditorUtility.SetDirty(m);
                logs.Add($"Updated {kv.Key} with bounds {kv.Value}");
            }
            else
            {
                logs.Add($"Material not found: {matPath}");
            }
        }

        AssetDatabase.SaveAssets();
        File.WriteAllLines("Temp/setup_materials_bounds.txt", logs.ToArray());
        Debug.Log("SetupTerrainMaterialsBounds complete!");
    }
}
