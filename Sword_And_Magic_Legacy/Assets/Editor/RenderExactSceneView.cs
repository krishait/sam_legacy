using UnityEngine;
using UnityEditor;
using System.IO;

public class RenderExactSceneView
{
    public static void Run()
    {
        var sv = SceneView.lastActiveSceneView;
        if (sv == null)
        {
            Debug.LogError("No SceneView found!");
            return;
        }

        Vector3 camPos = sv.pivot - sv.rotation * Vector3.forward * sv.size;
        Quaternion camRot = sv.rotation;

        GameObject go = GameObject.Find("ExactCam");
        if (go == null) go = new GameObject("ExactCam");
        Camera cam = go.GetComponent<Camera>();
        if (cam == null) cam = go.AddComponent<Camera>();

        cam.transform.position = camPos;
        cam.transform.rotation = camRot;
        cam.fieldOfView = 60f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;
        cam.clearFlags = CameraClearFlags.Skybox;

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

        File.WriteAllBytes("Temp/SceneView_Exact_Render.png", tex.EncodeToPNG());
        Debug.Log("Exact SceneView render saved to Temp/SceneView_Exact_Render.png! Pos=" + camPos + " Rot=" + camRot.eulerAngles);
    }
}
