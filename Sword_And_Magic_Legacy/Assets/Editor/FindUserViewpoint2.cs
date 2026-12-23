using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class FindUserViewpoint2
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        GameObject camGo = new GameObject("TestUserCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 50f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 600f;

        // Arena is at Z ~ -145. Let's look FROM south towards arena:
        camGo.transform.position = new Vector3(-20f, 15f, -165f);
        camGo.transform.LookAt(new Vector3(-20f, 25f, -135f));
        RenderCam(cam, "Temp/UserPos_1.png");

        camGo.transform.position = new Vector3(0f, 15f, -170f);
        camGo.transform.LookAt(new Vector3(-20f, 25f, -135f));
        RenderCam(cam, "Temp/UserPos_2.png");

        // Look FROM north towards arena:
        camGo.transform.position = new Vector3(-20f, 15f, -110f);
        camGo.transform.LookAt(new Vector3(-20f, 25f, -140f));
        RenderCam(cam, "Temp/UserPos_3.png");

        // Higher overview of arena and sand:
        camGo.transform.position = new Vector3(-20f, 50f, -180f);
        camGo.transform.LookAt(new Vector3(-20f, 25f, -140f));
        RenderCam(cam, "Temp/UserPos_4.png");

        Object.DestroyImmediate(camGo);
        Debug.Log("FindUserViewpoint2 updated!");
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
