using UnityEngine;
using UnityEditor;
using System.IO;

[InitializeOnLoad]
public class InspectPadVoice
{
    static InspectPadVoice()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        if (File.Exists("Temp/inspect_pad_voice.trigger"))
        {
            try { File.Delete("Temp/inspect_pad_voice.trigger"); } catch {}
            Run();
        }
    }

    public static void Run()
    {
        Debug.Log("=== InspectPadVoice START ===");
        var phonePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/bundleresources/interface/dialog/phone/DlgMain.prefab");
        var padPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/bundleresources/interface/dialog/pad/DlgMain.prefab");

        Inspect(phonePrefab, "PHONE");
        Inspect(padPrefab, "PAD");
        Debug.Log("=== InspectPadVoice END ===");
    }

    private static void Inspect(GameObject prefab, string label)
    {
        if (prefab == null)
        {
            Debug.LogError(label + " prefab is null!");
            return;
        }

        GameObject go = Object.Instantiate(prefab);
        go.name = label + "_DlgMain_Test";

        try
        {
            var dlgMain = go.GetComponent<DlgMain>();
            if (dlgMain != null)
            {
                dlgMain.Create();
                Debug.LogFormat("{0}: after Create(), dlgMain.GetDialog<DlgMainSendVoice>() = {1}",
                    label, dlgMain.GetDialog<DlgMainSendVoice>() != null ? dlgMain.GetDialog<DlgMainSendVoice>().name : "NULL");
                
                var childVoice = dlgMain.GetDialog<DlgMainSendVoice>();
                if (childVoice != null)
                {
                    Debug.LogFormat("{0}: childVoice.gameObject.activeInHierarchy={1}, activeSelf={2}",
                        label, childVoice.gameObject.activeInHierarchy, childVoice.gameObject.activeSelf);
                    
                    // Call childVoice.Show(true)
                    childVoice.Show(true);
                    Debug.LogFormat("{0}: after childVoice.Show(true), activeInHierarchy={1}, activeSelf={2}",
                        label, childVoice.gameObject.activeInHierarchy, childVoice.gameObject.activeSelf);
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogException(ex);
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }
}
