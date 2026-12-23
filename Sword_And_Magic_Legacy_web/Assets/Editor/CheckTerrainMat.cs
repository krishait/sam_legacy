using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class CheckTerrainMat {
    // [MenuItem removed by user request]

    public static void Run() {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = UnityEngine.Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi != null) {
            var r = tdi.transform.GetChild(0).GetComponent<MeshRenderer>();
            var m = r.sharedMaterial;
            Debug.Log("Mat name: " + m.name + ", shader: " + m.shader.name);
            var names = m.GetTexturePropertyNames();
            foreach (var n in names) {
                var t = m.GetTexture(n);
                Debug.Log(string.Format("  Tex prop '{0}': {1}", n, t != null ? t.name : "null"));
            }
        }
    }
}
