using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class FixAllUIShaders
{
    public static void Run()
    {
        string[] shaderFiles = Directory.GetFiles("Assets/Resources/shader", "*.shader", SearchOption.AllDirectories);
        int modifiedCount = 0;

        foreach (var path in shaderFiles)
        {
            string text = File.ReadAllText(path);
            bool modified = false;

            // Remove Fog blocks
            if (Regex.IsMatch(text, @"Fog\s*\{[^}]*\}", RegexOptions.IgnoreCase))
            {
                text = Regex.Replace(text, @"[ \t]*Fog\s*\{[^}]*\}[ \t]*\r?\n?", string.Empty, RegexOptions.IgnoreCase);
                modified = true;
            }

            // Remove Lighting Off / On (whether standalone line or inline)
            if (Regex.IsMatch(text, @"\bLighting\s+(Off|On)\b", RegexOptions.IgnoreCase))
            {
                text = Regex.Replace(text, @"\bLighting\s+(Off|On)\b", string.Empty, RegexOptions.IgnoreCase);
                modified = true;
            }

            // Find current shader name
            string sName = "";
            var sMatch = Regex.Match(text, @"Shader\s+""([^""]+)""");
            if (sMatch.Success)
            {
                sName = sMatch.Groups[1].Value.Trim();
            }

            // Fix any circular or invalid Fallback "Unlit/Text" or self-fallback
            if (Regex.IsMatch(text, @"Fallback\s+""Unlit/Text""", RegexOptions.IgnoreCase))
            {
                text = Regex.Replace(text, @"Fallback\s+""Unlit/Text""", "Fallback \"Unlit/Transparent\"", RegexOptions.IgnoreCase);
                modified = true;
            }
            if (!string.IsNullOrEmpty(sName) && Regex.IsMatch(text, @"Fallback\s+""" + Regex.Escape(sName) + @"""", RegexOptions.IgnoreCase))
            {
                text = Regex.Replace(text, @"Fallback\s+""" + Regex.Escape(sName) + @"""", "Fallback \"Unlit/Transparent\"", RegexOptions.IgnoreCase);
                modified = true;
            }

            // Ensure valid Fallback if none present
            if (!text.Contains("Fallback", StringComparison.OrdinalIgnoreCase))
            {
                int lastBrace = text.LastIndexOf('}');
                if (lastBrace >= 0)
                {
                    string fb = "\n\tFallback \"Unlit/Transparent\"\n";
                    text = text.Insert(lastBrace, fb);
                    modified = true;
                }
            }

            if (modified)
            {
                File.WriteAllText(path, text);
                modifiedCount++;
            }
        }

        Debug.Log(string.Format("[FixAllUIShaders] Cleaned up {0} shaders.", modifiedCount));
        File.WriteAllText("Temp/fix_all_ui_shaders.txt", "Cleaned up " + modifiedCount + " shaders.");
    }
}
