using UnityEngine;
using UnityEditor;
using System.IO;

[InitializeOnLoad]
public class CheckDungeonMat
{
    static CheckDungeonMat()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        if (File.Exists("Temp/check_dungeon_mat.trigger"))
        {
            try { File.Delete("Temp/check_dungeon_mat.trigger"); } catch {}
            Run();
        }
    }

    public static void Run()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/DungeonMat.mat");
        if (mat != null)
        {
            Debug.Log("DungeonMat shader: " + (mat.shader != null ? mat.shader.name : "null"));
            var aTex = mat.GetTexture("_AlphaTex");
            Debug.Log("DungeonMat _AlphaTex: " + (aTex != null ? aTex.name : "null"));
            var mTex = mat.GetTexture("_MainTex");
            Debug.Log("DungeonMat _MainTex: " + (mTex != null ? mTex.name : "null"));
        }
        else
        {
            Debug.Log("DungeonMat not found!");
        }
    }
}
