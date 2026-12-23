using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Text;

public class FindJ2Platform {
    // [MenuItem removed by user request]

    public static void Run() {
        EditorSceneManager.OpenScene("Assets/bundleresources/MapRes/J2/J2.unity", OpenSceneMode.Single);
        StringBuilder sb = new StringBuilder();
        var gos = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
        foreach (var g in gos) {
            if (g.name.StartsWith("j2_zujian") || g.name.StartsWith("J2_zujian") || g.name.Contains("tai") || g.name.Contains("platform")) {
                sb.AppendLine(string.Format("'{0}' pos={1} rot={2} scale={3}", g.name, g.transform.position, g.transform.rotation.eulerAngles, g.transform.localScale));
            }
        }
        File.WriteAllText("Temp/J2_Platforms.txt", sb.ToString());
        Debug.Log("Saved Temp/J2_Platforms.txt, count=" + gos.Length);
    }
}
