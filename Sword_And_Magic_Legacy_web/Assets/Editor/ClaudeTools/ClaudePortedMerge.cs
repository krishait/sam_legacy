// Claude: Editor-only. Moves everything from Assets/Ported/<source>/<Type>/... into the standard
// project folders Assets/<Type>/... with AssetDatabase.MoveAsset, so GUIDs (and every reference) stay intact.
//   Ported/<src>/Resources/*  -> Assets/Texture2D/* (a "Resources" folder anywhere is packed whole into the player build)
//   name collision           -> Assets/<Type>/<src>/<file> (file name kept: legacy Animation plays clips by name)
// Menu: Claude/Ported Merge/1. Report (dry run) and Claude/Ported Merge/2. Move.
// Triggers (wait until Play mode is left): Temp/claude_ported_report.trigger, Temp/claude_ported_merge.trigger
// Output: ClaudeCLI/logs/ported_report.txt, ClaudeCLI/logs/ported_merge.txt, moves list ClaudeCLI/logs/ported_moves.tsv
// Backup before moving: ClaudeCLI/code_backup/ported_merge_web_<date>/Assets_Ported (files + .meta).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ClaudePortedMerge
{
	private const string PortedRoot = "Assets/Ported";
	private const string ReportTrigger = "Temp/claude_ported_report.trigger";
	private const string MergeTrigger = "Temp/claude_ported_merge.trigger";

	static ClaudePortedMerge()
	{
		EditorApplication.update += Check;
	}

	private static void Check()
	{
		if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlaying) return;
		if (File.Exists(ReportTrigger))
		{
			try { File.Delete(ReportTrigger); } catch {}
			Report();
			return;
		}
		if (File.Exists(MergeTrigger))
		{
			try { File.Delete(MergeTrigger); } catch {}
			Merge();
		}
	}

	private static string ProjectRoot { get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..")); } }

	private static string LogPath(string name)
	{
		string p = Path.Combine(ProjectRoot, "ClaudeCLI", "logs", name);
		Directory.CreateDirectory(Path.GetDirectoryName(p));
		return p;
	}

	private class Move { public string Guid, From, To; public bool Collision; }

	private static List<string> PortedAssets()
	{
		var list = new List<string>();
		if (!AssetDatabase.IsValidFolder(PortedRoot)) return list;
		foreach (string g in AssetDatabase.FindAssets("", new[] { PortedRoot }))
		{
			string p = AssetDatabase.GUIDToAssetPath(g);
			if (string.IsNullOrEmpty(p) || AssetDatabase.IsValidFolder(p)) continue;
			if (!list.Contains(p)) list.Add(p);
		}
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list;
	}

	private static List<Move> Plan(StringBuilder log)
	{
		var moves = new List<Move>();
		var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string p in PortedAssets())
		{
			string rel = p.Substring(PortedRoot.Length + 1);          // <src>/<Type>/<rest>
			string[] parts = rel.Split('/');
			if (parts.Length < 3) { log.AppendLine("SKIP unexpected layout: " + p); continue; }
			string src = parts[0];
			string type = parts[1] == "Resources" ? "Texture2D" : parts[1];
			string rest = string.Join("/", parts, 2, parts.Length - 2);
			string dst = "Assets/" + type + "/" + rest;
			bool collision = false;
			if (taken.Contains(dst) || File.Exists(Path.Combine(ProjectRoot, dst)) || Directory.Exists(Path.Combine(ProjectRoot, dst)))
			{
				collision = true;
				dst = "Assets/" + type + "/" + src + "/" + rest;
				int n = 2;
				while (taken.Contains(dst) || File.Exists(Path.Combine(ProjectRoot, dst)))
				{
					dst = "Assets/" + type + "/" + src + "_" + n + "/" + rest;
					n++;
				}
			}
			taken.Add(dst);
			moves.Add(new Move { Guid = AssetDatabase.AssetPathToGUID(p), From = p, To = dst, Collision = collision });
		}
		return moves;
	}

	[MenuItem("Claude/Ported Merge/1. Report (dry run)")]
	public static void Report()
	{
		var log = new StringBuilder();
		log.AppendLine("Ported merge report " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		try
		{
			List<Move> moves = Plan(log);
			var ported = new HashSet<string>(moves.Select(m => m.From), StringComparer.OrdinalIgnoreCase);
			log.AppendLine("Assets in " + PortedRoot + ": " + moves.Count + ", name collisions (go to <Type>/<src>/): " + moves.Count(m => m.Collision));

			// 1) Which bundles pull Ported assets in (manifest assets + their dependencies)
			string[] manifests = Directory.GetFiles("Assets/Editor/BundleManifests", "*.manifest");
			List<string> missing;
			List<AssetBundleBuild> builds = AssetBundleBuilder.ParseManifests(manifests, out missing);
			var usedBy = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			int explicitCount = 0;
			for (int i = 0; i < builds.Count; i++)
			{
				AssetBundleBuild b = builds[i];
				if (i % 20 == 0) EditorUtility.DisplayProgressBar("Ported report", b.assetBundleName, (float)i / builds.Count);
				foreach (string a in b.assetNames)
					if (ported.Contains(a)) { explicitCount++; log.AppendLine("EXPLICIT in manifest " + b.assetBundleName + ": " + a); }
				foreach (string d in AssetDatabase.GetDependencies(b.assetNames, true))
				{
					if (!ported.Contains(d)) continue;
					List<string> l;
					if (!usedBy.TryGetValue(d, out l)) usedBy[d] = l = new List<string>();
					if (!l.Contains(b.assetBundleName)) l.Add(b.assetBundleName);
				}
			}
			EditorUtility.ClearProgressBar();
			var bundles = new HashSet<string>(usedBy.Values.SelectMany(v => v));
			log.AppendLine("Manifests: " + builds.Count + ", Ported paths listed explicitly in manifests: " + explicitCount);
			log.AppendLine("Ported assets pulled into bundles as dependencies: " + usedBy.Count + " of " + moves.Count + ", bundles affected: " + bundles.Count);
			foreach (string bn in bundles.OrderBy(x => x)) log.AppendLine("  BUNDLE " + bn);

			// 2) Text references to the folder (scripts, manifests, BundleInfo, ClaudeCLI queries)
			log.AppendLine();
			log.AppendLine("Text references to \"Ported\" (path strings):");
			var scan = new List<string>();
			scan.AddRange(Directory.GetFiles("Assets", "*.cs", SearchOption.AllDirectories));
			scan.AddRange(Directory.GetFiles("Assets/Editor/BundleManifests"));
			if (Directory.Exists("ClaudeCLI")) scan.AddRange(Directory.GetFiles("ClaudeCLI", "*.txt", SearchOption.TopDirectoryOnly));
			foreach (string f in scan)
			{
				if (f.EndsWith(".meta")) continue;
				string fn = f.Replace('\\', '/');
				if (fn.EndsWith("ClaudePortedMerge.cs")) continue;
				string txt;
				try { txt = File.ReadAllText(f); } catch { continue; }
				if (txt.IndexOf("Assets/Ported", StringComparison.OrdinalIgnoreCase) >= 0 || txt.IndexOf("Assets\\Ported", StringComparison.OrdinalIgnoreCase) >= 0)
					log.AppendLine("  " + fn);
			}

			// 3) Resources.Load risk: textures sitting in a Ported/*/Resources folder
			log.AppendLine();
			log.AppendLine("Assets currently inside a Resources folder (packed into the player build, loadable by Resources.Load):");
			foreach (Move m in moves.Where(x => x.From.Contains("/Resources/"))) log.AppendLine("  " + m.From);

			log.AppendLine();
			log.AppendLine("PLAN (guid\tfrom\tto):");
			foreach (Move m in moves) log.AppendLine((m.Collision ? "C " : "  ") + m.Guid + "\t" + m.From + "\t" + m.To);
			log.AppendLine();
			log.AppendLine("NOT USED BY ANY BUNDLE:");
			foreach (Move m in moves) if (!usedBy.ContainsKey(m.From)) log.AppendLine("  " + m.From);
		}
		catch (Exception e)
		{
			EditorUtility.ClearProgressBar();
			log.AppendLine("ERROR " + e);
		}
		File.WriteAllText(LogPath("ported_report.txt"), log.ToString());
		Debug.Log("[ClaudePortedMerge] report written to ClaudeCLI/logs/ported_report.txt");
	}

	private static void CopyDir(string from, string to, ref int count)
	{
		Directory.CreateDirectory(to);
		foreach (string f in Directory.GetFiles(from)) { File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true); count++; }
		foreach (string d in Directory.GetDirectories(from)) CopyDir(d, Path.Combine(to, Path.GetFileName(d)), ref count);
	}

	private static void EnsureFolder(string folder)
	{
		if (AssetDatabase.IsValidFolder(folder)) return;
		string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
		EnsureFolder(parent);
		AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
	}

	[MenuItem("Claude/Ported Merge/2. Move to standard folders")]
	public static void Merge()
	{
		var log = new StringBuilder();
		log.AppendLine("Ported merge " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		try
		{
			if (!AssetDatabase.IsValidFolder(PortedRoot)) { log.AppendLine("Nothing to do: " + PortedRoot + " not found"); return; }

			// Backup (files + .meta) before touching anything
			string backup = Path.Combine(ProjectRoot, "ClaudeCLI", "code_backup", "ported_merge_web_" + DateTime.Now.ToString("yyyyMMdd"), "Assets_Ported");
			int copied = 0;
			CopyDir(Path.Combine(ProjectRoot, "Assets", "Ported"), backup, ref copied);
			if (File.Exists(Path.Combine(ProjectRoot, "Assets", "Ported.meta")))
				File.Copy(Path.Combine(ProjectRoot, "Assets", "Ported.meta"), Path.Combine(Path.GetDirectoryName(backup), "Ported.meta"), true);
			log.AppendLine("Backup: " + copied + " files -> " + backup);

			List<Move> moves = Plan(log);
			var tsv = new StringBuilder("guid\tfrom\tto\n");
			int ok = 0, fail = 0;
			foreach (string folder in moves.Select(m => Path.GetDirectoryName(m.To).Replace('\\', '/')).Distinct()) EnsureFolder(folder);
			AssetDatabase.StartAssetEditing();
			try
			{
				for (int i = 0; i < moves.Count; i++)
				{
					Move m = moves[i];
					if (i % 25 == 0) EditorUtility.DisplayProgressBar("Ported merge", m.From, (float)i / moves.Count);
					string err = AssetDatabase.MoveAsset(m.From, m.To);
					if (string.IsNullOrEmpty(err)) { ok++; tsv.AppendLine(m.Guid + "\t" + m.From + "\t" + m.To); }
					else { fail++; log.AppendLine("FAILED " + m.From + " -> " + m.To + ": " + err); }
				}
			}
			finally
			{
				AssetDatabase.StopAssetEditing();
				EditorUtility.ClearProgressBar();
			}
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
			File.WriteAllText(LogPath("ported_moves.tsv"), tsv.ToString());
			log.AppendLine("Moved: " + ok + ", failed: " + fail + ", collisions put into <Type>/<src>/: " + moves.Count(m => m.Collision));

			// Verify every guid now resolves to its new path
			int bad = 0;
			foreach (Move m in moves)
			{
				string now = AssetDatabase.GUIDToAssetPath(m.Guid);
				if (!string.Equals(now, m.To, StringComparison.OrdinalIgnoreCase)) { bad++; log.AppendLine("VERIFY " + m.Guid + " expected " + m.To + " got " + now); }
			}
			log.AppendLine("Verify: " + (moves.Count - bad) + " ok, " + bad + " mismatched");

			// Remove Assets/Ported once it holds no assets any more
			if (fail == 0 && bad == 0 && PortedAssets().Count == 0)
			{
				bool del = AssetDatabase.DeleteAsset(PortedRoot);
				log.AppendLine("Deleted empty " + PortedRoot + ": " + del);
			}
			else log.AppendLine("Kept " + PortedRoot + " (still has assets or errors)");
		}
		catch (Exception e)
		{
			EditorUtility.ClearProgressBar();
			log.AppendLine("ERROR " + e);
		}
		finally
		{
			File.WriteAllText(LogPath("ported_merge.txt"), log.ToString());
			Debug.Log("[ClaudePortedMerge] " + log);
		}
	}
}
