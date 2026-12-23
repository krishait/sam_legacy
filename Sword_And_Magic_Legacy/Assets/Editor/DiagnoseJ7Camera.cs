// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Text;

[InitializeOnLoad]
public static class DiagnoseJ7Camera
{
    static DiagnoseJ7Camera()
    {
        EditorApplication.update += Check;
    }

    private static void Check()
    {
        string trigger = "Temp/diagnose_cam.trigger";
        if (File.Exists(trigger))
        {
            try { File.Delete(trigger); } catch {}
            Run();
        }
    }

    private static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J7/J7.unity", OpenSceneMode.Single);
        var holder = Object.FindAnyObjectByType<MapLightmapHolder>();
        if (holder != null) holder.Apply();

        var camGo = GameObject.Find("MainCamera");
        Camera cam = camGo != null ? camGo.GetComponent<Camera>() : null;
        if (cam == null)
        {
            Debug.LogError("No camera");
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== DIAGNOSE J7 CAMERA & OBJECTS ===");
        sb.AppendLine("Cam Pos: " + cam.transform.position + ", Rot: " + cam.transform.eulerAngles);

        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);
        var renderers = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
        int visibleCount = 0;

        foreach (var r in renderers)
        {
            if (GeometryUtility.TestPlanesAABB(planes, r.bounds))
            {
                visibleCount++;
                if (visibleCount <= 25)
                {
                    var mat = r.sharedMaterial;
                    string shaderName = mat != null ? mat.shader.name : "null";
                    string lmapIndex = r.lightmapIndex.ToString();
                    string lmapST = r.lightmapScaleOffset.ToString();
                    sb.AppendLine(string.Format("Visible[{0}]: '{1}', Shader='{2}', LM_Index={3}, LM_ST={4}",
                        visibleCount, r.gameObject.name, shaderName, lmapIndex, lmapST));
                }
            }
        }

        sb.AppendLine("Total Visible Renderers: " + visibleCount);
        File.WriteAllText("Temp/diagnose_cam_result.txt", sb.ToString());
        Debug.Log(sb.ToString());
    }
}
