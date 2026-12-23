// Claude: Editor-only helper. "Claude/Port v240 Assets" copies assets from the decompiled v240 project
// into this project together with every dependency this project does not have yet.
// Query file ClaudeCLI/port_query.txt:
//   src <v240 Assets folder>                      (required, absolute)
//   depdir <Assets/...>                           (optional, where dependencies go; default Assets = standard Assets/<Type>/ folders)
//   copy <path relative to src> => <Assets/...>   (top-level files to copy; .meta is copied too)
//   replace <path relative to src> => <Assets/...> (overwrite an existing file's content, keep its .meta/guid)
// Dependencies are found by "guid:" references in YAML assets. A dependency that exists here (same guid)
// is reused. Shaders and scripts are never copied: they are remapped to this project's shader with the same
// shader name / script with the same file name. Result: ClaudeCLI/logs/port_result.txt.
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class ClaudePortV240
{
	private static readonly HashSet<string> TextExt = new HashSet<string> { ".prefab", ".mat", ".asset", ".controller", ".anim", ".overridecontroller", ".mask", ".physicmaterial", ".playable" };

	private static readonly Regex GuidRe = new Regex("guid: ([0-9a-f]{32})");

	private static readonly Regex ShaderNameRe = new Regex("^\\s*Shader\\s+\"([^\"]+)\"", RegexOptions.Multiline);

	[MenuItem("Claude/Port v240 Assets")]
	public static void Run()
	{
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
		string query = Path.Combine(root, "ClaudeCLI", "port_query.txt");
		string outFile = Path.Combine(root, "ClaudeCLI", "logs", "port_result.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(outFile));
		var log = new StringBuilder();
		try
		{
			string src = null;
			string depDir = "Assets";
			var copies = new List<KeyValuePair<string, string>>();
			var replaces = new List<KeyValuePair<string, string>>();
			foreach (string raw in File.ReadAllLines(query))
			{
				string t = raw.Trim();
				if (t.Length == 0 || t.StartsWith("#")) continue;
				if (t.StartsWith("src ")) src = t.Substring(4).Trim();
				else if (t.StartsWith("depdir ")) depDir = t.Substring(7).Trim().Replace('\\', '/');
				else if (t.StartsWith("copy "))
				{
					string[] p = t.Substring(5).Split(new[] { "=>" }, System.StringSplitOptions.None);
					copies.Add(new KeyValuePair<string, string>(p[0].Trim(), p[1].Trim().Replace('\\', '/')));
				}
				else if (t.StartsWith("replace "))
				{
					string[] p = t.Substring(8).Split(new[] { "=>" }, System.StringSplitOptions.None);
					replaces.Add(new KeyValuePair<string, string>(p[0].Trim(), p[1].Trim().Replace('\\', '/')));
				}
			}
			if (src == null) { log.AppendLine("ERROR no src"); return; }

			// v240 guid index (cached)
			string idxFile = Path.Combine(root, "ClaudeCLI", "v240_guid_index.txt");
			var v240 = new Dictionary<string, string>();
			if (File.Exists(idxFile))
			{
				foreach (string l in File.ReadAllLines(idxFile))
				{
					int tab = l.IndexOf('\t');
					if (tab > 0) v240[l.Substring(0, tab)] = l.Substring(tab + 1);
				}
				log.AppendLine("index loaded: " + v240.Count);
			}
			else
			{
				var sbIdx = new StringBuilder();
				foreach (string meta in Directory.EnumerateFiles(src, "*.meta", SearchOption.AllDirectories))
				{
					using (var r = new StreamReader(meta))
					{
						for (int k = 0; k < 4; k++)
						{
							string l = r.ReadLine();
							if (l == null) break;
							if (l.StartsWith("guid: "))
							{
								string g = l.Substring(6).Trim().ToLowerInvariant();
								string asset = meta.Substring(0, meta.Length - 5);
								v240[g] = asset;
								sbIdx.Append(g).Append('\t').Append(asset).Append('\n');
								break;
							}
						}
					}
				}
				File.WriteAllText(idxFile, sbIdx.ToString(), new UTF8Encoding(false));
				log.AppendLine("index built: " + v240.Count);
			}

			// this project's shaders by name, scripts by file name
			var ourShader = new Dictionary<string, string>();
			foreach (string g in AssetDatabase.FindAssets("t:Shader"))
			{
				string p = AssetDatabase.GUIDToAssetPath(g);
				Shader s = AssetDatabase.LoadAssetAtPath<Shader>(p);
				if (s == null) continue;
				if (!ourShader.ContainsKey(s.name) || p.StartsWith("Assets/Resources/shader")) ourShader[s.name] = g;
			}
			var ourScript = new Dictionary<string, string>();
			foreach (string g in AssetDatabase.FindAssets("t:MonoScript"))
			{
				string p = AssetDatabase.GUIDToAssetPath(g);
				if (p.EndsWith(".cs")) ourScript[Path.GetFileNameWithoutExtension(p)] = g;
			}

			var remap = new Dictionary<string, string>();
			var handled = new HashSet<string>();
			var copiedText = new List<string>();
			var queue = new Queue<string>();

			System.Func<string, string, string> copyAsset = (srcFull, dstAsset) =>
			{
				string dstFull = Path.Combine(root, dstAsset);
				Directory.CreateDirectory(Path.GetDirectoryName(dstFull));
				File.Copy(srcFull, dstFull, false);
				if (File.Exists(srcFull + ".meta")) File.Copy(srcFull + ".meta", dstFull + ".meta", false);
				if (TextExt.Contains(Path.GetExtension(dstFull).ToLowerInvariant()))
				{
					copiedText.Add(dstFull);
					queue.Enqueue(dstFull);
				}
				return dstFull;
			};

			foreach (var c in copies)
			{
				string srcFull = Path.Combine(src, c.Key);
				string dstFull = Path.Combine(root, c.Value);
				if (!File.Exists(srcFull)) { log.AppendLine("MISSING SRC " + srcFull); continue; }
				if (File.Exists(dstFull)) { log.AppendLine("EXISTS " + c.Value); continue; }
				copyAsset(srcFull, c.Value);
				log.AppendLine("COPY " + c.Key + " => " + c.Value);
			}

			foreach (var c in replaces)
			{
				string srcFull = Path.Combine(src, c.Key);
				string dstFull = Path.Combine(root, c.Value);
				if (!File.Exists(srcFull)) { log.AppendLine("MISSING SRC " + srcFull); continue; }
				if (!File.Exists(dstFull)) { log.AppendLine("MISSING DST " + c.Value); continue; }
				File.Copy(srcFull, dstFull, true);
				if (TextExt.Contains(Path.GetExtension(dstFull).ToLowerInvariant()))
				{
					copiedText.Add(dstFull);
					queue.Enqueue(dstFull);
				}
				log.AppendLine("REPLACE " + c.Key + " => " + c.Value);
			}

			while (queue.Count > 0)
			{
				string file = queue.Dequeue();
				string text = File.ReadAllText(file);
				foreach (Match m in GuidRe.Matches(text))
				{
					string g = m.Groups[1].Value;
					if (handled.Contains(g)) continue;
					handled.Add(g);
					if (g.StartsWith("0000000000000000")) continue; // built-in resources
					string ourPath = AssetDatabase.GUIDToAssetPath(g);
					if (!string.IsNullOrEmpty(ourPath) && File.Exists(Path.Combine(root, ourPath))) continue;
					string srcPath;
					if (!v240.TryGetValue(g, out srcPath)) { log.AppendLine("UNRESOLVED " + g + " in " + Path.GetFileName(file)); continue; }
					string ext = Path.GetExtension(srcPath).ToLowerInvariant();
					if (ext == ".shader")
					{
						Match sm = ShaderNameRe.Match(File.ReadAllText(srcPath));
						string sname = sm.Success ? sm.Groups[1].Value : null;
						string og;
						if (sname != null && ourShader.TryGetValue(sname, out og)) { remap[g] = og; log.AppendLine("SHADER " + sname + " -> " + AssetDatabase.GUIDToAssetPath(og)); }
						else log.AppendLine("SHADER NOT FOUND " + sname + " (" + srcPath + ")");
						continue;
					}
					if (ext == ".cs")
					{
						string sn = Path.GetFileNameWithoutExtension(srcPath);
						string og;
						if (ourScript.TryGetValue(sn, out og)) { remap[g] = og; log.AppendLine("SCRIPT " + sn); }
						else log.AppendLine("SCRIPT NOT FOUND " + sn);
						continue;
					}
					string rel = srcPath.Substring(src.Length).TrimStart('\\', '/').Replace('\\', '/');
					string top = rel.Contains("/") ? rel.Substring(0, rel.IndexOf('/')) : "Misc";
					if (top == "Resources") top = "Texture2D"; // Claude: never drop dependencies into a Resources folder (packed into the player build)
					string dst = depDir + "/" + top + "/" + Path.GetFileName(srcPath);
					int n = 1;
					while (File.Exists(Path.Combine(root, dst)))
					{
						dst = depDir + "/" + top + "/" + Path.GetFileNameWithoutExtension(srcPath) + "_" + n + Path.GetExtension(srcPath);
						n++;
					}
					copyAsset(srcPath, dst);
					log.AppendLine("DEP " + rel + " => " + dst);
				}
			}

			foreach (string f in copiedText)
			{
				string text = File.ReadAllText(f);
				string orig = text;
				foreach (var kv in remap) text = text.Replace("guid: " + kv.Key, "guid: " + kv.Value);
				if (text != orig) File.WriteAllText(f, text, new UTF8Encoding(false));
			}
			AssetDatabase.Refresh();
			log.AppendLine("DONE copied text files: " + copiedText.Count + ", remapped: " + remap.Count);
		}
		catch (System.Exception e)
		{
			log.AppendLine(e.ToString());
		}
		finally
		{
			File.WriteAllText(outFile, log.ToString(), new UTF8Encoding(false));
			Debug.Log("[ClaudePortV240] " + outFile);
		}
	}
}
