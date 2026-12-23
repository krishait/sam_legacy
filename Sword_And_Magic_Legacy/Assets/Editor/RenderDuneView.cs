using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class RenderDuneView
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        GameObject camGo = new GameObject("DuneCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 55f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 600f;

        Vector3 basePos = new Vector3(25.54f, 13.37f, 60.37f);

        // Angle 1: looking around in different yaw angles from (25.54, 13.37, 60.37)
        camGo.transform.position = basePos;
        camGo.transform.rotation = Quaternion.Euler(40f, 100f, 0f);
        RenderCam(cam, "Temp/Dune_Yaw100.png");

        camGo.transform.rotation = Quaternion.Euler(40f, 160f, 0f);
        RenderCam(cam, "Temp/Dune_Yaw160.png");

        camGo.transform.rotation = Quaternion.Euler(40f, 220f, 0f);
        RenderCam(cam, "Temp/Dune_Yaw220.png");

        camGo.transform.rotation = Quaternion.Euler(40f, 280f, 0f);
        RenderCam(cam, "Temp/Dune_Yaw280.png");

        Object.DestroyImmediate(camGo);
        Debug.Log("RenderDuneView finished!");
    }

    private static void RenderCam(Camera cam, string path)
    {
        RenderTexture rt = RenderTexture.GetTemporary(1280, 720, 24);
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
