using UnityEngine;
using UnityEditor;
using System.IO;

[InitializeOnLoad]
public class RenderMountWingPreview
{
    static RenderMountWingPreview()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        string trigger = "Temp/render_previews.trigger";
        if (File.Exists(trigger))
        {
            try { File.Delete(trigger); } catch {}
            RenderAllPreviews();
        }
    }

    // [MenuItem removed by user request]

    public static void RenderAllPreviews()
    {
        RenderAssetPreview("Assets/bundleresources/model/npc/wing/meiguichibang/MeiGuiChiBang_MengPi_Android.prefab", "Temp/preview_rose_wings.png", new Vector3(0, 180, 0));
        RenderAssetPreview("Assets/bundleresources/model/npc/groundmount/longzuoqi/LongZuoQi_BianSe_MengPi_Android.prefab", "Temp/preview_dragon.png", new Vector3(15, 145, 0));
        RenderAssetPreview("Assets/bundleresources/model/npc/groundmount/menghuanzuoqi/MengHuanZuoQiBianSe_MengPi_Android.prefab", "Temp/preview_stag.png", new Vector3(15, 145, 0));
        RenderAssetPreview("Assets/bundleresources/model/npc/groundmount/mengmaxiangzuoqi/MengMaXiangZuoQiBianSe_MengPi_Android.prefab", "Temp/preview_mammoth.png", new Vector3(15, 145, 0));
        RenderAssetPreview("Assets/bundleresources/model/npc/groundmount/zuojijixiexiezi/ZuoJiJiXieXieZiTouMing_MengPi_Android.prefab", "Temp/preview_scorpion.png", new Vector3(25, 145, 0));
        Debug.Log("[RenderMountWingPreview] All previews rendered successfully to Temp/");
    }

    private static void RenderAssetPreview(string prefabPath, string outputPath, Vector3 modelRot)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null)
        {
            Debug.LogError("Failed to load prefab at " + prefabPath);
            return;
        }

        GameObject inst = Object.Instantiate(prefab);
        SkinnedMeshRenderer smr = inst.GetComponentInChildren<SkinnedMeshRenderer>();
        if (smr == null || smr.sharedMesh == null)
        {
            Debug.LogError("No SMR or sharedMesh on " + prefabPath);
            Object.DestroyImmediate(inst);
            return;
        }

        // Create a temporary static GameObject to render the mesh without needing bones
        GameObject renderObj = new GameObject("RenderObj");
        renderObj.transform.position = Vector3.zero;
        renderObj.transform.rotation = Quaternion.Euler(modelRot);
        MeshFilter mf = renderObj.AddComponent<MeshFilter>();
        Mesh meshToUse = smr.sharedMesh;
        Mesh bakedMesh = null;
        bool hasValidBones = false;
        if (smr.bones != null && smr.bones.Length > 0)
        {
            foreach (var bone in smr.bones)
            {
                if (bone != null) { hasValidBones = true; break; }
            }
        }

        if (hasValidBones)
        {
            bakedMesh = new Mesh();
            smr.BakeMesh(bakedMesh);
            meshToUse = bakedMesh;
        }

        mf.sharedMesh = meshToUse;
        MeshRenderer mr = renderObj.AddComponent<MeshRenderer>();
        mr.sharedMaterials = smr.sharedMaterials;

        meshToUse.RecalculateBounds();
        Bounds b = meshToUse.bounds;
        Debug.Log($"[{prefab.name}] hasValidBones: {hasValidBones}, bounds center: {b.center}, size: {b.size}");

        GameObject camGo = new GameObject("PreviewCam");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.12f, 0.18f, 1f);
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 100f;

        float maxDim = Mathf.Max(b.size.x, b.size.y, b.size.z);
        if (maxDim < 0.1f) maxDim = 1.0f;
        float dist = maxDim * 2.0f;
        cam.transform.position = b.center + new Vector3(0, b.size.y * 0.2f, -dist);
        cam.transform.LookAt(b.center);

        GameObject lightGo = new GameObject("PreviewLight");
        Light light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = Color.white;
        light.intensity = 1.0f;
        lightGo.transform.rotation = Quaternion.Euler(50, -30, 0);

        RenderTexture rt = new RenderTexture(512, 512, 24);
        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(512, 512, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 512, 512), 0, 0);
        tex.Apply();

        byte[] bytes = tex.EncodeToPNG();
        File.WriteAllBytes(outputPath, bytes);

        cam.targetTexture = null;
        RenderTexture.active = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(camGo);
        Object.DestroyImmediate(lightGo);
        if (bakedMesh != null) Object.DestroyImmediate(bakedMesh);
        Object.DestroyImmediate(renderObj);
        Object.DestroyImmediate(inst);
    }
}
