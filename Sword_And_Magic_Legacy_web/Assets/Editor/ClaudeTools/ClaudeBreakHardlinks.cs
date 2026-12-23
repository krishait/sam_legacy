// Claude: Editor-only (Windows). Makes the web project independent from other project copies:
// every file under Assets/, ProjectSettings/, Packages/, ClaudeCLI/ (and root files) whose NTFS hard-link count is > 1
// is replaced by its own copy (copy -> .claudetmp, delete original, rename). Content and timestamps stay the same,
// so Unity does not reimport. Library/Temp/Logs/obj/Builds are skipped.
// Triggers (wait for Play mode exit):
//   Temp/claude_hardlinks_report.trigger -> only counts (ClaudeCLI/logs/hardlinks_report.txt)
//   Temp/claude_hardlinks_break.trigger  -> breaks the links (ClaudeCLI/logs/hardlinks_break.txt)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ClaudeBreakHardlinks
{
	private const string ReportTrigger = "Temp/claude_hardlinks_report.trigger";
	private const string BreakTrigger = "Temp/claude_hardlinks_break.trigger";
	private static readonly string[] Roots = { "Assets", "ProjectSettings", "Packages", "ClaudeCLI" };

	static ClaudeBreakHardlinks() { EditorApplication.update += Check; }

	private static void Check()
	{
		if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlaying) return;
		if (File.Exists(ReportTrigger)) { try { File.Delete(ReportTrigger); } catch {} Run(false); return; }
		if (File.Exists(BreakTrigger)) { try { File.Delete(BreakTrigger); } catch {} Run(true); }
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct BY_HANDLE_FILE_INFORMATION
	{
		public uint FileAttributes;
		public System.Runtime.InteropServices.ComTypes.FILETIME CreationTime, LastAccessTime, LastWriteTime;
		public uint VolumeSerialNumber, FileSizeHigh, FileSizeLow, NumberOfLinks, FileIndexHigh, FileIndexLow;
	}

	[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
	private static extern SafeFileHandle CreateFileW(string name, uint access, uint share, IntPtr sec, uint disp, uint flags, IntPtr tmpl);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetFileInformationByHandle(SafeFileHandle h, out BY_HANDLE_FILE_INFORMATION info);
	[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
	private static extern bool GetDiskFreeSpaceExW(string dir, out ulong freeForUser, out ulong total, out ulong totalFree);

	private static int LinkCount(string path)
	{
		// access 0 (query attributes only), share read|write|delete, OPEN_EXISTING
		using (SafeFileHandle h = CreateFileW(@"\\?\" + Path.GetFullPath(path), 0, 7, IntPtr.Zero, 3, 0, IntPtr.Zero))
		{
			if (h.IsInvalid) return -1;
			BY_HANDLE_FILE_INFORMATION info;
			return GetFileInformationByHandle(h, out info) ? (int)info.NumberOfLinks : -1;
		}
	}

	[MenuItem("Claude/Hardlinks/1. Report")]
	public static void MenuReport() { Run(false); }
	[MenuItem("Claude/Hardlinks/2. Break hardlinks")]
	public static void MenuBreak() { Run(true); }

	private static void Run(bool doBreak)
	{
		var log = new StringBuilder();
		log.AppendLine("Hardlinks " + (doBreak ? "BREAK " : "REPORT ") + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
		log.AppendLine("Project: " + root);
		try
		{
			var files = new List<string>();
			foreach (string r in Roots) if (Directory.Exists(Path.Combine(root, r))) files.AddRange(Directory.GetFiles(Path.Combine(root, r), "*", SearchOption.AllDirectories));
			files.AddRange(Directory.GetFiles(root, "*", SearchOption.TopDirectoryOnly));
			files = files.Where(f => !f.EndsWith(".claudetmp")).ToList();

			var linked = new List<string>();
			long bytes = 0; int unknown = 0;
			for (int i = 0; i < files.Count; i++)
			{
				if (i % 500 == 0) EditorUtility.DisplayProgressBar("Hardlinks: scanning", files[i], (float)i / files.Count);
				int n = LinkCount(files[i]);
				if (n < 0) { unknown++; continue; }
				if (n > 1) { linked.Add(files[i]); bytes += new FileInfo(files[i]).Length; }
			}
			EditorUtility.ClearProgressBar();
			ulong free, total, totalFree;
			GetDiskFreeSpaceExW(root, out free, out total, out totalFree);
			log.AppendLine("Files scanned: " + files.Count + ", hardlinked: " + linked.Count + " (" + (bytes / 1048576) + " MB), unreadable: " + unknown);
			log.AppendLine("Free disk: " + (free / 1048576) + " MB");
			foreach (var g in linked.GroupBy(f => Path.GetDirectoryName(f).Substring(root.Length).TrimStart('\\').Split('\\').Take(3).Aggregate((a, b) => a + "\\" + b)).OrderByDescending(g => g.Count()).Take(40))
				log.AppendLine("  " + g.Count() + "  " + g.Key);

			if (doBreak)
			{
				if ((ulong)bytes + 2048UL * 1048576UL > free) { log.AppendLine("ABORT: not enough free disk (need linked size + 2 GB)"); return; }
				int ok = 0, fail = 0;
				for (int i = 0; i < linked.Count; i++)
				{
					string f = linked[i];
					if (i % 200 == 0) EditorUtility.DisplayProgressBar("Hardlinks: breaking", f, (float)i / linked.Count);
					string tmp = f + ".claudetmp";
					try
					{
						var fi = new FileInfo(f);
						DateTime w = fi.LastWriteTimeUtc, c = fi.CreationTimeUtc;
						FileAttributes attr = fi.Attributes;
						if ((attr & FileAttributes.ReadOnly) != 0) File.SetAttributes(f, attr & ~FileAttributes.ReadOnly);
						File.Copy(f, tmp, true);
						File.SetLastWriteTimeUtc(tmp, w);
						File.SetCreationTimeUtc(tmp, c);
						File.Delete(f);
						File.Move(tmp, f);
						File.SetAttributes(f, attr);
						if (LinkCount(f) == 1) ok++; else { fail++; log.AppendLine("STILL LINKED " + f); }
					}
					catch (Exception e)
					{
						fail++;
						log.AppendLine("FAILED " + f + ": " + e.Message);
						try { if (File.Exists(tmp) && !File.Exists(f)) File.Move(tmp, f); else if (File.Exists(tmp)) File.Delete(tmp); } catch {}
					}
				}
				EditorUtility.ClearProgressBar();
				log.AppendLine("Broken: " + ok + ", failed: " + fail);
			}
		}
		catch (Exception e) { EditorUtility.ClearProgressBar(); log.AppendLine("ERROR " + e); }
		finally
		{
			Directory.CreateDirectory(Path.Combine(root, "ClaudeCLI", "logs"));
			File.WriteAllText(Path.Combine(root, "ClaudeCLI", "logs", doBreak ? "hardlinks_break.txt" : "hardlinks_report.txt"), log.ToString());
			Debug.Log("[ClaudeBreakHardlinks] " + log);
		}
	}
}
