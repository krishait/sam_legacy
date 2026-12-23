using UnityEngine;
using UnityEditor;
using System.IO;

public class TestFaceOnWeaponPian
{
    public static void Run()
    {
        string prefabPath = "Assets/bundleresources/effect/weapon_shengji/prefabs/MoDaoShiWuQi_16.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        GameObject inst = Object.Instantiate(prefab);

        Transform t = inst.transform.Find("GameObject/weapon_pian");
        MeshRenderer mr = t.GetComponent<MeshRenderer>();
        MeshFilter mf = t.GetComponent<MeshFilter>();

        // Create Camera looking directly at the face of the quad
        GameObject camGo = new GameObject("FaceCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        // The normal of the quad is along local Z or Y:
        cam.transform.position = t.position + t.TransformDirection(Vector3.forward * 1.5f);
        cam.transform.LookAt(t.position, t.up);

        RenderTexture rt = new RenderTexture(256, 256, 24);
        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(256, 256, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 256, 256), 0, 0);
        tex.Apply();
        RenderTexture.active = null;

        File.WriteAllBytes("Temp/test_face_on.png", tex.EncodeToPNG());

        // Test with different cameras: e.g. look along local up
        cam.transform.position = t.position + t.TransformDirection(Vector3.up * 1.5f);
        cam.transform.LookAt(t.position, Vector3.forward);
        cam.Render();
        RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, 256, 256), 0, 0);
        tex.Apply();
        RenderTexture.active = null;
        File.WriteAllBytes("Temp/test_face_on_up.png", tex.EncodeToPNG());

        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(camGo);
        Object.DestroyImmediate(inst);
        Debug.Log("Face on test rendered.");
    }
}
