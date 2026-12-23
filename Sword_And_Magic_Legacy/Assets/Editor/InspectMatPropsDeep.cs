// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
using System.IO;
using System.Collections.Generic;
using UnityEngine;

public class InspectMatPropsDeep
{
    public static void Run()
    {
        List<string> lines = new List<string>();
        lines.Add("=== MATERIAL PROPERTY COMPARISON ===");

        Renderer[] allRends = Object.FindObjectsOfType<Renderer>();
        foreach (var r in allRends)
        {
            if (r.name == "SurroundFront" || r.name == "SurroundBack" || r.name == "j5_waiyuanhuan" || r.name == "j5_xiadiban")
            {
                lines.Add("\n--- Renderer: " + r.name + " ---");
                foreach (var m in r.sharedMaterials)
                {
                    if (m == null) continue;
                    lines.Add(string.Format("Mat: {0}, shader: {1}", m.name, m.shader != null ? m.shader.name : "null"));
                    Shader s = m.shader;
                    if (s != null)
                    {
                        int propCount = s.GetPropertyCount();
                        for (int i = 0; i < propCount; i++)
                        {
                            string pName = s.GetPropertyName(i);
                            var pType = s.GetPropertyType(i);
                            string val = "";
                            if (pType == UnityEngine.Rendering.ShaderPropertyType.Texture)
                            {
                                Texture t = m.GetTexture(pName);
                                val = t != null ? t.name + " (" + t.GetType().Name + ")" : "null";
                            }
                            else if (pType == UnityEngine.Rendering.ShaderPropertyType.Color)
                            {
                                val = m.GetColor(pName).ToString();
                            }
                            else if (pType == UnityEngine.Rendering.ShaderPropertyType.Float || pType == UnityEngine.Rendering.ShaderPropertyType.Range)
                            {
                                val = m.GetFloat(pName).ToString();
                            }
                            else if (pType == UnityEngine.Rendering.ShaderPropertyType.Vector)
                            {
                                val = m.GetVector(pName).ToString();
                            }
                            lines.Add(string.Format("  [{0}] {1} = {2}", pType, pName, val));
                        }
                    }
                }
            }
        }

        File.WriteAllLines("Temp/mat_props_deep.txt", lines.ToArray());
        Debug.Log("Wrote Temp/mat_props_deep.txt");
    }
}
