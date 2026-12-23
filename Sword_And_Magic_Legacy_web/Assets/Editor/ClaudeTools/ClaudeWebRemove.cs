// Claude: Editor-only. Deletes the assets listed in ClaudeCLI/web_remove_list.txt (file or folder per line, '#' = comment)
// after copying each one (with .meta) to ClaudeCLI/code_backup/web_cleanup_<date>/<same path>.
// Trigger: Temp/claude_web_remove.trigger (waits for Play mode exit) -> ClaudeCLI/logs/web_remove.txt
// Restore: copy the backup folder contents back into the project root.
using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ClaudeWebRemove
{
	private const string Trigger = "Temp/claude_web_remove.trigger";

	static ClaudeWebRemove() { EditorApplication.update += Check; }

	private static void Check()
	{
		if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlaying) return;
		if (!File.Exists(Trigger)) return;
		try { File.Delete(Trigger); } catch {}
		Run();
	}

	private static void CopyDir(string from, string to, ref int n)
	{
		Directory.CreateDirectory(to);
		foreach (string f in Directory.GetFiles(from)) { File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true); n++; }
		foreach (string d in Directory.GetDirectories(from)) CopyDir(d, Path.Combine(to, Path.GetFileName(d)), ref n);
	}

	public static void Run()
	{
		var log = new StringBuilder();
		log.AppendLine("Web remove " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		try
		{
			string backup = Path.Combine("ClaudeCLI", "code_backup", "web_cleanup_" + DateTime.Now.ToString("yyyyMMdd"));
			var items = File.ReadAllLines("ClaudeCLI/web_remove_list.txt").Select(l => l.Trim().Replace('\\', '/').TrimEnd('/'))
				.Where(l => l.Length > 0 && !l.StartsWith("#")).ToList();
			int copied = 0, ok = 0, fail = 0;
			foreach (string p in items)
			{
				if (!p.StartsWith("Assets/")) { log.AppendLine("SKIP not under Assets: " + p); continue; }
				bool isDir = Directory.Exists(p), isFile = File.Exists(p);
				if (!isDir && !isFile) { log.AppendLine("MISSING " + p); continue; }
				string dst = Path.Combine(backup, p);
				if (isDir) CopyDir(p, dst, ref copied);
				else { Directory.CreateDirectory(Path.GetDirectoryName(dst)); File.Copy(p, dst, true); copied++; }
				if (File.Exists(p + ".meta")) { Directory.CreateDirectory(Path.GetDirectoryName(dst)); File.Copy(p + ".meta", dst + ".meta", true); copied++; }
			}
			log.AppendLine("Backup: " + copied + " files -> " + Path.GetFullPath(backup));
			foreach (string p in items)
			{
				if (!p.StartsWith("Assets/") || (!Directory.Exists(p) && !File.Exists(p))) continue;
				if (AssetDatabase.DeleteAsset(p)) { ok++; log.AppendLine("DELETED " + p); }
				else { fail++; log.AppendLine("FAILED " + p); }
			}
			AssetDatabase.Refresh();
			log.AppendLine("Deleted: " + ok + ", failed: " + fail);
		}
		catch (Exception e) { log.AppendLine("ERROR " + e); }
		Directory.CreateDirectory("ClaudeCLI/logs");
		File.WriteAllText("ClaudeCLI/logs/web_remove.txt", log.ToString());
		Debug.Log("[ClaudeWebRemove] " + log);
	}
}
