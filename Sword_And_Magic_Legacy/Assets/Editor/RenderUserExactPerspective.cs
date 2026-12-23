using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class RenderUserExactPerspective
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        GameObject camGo = new GameObject("UserMatchCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 50f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 600f;

        // In media_1791232873946.jpg:
        // The character is standing on the sand dune.
        // Arena circle is slightly visible in the background on the upper-mid-left.
        // The gate arches are in the background center.
        // The camera is looking roughly North-East (towards Z+ and X+).
        // Let's test 3 vantage points:
        
        // Point A:
        camGo.transform.position = new Vector3(-35f, 6.5f, 32f);
        camGo.transform.rotation = Quaternion.Euler(14f, 50f, 0f);
        RenderCam(cam, "Temp/UserMatch_ExactA.png");

        // Point B:
        camGo.transform.position = new Vector3(-30f, 6f, 35f);
        camGo.transform.rotation = Quaternion.Euler(15f, 55f, 0f);
        RenderCam(cam, "Temp/UserMatch_ExactB.png");

        // Point C:
        camGo.transform.position = new Vector3(-25f, 5.5f, 38f);
        camGo.transform.rotation = Quaternion.Euler(13f, 45f, 0f);
        RenderCam(cam, "Temp/UserMatch_ExactC.png");

        Object.DestroyImmediate(camGo);
        Debug.Log("RenderUserExactPerspective done!");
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
