using UnityEngine;
using UnityEditor;
using System.IO;

public class InspectPrefabParticles
{
    public static void Run()
    {
        string prefabPath = "Assets/bundleresources/effect/weapon_shengji/prefabs/MoDaoShiWuQi_16.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        GameObject inst = Object.Instantiate(prefab);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== INSPECT PREFAB PARTICLES ===");
        var psList = inst.GetComponentsInChildren<ParticleSystem>(true);
        foreach (var ps in psList)
        {
            var psr = ps.GetComponent<ParticleSystemRenderer>();
            sb.AppendLine(string.Format("PS: '{0}' trailsEnabled={1}, renderMode={2}, matCount={3}",
                ps.name, ps.trails.enabled, psr.renderMode, psr.sharedMaterials.Length));
            for (int i = 0; i < psr.sharedMaterials.Length; i++)
            {
                var m = psr.sharedMaterials[i];
                sb.AppendLine(string.Format("   Mat[{0}]: {1} (shader: {2})",
                    i, m != null ? m.name : "NULL", m != null && m.shader != null ? m.shader.name : "null"));
            }
        }

        Object.DestroyImmediate(inst);
        File.WriteAllText("Temp/prefab_particles.txt", sb.ToString());
        Debug.Log("Wrote Temp/prefab_particles.txt");
    }
}
