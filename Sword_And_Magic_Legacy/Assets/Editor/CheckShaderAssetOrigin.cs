using System.IO;
using UnityEngine;
using UnityEditor;

public class CheckShaderAssetOrigin
{
    public static void Run()
    {
        Shader sBundle = null;
        if (UERoot.s_ShaderBundle != null)
        {
            sBundle = UERoot.s_ShaderBundle.LoadAsset<Shader>("scene_sky_surround.shader");
        }

        Shader sFind = Shader.Find("UE/Scene/Sky_Surround");
        string pathFind = sFind != null ? AssetDatabase.GetAssetPath(sFind) : "null";

        string info = string.Format("Shader.Find('UE/Scene/Sky_Surround'): path='{0}', isSupported={1}\n",
            pathFind, sFind != null && sFind.isSupported);

        if (sBundle != null)
        {
            info += string.Format("Bundle shader: name='{0}', isSupported={1}\n",
                sBundle.name, sBundle.isSupported);
        }
        else
        {
            info += "UERoot.s_ShaderBundle is null or shader not found in it\n";
        }

        // Check SurroundFront in active scene
        GameObject go = GameObject.Find("SurroundFront");
        if (go != null)
        {
            Renderer r = go.GetComponent<Renderer>();
            Material m = r.sharedMaterial;
            if (m != null && m.shader != null)
            {
                info += string.Format("SurroundFront.mat.shader: name='{0}', path='{1}', isSupported={2}\n",
                    m.shader.name, AssetDatabase.GetAssetPath(m.shader), m.shader.isSupported);
            }
        }
        else
        {
            info += "SurroundFront GameObject not in active scene\n";
        }

        File.WriteAllText("Temp/shader_origin.txt", info);
        Debug.Log(info);
    }
}
