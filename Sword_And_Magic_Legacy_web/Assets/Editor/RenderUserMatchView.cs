using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class RenderUserMatchView
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        // Player spawn point shamochushengdian_01 is at (-62.66, 28.79, -188.99)
        // shamochushengdian_02 is at (-88.94, 52.68, -215.44)
        // Let's place camera standing on the spawn platform looking across the tiles towards the sand edge
        GameObject camGo = new GameObject("MatchCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 45f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 500f;

        // Position: looking slightly down at the platform tiles towards the sand
        Vector3 pos = new Vector3(-88.5f, 32f, -198f);
        camGo.transform.position = pos;
        camGo.transform.rotation = Quaternion.Euler(25f, 35f, 0f);

        RenderCam(cam, "Temp/UserMatch_View1.png", 1280, 720);

        // Try another angle: looking towards the curved wall / arch
        camGo.transform.position = new Vector3(-92f, 33f, -202f);
        camGo.transform.rotation = Quaternion.Euler(20f, 60f, 0f);
        RenderCam(cam, "Temp/UserMatch_View2.png", 1280, 720);

        // Try third angle: closer to spawn
        camGo.transform.position = new Vector3(-75f, 31f, -195f);
        camGo.transform.rotation = Quaternion.Euler(22f, 20f, 0f);
        RenderCam(cam, "Temp/UserMatch_View3.png", 1280, 720);

        Object.DestroyImmediate(camGo);
        Debug.Log("RenderUserMatchView completed!");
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
    }
}
