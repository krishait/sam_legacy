using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class FindExactUserCam
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        GameObject camGo = new GameObject("ExactUserCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 50f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 600f;

        // In user screenshot:
        // The arena circular ground is slightly to the left/front in the background.
        // Behind the arena is the gate with 3 arch doors.
        // To the right in the background are desert rock mesas/cliffs.
        // The camera is looking roughly North-East or East.
        // Let's test a few camera positions:
        
        // Cam 1: (-60, 8, 40), looking towards (-10, 15, 60)
        camGo.transform.position = new Vector3(-60f, 9f, 40f);
        camGo.transform.LookAt(new Vector3(-10f, 16f, 60f));
        RenderCam(cam, "Temp/ExactCam_1.png");

        // Cam 2: (-70, 12, 50), looking towards (-10, 16, 60)
        camGo.transform.position = new Vector3(-70f, 13f, 50f);
        camGo.transform.LookAt(new Vector3(-10f, 16f, 60f));
        RenderCam(cam, "Temp/ExactCam_2.png");

        // Cam 3: (-50, 7, 30), looking towards (-10, 16, 60)
        camGo.transform.position = new Vector3(-50f, 8f, 30f);
        camGo.transform.LookAt(new Vector3(-10f, 16f, 60f));
        RenderCam(cam, "Temp/ExactCam_3.png");

        // Cam 4: (-80, 15, 45), looking towards (-10, 16, 60)
        camGo.transform.position = new Vector3(-80f, 16f, 45f);
        camGo.transform.LookAt(new Vector3(-10f, 16f, 60f));
        RenderCam(cam, "Temp/ExactCam_4.png");

        Object.DestroyImmediate(camGo);
        Debug.Log("FindExactUserCam done!");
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
