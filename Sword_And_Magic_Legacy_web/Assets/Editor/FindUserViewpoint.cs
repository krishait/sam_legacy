// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;

public class FindUserViewpoint
{
    public static void Run()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "J2")
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== FIND USER VIEWPOINT ===");

        // Search for all GameObjects that might be the green spider/bug mobs
        var allGOs = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        sb.AppendLine("Total GOs: " + allGOs.Length);

        // Also check DynamicBuilding children
        var dyn = GameObject.Find("DynamicBuilding");
        if (dyn != null)
        {
            sb.AppendLine("DynamicBuilding child count: " + dyn.transform.childCount);
            for (int i = 0; i < dyn.transform.childCount; i++)
            {
                var c = dyn.transform.GetChild(i);
                sb.AppendLine(string.Format("  DynChild: '{0}' pos={1} active={2}", c.name, c.position, c.gameObject.activeSelf));
            }
        }

        // Check Effect children
        var fx = GameObject.Find("Effect");
        if (fx != null)
        {
            sb.AppendLine("Effect child count: " + fx.transform.childCount);
            for (int i = 0; i < Mathf.Min(fx.transform.childCount, 30); i++)
            {
                var c = fx.transform.GetChild(i);
                sb.AppendLine(string.Format("  FxChild: '{0}' pos={1} active={2}", c.name, c.position, c.gameObject.activeSelf));
            }
        }

        // Check if there are any gizmos or spawn points or triggers
        var edit = GameObject.Find("EditScript");
        if (edit != null)
        {
            sb.AppendLine("EditScript child count: " + edit.transform.childCount);
            for (int i = 0; i < edit.transform.childCount; i++)
            {
                var c = edit.transform.GetChild(i);
                sb.AppendLine(string.Format("  EditChild: '{0}' pos={1} active={2}", c.name, c.position, c.gameObject.activeSelf));
            }
        }

        // Let's render the entire terrain from top down to see where shadows are!
        GameObject camGo = GameObject.Find("TopDownCam");
        if (camGo == null) camGo = new GameObject("TopDownCam");
        Camera cam = camGo.GetComponent<Camera>();
        if (cam == null) cam = camGo.AddComponent<Camera>();
        cam.transform.position = new Vector3(0, 300, 0);
        cam.transform.rotation = Quaternion.Euler(90, 0, 0);
        cam.orthographic = true;
        cam.orthographicSize = 250;
        cam.nearClipPlane = 1;
        cam.farClipPlane = 1000;
        cam.clearFlags = CameraClearFlags.Color;
        cam.backgroundColor = Color.black;

        RenderCam(cam, "Temp/J2_TopDown_FullMap.png", 2048, 2048);

        File.WriteAllText("Temp/UserViewpointDiagnostic.txt", sb.ToString());
        Debug.Log("[FindUserViewpoint] Done!");
    }

    private static void RenderCam(Camera cam, string path, int w, int h)
    {
        RenderTexture rt = RenderTexture.GetTemporary(w, h, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        cam.targetTexture = null;
        RenderTexture.ReleaseTemporary(rt);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Debug.Log("Saved " + path);
    }
}
