// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class InspectLivePlayer
{
    public static void Run()
    {
        List<string> lines = new List<string>();
        lines.Add("=== INSPECT LIVE PLAYER RENDERERS ===");

        var allRends = Object.FindObjectsOfType<Renderer>();
        lines.Add("Total scene renderers: " + allRends.Length);

        foreach (var r in allRends)
        {
            if (r == null) continue;
            string path = r.gameObject.name;
            Transform t = r.transform.parent;
            while (t != null)
            {
                path = t.name + "/" + path;
                t = t.parent;
            }

            if (!path.ToLower().Contains("player") && !path.ToLower().Contains("weapon") && !path.ToLower().Contains("pian") && !path.ToLower().Contains("fs_"))
            {
                continue;
            }

            lines.Add(string.Format("\nRENDERER: '{0}' ({1}, layer={2}, enabled={3})", path, r.GetType().Name, r.gameObject.layer, r.enabled));
            if (r.sharedMaterials != null)
            {
                for (int i = 0; i < r.sharedMaterials.Length; i++)
                {
                    Material m = r.sharedMaterials[i];
                    if (m == null)
                    {
                        lines.Add(string.Format("  Mat[{0}]: NULL", i));
                        continue;
                    }
                    Shader s = m.shader;
                    lines.Add(string.Format("  Mat[{0}] '{1}': Shader '{2}' (supp={3}, internalError={4})",
                        i, m.name, s != null ? s.name : "null", s != null && s.isSupported, s != null && s.name == "Hidden/InternalErrorShader"));
                    
                    if (m.HasProperty("_MainTex"))
                        lines.Add("    _MainTex: " + (m.mainTexture != null ? m.mainTexture.name : "null"));
                    if (m.HasProperty("_TintColor"))
                        lines.Add("    _TintColor: " + m.GetColor("_TintColor"));
                    if (m.HasProperty("_tintColor"))
                        lines.Add("    _tintColor: " + m.GetColor("_tintColor"));
                    if (m.HasProperty("_Color"))
                        lines.Add("    _Color: " + m.GetColor("_Color"));
                }
            }
        }

        File.WriteAllLines("Temp/live_player_dump.txt", lines.ToArray());
        Debug.Log("Live player dump written to Temp/live_player_dump.txt");
    }
}
