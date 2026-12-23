// Claude: Editor-only, read-only. For each group (file or folder, one per line in ClaudeCLI/web_refs_query.txt)
// lists .cs files OUTSIDE all groups that use any type declared inside the group, plus scenes/prefabs
// that attach a script from the group. Trigger: Temp/claude_web_refs.trigger -> ClaudeCLI/logs/web_refs.txt
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ClaudeWebRefs
{
	private const string Trigger = "Temp/claude_web_refs.trigger";
	private static readonly Regex TypeRx = new Regex(@"\b(?:class|struct|enum|interface|delegate\s+[\w<>\[\],\s]+?)\s+([A-Za-z_]\w*)");
	private static readonly Regex WordRx = new Regex(@"[A-Za-z_]\w*");

	static ClaudeWebRefs() { EditorApplication.update += Check; }

	private static void Check()
	{
		if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlaying) return;
		if (!File.Exists(Trigger)) return;
		try { File.Delete(Trigger); } catch {}
		Run();
	}

	[MenuItem("Claude/Web Cleanup/Check references of query groups")]
	public static void Run()
	{
		var log = new StringBuilder();
		log.AppendLine("Web refs " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		try
		{
			var groups = File.ReadAllLines("ClaudeCLI/web_refs_query.txt").Select(l => l.Trim().Replace('\\', '/').TrimEnd('/'))
				.Where(l => l.Length > 0 && !l.StartsWith("#")).ToList();
			string[] all = Directory.GetFiles("Assets", "*", SearchOption.AllDirectories).Where(f => !f.EndsWith(".meta")).Select(f => f.Replace('\\', '/')).ToArray();
			Func<string, string, bool> inGroup = (f, g) => f == g || f.StartsWith(g + "/");
			Func<string, bool> inAny = f => groups.Any(g => inGroup(f, g));
			string[] cs = all.Where(f => f.EndsWith(".cs")).ToArray();
			var words = new Dictionary<string, HashSet<string>>();
			var text = new Dictionary<string, string>();
			foreach (string f in cs)
			{
				string t; try { t = File.ReadAllText(f); } catch { continue; }
				text[f] = t;
				if (inAny(f)) continue;
				var w = new HashSet<string>(); foreach (Match m in WordRx.Matches(t)) w.Add(m.Value); words[f] = w;
			}
			string[] yaml = all.Where(f => (f.EndsWith(".unity") || f.EndsWith(".prefab") || f.EndsWith(".asset")) && !inAny(f) && new FileInfo(f).Length < 30 * 1024 * 1024).ToArray();
			var yamlText = new List<KeyValuePair<string, string>>();
			for (int i = 0; i < yaml.Length; i++)
			{
				if (i % 300 == 0) EditorUtility.DisplayProgressBar("Web refs", yaml[i], (float)i / yaml.Length);
				try { yamlText.Add(new KeyValuePair<string, string>(yaml[i], File.ReadAllText(yaml[i]))); } catch {}
			}
			EditorUtility.ClearProgressBar();

			foreach (string g in groups)
			{
				var files = all.Where(f => inGroup(f, g)).ToList();
				log.AppendLine();
				log.AppendLine("GROUP " + g + "  files: " + files.Count + (files.Count == 0 ? "  (NOT FOUND)" : ""));
				var types = new HashSet<string>();
				foreach (string f in files.Where(f => f.EndsWith(".cs") && text.ContainsKey(f)))
					foreach (Match m in TypeRx.Matches(text[f])) types.Add(m.Groups[1].Value);
				log.AppendLine("  types: " + string.Join(", ", types.OrderBy(x => x).ToArray()));
				int ext = 0;
				foreach (var kv in words.OrderBy(k => k.Key))
				{
					var hit = types.Where(t => kv.Value.Contains(t)).ToList();
					if (hit.Count == 0) continue;
					ext++;
					log.AppendLine("  USED BY " + kv.Key + ": " + string.Join(", ", hit.ToArray()));
				}
				var guids = files.Select(f => AssetDatabase.AssetPathToGUID(f)).Where(x => !string.IsNullOrEmpty(x)).Select(x => "guid: " + x).ToList();
				foreach (var y in yamlText)
					if (guids.Any(x => y.Value.Contains(x))) { ext++; log.AppendLine("  ATTACHED/REFERENCED IN " + y.Key); }
				log.AppendLine(ext == 0 ? "  => SAFE: nothing outside the groups uses it" : "  => " + ext + " outside users");
			}
		}
		catch (Exception e) { EditorUtility.ClearProgressBar(); log.AppendLine("ERROR " + e); }
		Directory.CreateDirectory("ClaudeCLI/logs");
		File.WriteAllText("ClaudeCLI/logs/web_refs.txt", log.ToString());
		Debug.Log("[ClaudeWebRefs] written ClaudeCLI/logs/web_refs.txt");
	}
}
