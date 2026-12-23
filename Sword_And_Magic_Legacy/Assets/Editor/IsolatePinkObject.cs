// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using System.IO;

public class IsolatePinkObject
{
    public static void Run()
    {
        var all = Object.FindObjectsOfType<Renderer>();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== ISOLATE PINK OBJECT ===");

        // Let's find weapon_pian specifically
        foreach (var r in all)
        {
            if (r.name.Contains("weapon_pian"))
            {
                sb.AppendLine("Disabling " + r.name + " (" + r.GetType().Name + ")");
                r.enabled = false;
            }
        }

        File.WriteAllText("Temp/isolate_pink.txt", sb.ToString());
        ScreenCapture.CaptureScreenshot("Temp/screenshot_without_weapon_pian.png");
        Debug.Log("Captured Temp/screenshot_without_weapon_pian.png");
    }
}
