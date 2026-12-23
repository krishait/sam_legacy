// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;

public class InspectSceneViewShadows
{
    public static void Run()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== SCENE VIEW DIAGNOSTIC ===");
        
        var sv = SceneView.lastActiveSceneView;
        if (sv != null)
        {
            sb.AppendLine("SceneView pivot: " + sv.pivot);
            sb.AppendLine("SceneView camera pos: " + sv.camera.transform.position);
            sb.AppendLine("SceneView camera rot: " + sv.camera.transform.rotation.eulerAngles);
            sb.AppendLine("SceneView sceneLighting: " + sv.sceneLighting);
        }
        else
        {
            sb.AppendLine("SceneView.lastActiveSceneView is NULL!");
        }

        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "J2")
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
        }

        sb.AppendLine("\nActive Scene: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);

        // Quality settings
        sb.AppendLine("QualitySettings.shadows: " + QualitySettings.shadows);
        sb.AppendLine("QualitySettings.shadowDistance: " + QualitySettings.shadowDistance);

        // All active Lights
        var lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        sb.AppendLine("\nActive Lights count: " + lights.Length);
        foreach (var l in lights)
        {
            if (l.enabled && l.gameObject.activeInHierarchy)
            {
                sb.AppendLine(string.Format("Light: '{0}' ({1}), type={2}, shadows={3}, shadowStrength={4}, col={5}, intensity={6}, bakeType={7}, rot={8}",
                    l.name, l.gameObject.name, l.type, l.shadows, l.shadowStrength, l.color, l.intensity, l.lightmapBakeType, l.transform.rotation.eulerAngles));
            }
        }

        // Check Terrain renderers and material
        var tdi = Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi != null)
        {
            sb.AppendLine("\nTerrainDataInfo found. Child count: " + tdi.transform.childCount);
            sb.AppendLine("TerrainDataInfo.LightMapIndex: " + tdi.LightMapIndex);
            if (tdi.transform.childCount > 0)
            {
                var r = tdi.transform.GetChild(0).GetComponent<MeshRenderer>();
                if (r != null)
                {
                    sb.AppendLine("Terrain chunk[0] lightmapIndex: " + r.lightmapIndex);
                    sb.AppendLine("Terrain chunk[0] lightmapScaleOffset: " + r.lightmapScaleOffset);
                    sb.AppendLine("Terrain chunk[0] receiveShadows: " + r.receiveShadows);
                    sb.AppendLine("Terrain chunk[0] shadowCastingMode: " + r.shadowCastingMode);
                    sb.AppendLine("Terrain chunk[0] mat: " + (r.sharedMaterial != null ? r.sharedMaterial.name : "null"));
                    if (r.sharedMaterial != null)
                    {
                        sb.AppendLine("Terrain chunk[0] mat shader: " + r.sharedMaterial.shader.name);
                        foreach (var prop in r.sharedMaterial.GetTexturePropertyNames())
                        {
                            var tex = r.sharedMaterial.GetTexture(prop);
                            sb.AppendLine(string.Format("  Tex '{0}': {1}", prop, tex != null ? tex.name : "null"));
                        }
                    }
                }
            }
        }

        // Check LightmapSettings
        sb.AppendLine("\nLightmapSettings.lightmapsMode: " + LightmapSettings.lightmapsMode);
        sb.AppendLine("LightmapSettings.lightmaps count: " + (LightmapSettings.lightmaps != null ? LightmapSettings.lightmaps.Length : 0));
        if (LightmapSettings.lightmaps != null)
        {
            for (int i = 0; i < LightmapSettings.lightmaps.Length; i++)
            {
                var lm = LightmapSettings.lightmaps[i];
                sb.AppendLine(string.Format("  Lightmap[{0}]: light={1}, dir={2}, shadowMask={3}",
                    i, lm.lightmapColor != null ? lm.lightmapColor.name : "null",
                    lm.lightmapDir != null ? lm.lightmapDir.name : "null",
                    lm.shadowMask != null ? lm.shadowMask.name : "null"));
            }
        }

        // Raycast down from above pivot or camera to see what is below and above
        Vector3 center = sv != null ? sv.pivot : new Vector3(0, 0, 0);
        sb.AppendLine("\nChecking objects within 100m of center " + center + ":");
        var colliders = Physics.OverlapSphere(center, 100f);
        sb.AppendLine("Colliders nearby: " + colliders.Length);
        foreach (var c in colliders)
        {
            sb.AppendLine("  Collider: " + c.gameObject.name + " at " + c.transform.position);
        }

        // Find all renderers near center
        var renderers = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        sb.AppendLine("\nRenderers within 80m of center:");
        foreach (var r in renderers)
        {
            if (r.GetComponentInParent<TerrainDataInfo>() != null) continue;
            float d = Vector3.Distance(r.bounds.center, center);
            if (d < 80f)
            {
                sb.AppendLine(string.Format("  Renderer '{0}' (GO: {1}), dist={2:F1}, bounds={3}, shadowCastingMode={4}, enabled={5}",
                    r.name, r.gameObject.name, d, r.bounds, r.shadowCastingMode, r.enabled));
            }
        }

        // List root objects and special objects
        sb.AppendLine("\nRoot objects in scene:");
        foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            sb.AppendLine("  Root: " + root.name + " (active=" + root.activeSelf + ", pos=" + root.transform.position + ")");
        }

        sb.AppendLine("\nObjects containing 'shegu', 'bone', 'monster', 'spider', 'guai', 'npc':");
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string n = go.name.ToLower();
            if (n.Contains("shegu") || n.Contains("bone") || n.Contains("guai") || n.Contains("spider") || n.Contains("npc") || n.Contains("chong"))
            {
                sb.AppendLine(string.Format("  GO '{0}' active={1}, pos={2}, rot={3}", go.name, go.activeInHierarchy, go.transform.position, go.transform.rotation.eulerAngles));
            }
        }

        File.WriteAllText("Temp/SceneViewDiagnostic.txt", sb.ToString());
        Debug.Log("[InspectSceneViewShadows] Done! Written to Temp/SceneViewDiagnostic.txt");
    }
}
