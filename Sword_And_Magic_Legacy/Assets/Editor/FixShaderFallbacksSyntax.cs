using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class FixShaderFallbacksSyntax
{
    public static void Run()
    {
        string[] shaderFiles = Directory.GetFiles("Assets/Resources/shader", "*.shader", SearchOption.AllDirectories);
        int fixedCount = 0;

        foreach (var path in shaderFiles)
        {
            string content = File.ReadAllText(path);
            string original = content;

            // Remove any "Fallback" inside SubShader or misplaced
            // Check for pattern: Pass { ... ENDCG } \s* Fallback "..." \s* } \s* }
            // First let's clean any Fallback "Hidden/BlitCopy"
            if (content.Contains("Hidden/BlitCopy"))
            {
                // Remove the Fallback "Hidden/BlitCopy" line entirely
                content = Regex.Replace(content, @"[ \t]*Fallback\s+""Hidden/BlitCopy""[ \t]*\r?\n?", string.Empty, RegexOptions.IgnoreCase);
            }

            // Also check for Fallback "Unlit/Transparent Colored(Top)" in any shader and replace with "Unlit/Transparent"
            if (Regex.IsMatch(content, @"Fallback\s+""Unlit/Transparent Colored\s*\(Top\)""", RegexOptions.IgnoreCase))
            {
                content = Regex.Replace(content, @"Fallback\s+""Unlit/Transparent Colored\s*\(Top\)""", "Fallback \"Unlit/Transparent\"", RegexOptions.IgnoreCase);
            }

            // Also fix Fallback "Unlit/Transparent Colored Alpha" -> "Unlit/Transparent"
            if (Regex.IsMatch(content, @"Fallback\s+""Unlit/Transparent Colored Alpha""", RegexOptions.IgnoreCase))
            {
                content = Regex.Replace(content, @"Fallback\s+""Unlit/Transparent Colored Alpha""", "Fallback \"Unlit/Transparent\"", RegexOptions.IgnoreCase);
            }

            // Also fix Fallback "Unlit/Transparent Masked" -> "Unlit/Transparent"
            if (Regex.IsMatch(content, @"Fallback\s+""Unlit/Transparent Masked""", RegexOptions.IgnoreCase))
            {
                content = Regex.Replace(content, @"Fallback\s+""Unlit/Transparent Masked""", "Fallback \"Unlit/Transparent\"", RegexOptions.IgnoreCase);
            }

            // Also fix Fallback "Unlit/Transparent Packed" -> "Unlit/Transparent"
            if (Regex.IsMatch(content, @"Fallback\s+""Unlit/Transparent Packed""", RegexOptions.IgnoreCase))
            {
                content = Regex.Replace(content, @"Fallback\s+""Unlit/Transparent Packed""", "Fallback \"Unlit/Transparent\"", RegexOptions.IgnoreCase);
            }

            // Now check brace balance
            // Count '{' and '}'
            int openBraces = 0;
            int closeBraces = 0;
            foreach (char c in content)
            {
                if (c == '{') openBraces++;
                if (c == '}') closeBraces++;
            }

            // If closeBraces > openBraces, trim extra closing braces from the end
            while (closeBraces > openBraces && content.TrimEnd().EndsWith("}"))
            {
                int last = content.LastIndexOf('}');
                content = content.Remove(last, 1);
                closeBraces--;
            }

            // If openBraces > closeBraces, add closing braces
            while (openBraces > closeBraces)
            {
                content = content + "\n}\n";
                closeBraces++;
            }

            // For imageeffect / outline shaders, ensure Fallback Off
            string relPath = path.Replace('\\', '/');
            if (relPath.Contains("/imageeffect/") || relPath.Contains("/outline/"))
            {
                if (!content.Contains("Fallback", StringComparison.OrdinalIgnoreCase))
                {
                    int last = content.LastIndexOf('}');
                    if (last >= 0)
                    {
                        content = content.Insert(last, "\n\tFallback Off\n");
                    }
                }
            }
            else
            {
                // UI or Scene or Character shaders: if no Fallback, add Fallback "Unlit/Transparent"
                if (!content.Contains("Fallback", StringComparison.OrdinalIgnoreCase))
                {
                    int last = content.LastIndexOf('}');
                    if (last >= 0)
                    {
                        content = content.Insert(last, "\n\tFallback \"Unlit/Transparent\"\n");
                    }
                }
            }

            if (content != original)
            {
                File.WriteAllText(path, content);
                fixedCount++;
                Debug.Log("[FixShaderFallbacksSyntax] Fixed: " + path);
            }
        }

        Debug.Log(string.Format("[FixShaderFallbacksSyntax] Done. Fixed {0} shaders.", fixedCount));
        File.WriteAllText("Temp/fix_syntax_result.txt", "Fixed " + fixedCount + " shaders.");
    }
}
