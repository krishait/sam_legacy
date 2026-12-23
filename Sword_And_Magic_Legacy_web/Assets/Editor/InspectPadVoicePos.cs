using UnityEngine;
using UnityEditor;
using System.IO;

[InitializeOnLoad]
public class InspectPadVoicePos
{
    static InspectPadVoicePos()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        if (File.Exists("Temp/inspect_pos.trigger"))
        {
            try { File.Delete("Temp/inspect_pos.trigger"); } catch {}
            Run();
        }
    }

    public static void Run()
    {
        Debug.Log("=== InspectPadVoicePos START ===");
        var phonePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/bundleresources/interface/dialog/phone/DlgMain.prefab");
        var padPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/bundleresources/interface/dialog/pad/DlgMain.prefab");

        Inspect(phonePrefab, "PHONE");
        Inspect(padPrefab, "PAD");
        Debug.Log("=== InspectPadVoicePos END ===");
    }

    private static void Inspect(GameObject prefab, string label)
    {
        GameObject go = Object.Instantiate(prefab);
        go.name = label + "_Test";
        try
        {
            var voice = go.GetComponentInChildren<DlgMainSendVoice>(true);
            Transform curr = voice.transform;
            Debug.LogFormat("=== {0} Hierarchy positions ===", label);
            while (curr != null)
            {
                Debug.LogFormat("  {0}: localPos={1}, localScale={2}, worldPos={3}",
                    curr.name, curr.localPosition, curr.localScale, curr.position);
                curr = curr.parent;
            }

            // Also inspect DlgChatOutputMini
            var mini = go.GetComponentInChildren<DlgChatOutputMini>(true);
            if (mini != null)
            {
                Debug.LogFormat("  MiniChat {0}: localPos={1}, localScale={2}, worldPos={3}",
                    mini.name, mini.transform.localPosition, mini.transform.localScale, mini.transform.position);
            }
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }
}
