// Claude: Editor-only, read-only. Finds scripts/plugins in the WebGL-only project that exist only for
// Android / iOS / PC (Standalone) builds and checks who references them. Writes nothing in Assets.
// Menu: Claude/Web Cleanup/Scan (report only). Trigger: Temp/claude_web_scan.trigger (waits for Play mode exit).
// Output: ClaudeCLI/logs/web_cleanup_scan.txt
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ClaudeWebCleanupScan
{
	private const string Trigger = "Temp/claude_web_scan.trigger";

	static ClaudeWebCleanupScan() { EditorApplication.update += Check; }

	private static void Check()
	{
		if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlaying) return;
		if (!File.Exists(Trigger)) return;
		try { File.Delete(Trigger); } catch {}
		Scan();
	}

	private static readonly Regex NameRx = new Regex(@"android|ios|iphone|apple|gamecenter|(^|[^a-z])pc|windows|standalone|webview|facebook|gpgs|googleplay|google|immersive|notch|cutout|udp|keybo|hotkey|apk|aab|gradle|xcode|firebase|admob|iap|purchas|billing|appsflyer|bugly|jpush|umeng|sdk|native|permission", RegexOptions.IgnoreCase);
	private static readonly Regex TypeRx = new Regex(@"\b(?:class|struct|enum|interface|delegate\s+\w+)\s+([A-Za-z_]\w*)");
	private static readonly Regex WordRx = new Regex(@"[A-Za-z_]\w*");
	private static readonly string[] Markers = {
		"UNITY_ANDROID", "UNITY_IOS", "UNITY_IPHONE", "UNITY_STANDALONE", "UNITY_STANDALONE_WIN", "UNITY_EDITOR_WIN", "UNITY_WEBGL",
		"AndroidJavaObject", "AndroidJavaClass", "AndroidJavaProxy", "DllImport(\"__Internal\")", "DllImport",
		"RuntimePlatform.Android", "RuntimePlatform.IPhonePlayer", "RuntimePlatform.WindowsPlayer", "RuntimePlatform.WebGLPlayer",
		"Input.GetKey", "Input.GetKeyDown", "Input.GetMouseButton", "Handheld.", "SystemInfo.deviceModel", "Screen.safeArea" };

	[MenuItem("Claude/Web Cleanup/Scan (report only)")]
	public static void Scan()
	{
		var log = new StringBuilder();
		log.AppendLine("Web cleanup scan " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  active target: " + EditorUserBuildSettings.activeBuildTarget);
		try
		{
			string[] all = Directory.GetFiles("Assets", "*", SearchOption.AllDirectories)
				.Where(f => !f.EndsWith(".meta")).Select(f => f.Replace('\\', '/')).ToArray();
			string[] cs = all.Where(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)).ToArray();
			var text = new Dictionary<string, string>();
			var words = new Dictionary<string, HashSet<string>>();
			for (int i = 0; i < cs.Length; i++)
			{
				if (i % 100 == 0) EditorUtility.DisplayProgressBar("Web cleanup scan", cs[i], (float)i / cs.Length);
				string t; try { t = File.ReadAllText(cs[i]); } catch { continue; }
				text[cs[i]] = t;
				var w = new HashSet<string>();
				foreach (Match m in WordRx.Matches(t)) w.Add(m.Value);
				words[cs[i]] = w;
			}
			EditorUtility.ClearProgressBar();
			log.AppendLine("Files in Assets: " + all.Length + ", .cs: " + cs.Length);

			// 1) Native / plugin files and their platform settings
			log.AppendLine();
			log.AppendLine("== PLUGINS (non-.cs code files) ==");
			string[] pluginExt = { ".dll", ".jar", ".aar", ".java", ".kt", ".so", ".a", ".m", ".mm", ".h", ".swift", ".jslib", ".jspre", ".bundle", ".xml", ".gradle", ".properties", ".pro", ".txt" };
			foreach (string f in all.Where(f => f.StartsWith("Assets/Plugins/") || pluginExt.Take(15).Any(e => f.EndsWith(e, StringComparison.OrdinalIgnoreCase))).OrderBy(f => f))
			{
				if (!pluginExt.Any(e => f.EndsWith(e, StringComparison.OrdinalIgnoreCase))) continue;
				var pi = AssetImporter.GetAtPath(f) as PluginImporter;
				string plat = "";
				if (pi != null)
				{
					plat = "any=" + pi.GetCompatibleWithAnyPlatform() + " editor=" + pi.GetCompatibleWithEditor()
						+ " webgl=" + pi.GetCompatibleWithPlatform(BuildTarget.WebGL)
						+ " android=" + pi.GetCompatibleWithPlatform(BuildTarget.Android)
						+ " ios=" + pi.GetCompatibleWithPlatform(BuildTarget.iOS)
						+ " win64=" + pi.GetCompatibleWithPlatform(BuildTarget.StandaloneWindows64);
				}
				log.AppendLine("  " + f + "  " + new FileInfo(f).Length + "b  " + plat);
			}

			// 2) Managed DLLs: namespaces and which .cs files use them
			log.AppendLine();
			log.AppendLine("== MANAGED DLL USAGE ==");
			foreach (string dll in all.Where(f => f.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)).OrderBy(f => f))
			{
				string full = Path.GetFullPath(dll);
				Assembly asm = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => { try { return !a.IsDynamic && string.Equals(Path.GetFullPath(a.Location), full, StringComparison.OrdinalIgnoreCase); } catch { return false; } });
				if (asm == null) { log.AppendLine("  " + dll + ": not loaded in editor"); continue; }
				Type[] types; try { types = asm.GetTypes(); } catch (ReflectionTypeLoadException e) { types = e.Types.Where(x => x != null).ToArray(); }
				var ns = types.Where(x => x.IsPublic && !string.IsNullOrEmpty(x.Namespace)).Select(x => x.Namespace).Distinct().OrderBy(x => x).ToList();
				var users = new List<string>();
				foreach (var kv in text)
					if (ns.Any(n => kv.Value.Contains("using " + n + ";") || kv.Value.Contains(n + "."))) users.Add(kv.Key);
				log.AppendLine("  " + dll + "  ns: " + string.Join(", ", ns.Take(12).ToArray()) + (ns.Count > 12 ? " ..." : ""));
				foreach (string u in users) log.AppendLine("      used by " + u);
				if (users.Count == 0) log.AppendLine("      (no .cs uses its namespaces)");
			}

			// 3) Candidate .cs files by name, with types and outside references
			log.AppendLine();
			log.AppendLine("== CANDIDATE .cs FILES (name looks platform-specific) ==");
			var cand = cs.Where(f => NameRx.IsMatch(Path.GetFileNameWithoutExtension(f)) || f.Contains("/Android/") || f.Contains("/iOS/")).OrderBy(f => f).ToList();
			foreach (string f in cand) ReportFile(log, f, text, words);

			// 3b) Scenes/prefabs/assets that attach candidate MonoBehaviours (script guid in YAML)
			log.AppendLine();
			log.AppendLine("== CANDIDATE SCRIPTS ATTACHED IN SCENES/PREFABS ==");
			var guids = new Dictionary<string, string>();
			foreach (string f in cand) { string g = AssetDatabase.AssetPathToGUID(f); if (!string.IsNullOrEmpty(g)) guids["guid: " + g] = f; }
			string[] yaml = all.Where(f => (f.EndsWith(".unity") || f.EndsWith(".prefab") || f.EndsWith(".asset")) && new FileInfo(f).Length < 30 * 1024 * 1024).ToArray();
			var att = new Dictionary<string, List<string>>();
			for (int i = 0; i < yaml.Length; i++)
			{
				if (i % 200 == 0) EditorUtility.DisplayProgressBar("Web cleanup scan (prefabs)", yaml[i], (float)i / yaml.Length);
				string y; try { y = File.ReadAllText(yaml[i]); } catch { continue; }
				foreach (var g in guids) if (y.Contains(g.Key)) { List<string> l; if (!att.TryGetValue(g.Value, out l)) att[g.Value] = l = new List<string>(); l.Add(yaml[i]); }
			}
			EditorUtility.ClearProgressBar();
			log.AppendLine("  scanned " + yaml.Length + " yaml files");
			foreach (var kv in att.OrderBy(k => k.Key)) log.AppendLine("  " + kv.Key + " attached in " + kv.Value.Count + ": " + string.Join(", ", kv.Value.Take(10).ToArray()));

			// 4) Every .cs with platform markers (counts)
			log.AppendLine();
			log.AppendLine("== PLATFORM MARKERS PER FILE ==");
			foreach (var kv in text.OrderBy(k => k.Key))
			{
				var hits = new List<string>();
				foreach (string mk in Markers)
				{
					int c = Count(kv.Value, mk);
					if (c > 0) hits.Add(mk + "=" + c);
				}
				if (hits.Count > 0) log.AppendLine("  " + kv.Key + ": " + string.Join(" ", hits.ToArray()));
			}

			// 5) Files referencing Plugins/Android java class names via AndroidJavaClass/Object strings
			log.AppendLine();
			log.AppendLine("== JAVA CLASS NAMES USED FROM C# ==");
			var jrx = new Regex("new\\s+AndroidJava(?:Class|Object)\\s*\\(\\s*\"([^\"]+)\"");
			foreach (var kv in text.OrderBy(k => k.Key))
				foreach (Match m in jrx.Matches(kv.Value)) log.AppendLine("  " + kv.Key + ": " + m.Groups[1].Value);

			// 6) Editor menu items mentioning platforms
			log.AppendLine();
			log.AppendLine("== EDITOR MENU ITEMS ==");
			var mrx = new Regex("MenuItem\\(\"([^\"]+)\"");
			foreach (var kv in text.Where(k => k.Key.Contains("/Editor/")).OrderBy(k => k.Key))
				foreach (Match m in mrx.Matches(kv.Value)) log.AppendLine("  " + kv.Key + ": " + m.Groups[1].Value);

			// 7) Trigger files handled (so we keep any that web tools still need)
			log.AppendLine();
			log.AppendLine("== TRIGGER FILES HANDLED ==");
			var trx = new Regex("\"(Temp/[^\"]+\\.trigger)\"");
			foreach (var kv in text.OrderBy(k => k.Key))
				foreach (Match m in trx.Matches(kv.Value)) log.AppendLine("  " + kv.Key + ": " + m.Groups[1].Value);
		}
		catch (Exception e)
		{
			EditorUtility.ClearProgressBar();
			log.AppendLine("ERROR " + e);
		}
		string p = Path.Combine("ClaudeCLI", "logs", "web_cleanup_scan.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(p));
		File.WriteAllText(p, log.ToString());
		Debug.Log("[ClaudeWebCleanupScan] written " + p);
	}

	private static int Count(string s, string sub)
	{
		int c = 0, i = 0;
		while ((i = s.IndexOf(sub, i, StringComparison.Ordinal)) >= 0) { c++; i += sub.Length; }
		return c;
	}

	private static void ReportFile(StringBuilder log, string f, Dictionary<string, string> text, Dictionary<string, HashSet<string>> words)
	{
		string t; if (!text.TryGetValue(f, out t)) return;
		var types = TypeRx.Matches(t).Cast<Match>().Select(m => m.Groups[1].Value).Distinct().ToList();
		log.AppendLine("  " + f + "  (" + t.Length + " chars) types: " + string.Join(", ", types.ToArray()));
		foreach (string ty in types)
		{
			var users = words.Where(kv => kv.Key != f && kv.Value.Contains(ty)).Select(kv => kv.Key).OrderBy(x => x).ToList();
			if (users.Count == 0) continue;
			log.AppendLine("      " + ty + " used by " + users.Count + ": " + string.Join(", ", users.Take(15).ToArray()) + (users.Count > 15 ? " ..." : ""));
		}
		// Scene/prefab references by script GUID
		string guid = AssetDatabase.AssetPathToGUID(f);
		if (!string.IsNullOrEmpty(guid)) log.AppendLine("      guid " + guid);
	}
}
