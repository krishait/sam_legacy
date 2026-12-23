using UnityEngine;
using UnityEditor;
using System.IO;

public class TestFixParticleSlot
{
    public static void Run()
    {
        string prefabPath = "Assets/bundleresources/effect/weapon_shengji/prefabs/MoDaoShiWuQi_16.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        GameObject inst = Object.Instantiate(prefab);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== TESTING FIX PARTICLE SLOT ===");

        var psList = inst.GetComponentsInChildren<ParticleSystem>(true);
        foreach (var ps in psList)
        {
            var psr = ps.GetComponent<ParticleSystemRenderer>();
            sb.AppendLine("BEFORE: " + ps.name + " count=" + psr.sharedMaterials.Length);

            // Test 1: trim
            psr.sharedMaterials = new Material[] { psr.sharedMaterials[0] };
            sb.AppendLine("AFTER TRIM: count=" + psr.sharedMaterials.Length);

            // Test 2: if it's still > 1, fill with slot 0
            if (psr.sharedMaterials.Length > 1 && psr.sharedMaterials[1] == null)
            {
                var copy = psr.sharedMaterials;
                copy[1] = copy[0];
                psr.sharedMaterials = copy;
                sb.AppendLine("AFTER FILL: count=" + psr.sharedMaterials.Length + " mat1=" + (psr.sharedMaterials[1] != null ? psr.sharedMaterials[1].name : "null"));
            }
        }

        Object.DestroyImmediate(inst);
        File.WriteAllText("Temp/test_fix_particle_slot.txt", sb.ToString());
        Debug.Log("Wrote Temp/test_fix_particle_slot.txt");
    }
}
