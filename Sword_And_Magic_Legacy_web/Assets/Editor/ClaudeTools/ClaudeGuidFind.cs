// Claude: Editor-only helper. "Claude/Find GUIDs" reads ClaudeCLI/guid_query.txt
// (lines "dir <folder>" = folders to scan, other lines = GUIDs) and writes every *.meta under that folder
// whose guid matches to ClaudeCLI/logs/guid_result.txt. Works on folders outside this project too.
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ClaudeGuidFind
{
    [MenuItem("Claude/Find GUIDs")]
    public static void Find()
    {
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string query = Path.Combine(root, "ClaudeCLI", "guid_query.txt");
        string outFile = Path.Combine(root, "ClaudeCLI", "logs", "guid_result.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(outFile));
        string[] lines = File.ReadAllLines(query);
        // lines starting with "dir " are folders to scan, all other non-empty lines are GUIDs
        var folders = new List<string>();
        var wanted = new HashSet<string>();
        foreach (string raw in lines)
        {
            string t = raw.Trim();
            if (t.Length == 0) continue;
            if (t.StartsWith("dir ")) folders.Add(t.Substring(4).Trim()); else wanted.Add(t.ToLowerInvariant());
        }
        var sb = new StringBuilder();
        int scanned = 0;
        foreach (string folder in folders)
        foreach (string meta in Directory.EnumerateFiles(folder, "*.meta", SearchOption.AllDirectories))
        {
            scanned++;
            using (var r = new StreamReader(meta))
            {
                for (int k = 0; k < 4; k++)
                {
                    string l = r.ReadLine();
                    if (l == null) break;
                    if (l.StartsWith("guid: "))
                    {
                        string g = l.Substring(6).Trim().ToLowerInvariant();
                        if (wanted.Contains(g)) sb.AppendLine(g + "\t" + meta.Substring(0, meta.Length - 5));
                        break;
                    }
                }
            }
        }
        sb.AppendLine("# scanned " + scanned + " meta files in " + string.Join("; ", folders.ToArray()));
        File.WriteAllText(outFile, sb.ToString(), new UTF8Encoding(false));
        Debug.Log("[ClaudeGuidFind] " + outFile);
    }
}
