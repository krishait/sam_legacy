using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class RenderSpawnCamera
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);

        var spawn1 = GameObject.Find("shamochushengdian_01");
        if (spawn1 == null)
        {
            Debug.LogError("shamochushengdian_01 not found!");
            return;
        }

        Vector3 spawnPos = spawn1.transform.position;
        Debug.Log("Spawn Pos: " + spawnPos);

        // Let's create a camera looking around spawn1
        GameObject camGo = new GameObject("TestSpawnCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 50f;

        // In the screenshot, the player is looking at the curved wall, sand on the floor, pillars in the background
        // Let's try a few positions around spawnPos
        Vector3[] testPositions = new Vector3[] {
            spawnPos + new Vector3(0, 10, -20),
            spawnPos + new Vector3(0, 5, -15),
            spawnPos + new Vector3(10, 8, -25),
            spawnPos + new Vector3(-10, 8, -25),
            spawnPos + new Vector3(0, 15, -30)
        };

        for (int i = 0; i < testPositions.Length; i++)
        {
            camGo.transform.position = testPositions[i];
            camGo.transform.LookAt(spawnPos + new Vector3(0, 1, 0));

            RenderTexture rt = new RenderTexture(1024, 768, 24);
            cam.targetTexture = rt;
            cam.Render();

            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(1024, 768, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1024, 768), 0, 0);
            tex.Apply();

            File.WriteAllBytes($"Temp/spawn_view_{i}.png", tex.EncodeToPNG());
            cam.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }

        Object.DestroyImmediate(camGo);
        Debug.Log("RenderSpawnCamera completed! Saved views to Temp/spawn_view_*.png");
    }
}
