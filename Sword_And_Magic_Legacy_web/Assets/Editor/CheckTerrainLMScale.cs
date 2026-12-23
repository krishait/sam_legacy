using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class CheckTerrainLMScale {
    // [MenuItem removed by user request]

    public static void Run() {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        var tdi = UnityEngine.Object.FindAnyObjectByType<TerrainDataInfo>();
        if (tdi != null) {
            Debug.Log("Total children: " + tdi.transform.childCount);
            for (int i = 0; i < Mathf.Min(10, tdi.transform.childCount); i++) {
                var r = tdi.transform.GetChild(i).GetComponent<MeshRenderer>();
                Debug.Log(string.Format("Child {0} '{1}': lmIdx={2}, scaleOffset={3}",
                    i, r.name, r.lightmapIndex, r.lightmapScaleOffset));
            }
        }
    }
}
