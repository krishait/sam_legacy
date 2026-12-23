using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class InspectIndividualTerrainAssets
{
    public static void Run()
    {
        List<string> lines = new List<string>();
        lines.Add("=== CHECKING ALL 768 sub_Terrain MESH ASSETS ===");

        int missing = 0;
        int found = 0;
        for (int i = 0; i < 768; i++)
        {
            string path = $"Assets/Mesh/sub_Terrain{i}.asset";
            Mesh m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (m != null)
            {
                found++;
            }
            else
            {
                missing++;
                if (missing <= 10) lines.Add($"Missing: {path}");
            }
        }

        lines.Add($"Total found: {found}, Total missing: {missing}");

        File.WriteAllLines("Temp/individual_terrain_assets.txt", lines.ToArray());
        Debug.Log($"InspectIndividualTerrainAssets done: found={found}, missing={missing}");
    }
}
