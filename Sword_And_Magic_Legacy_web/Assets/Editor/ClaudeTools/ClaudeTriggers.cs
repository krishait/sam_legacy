// Claude: Editor-only. Lets Claude start editor jobs in an open editor via trigger files in Temp/:
//   claude_port_v240.trigger  -> ClaudePortV240.Run()
//   claude_copy_assets.trigger -> copies assets listed in Temp/claude_copy_assets.txt ("src|dst" per line),
//                                 then (optionally) queues a bundle build listed in Temp/claude_copy_then_build.txt.
using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ClaudeTriggers
{
	private const string PortTrigger = "Temp/claude_port_v240.trigger";
	private const string CopyTrigger = "Temp/claude_copy_assets.trigger";
	private const string CopyList = "Temp/claude_copy_assets.txt";
	private const string CopyThenBuild = "Temp/claude_copy_then_build.txt";

	static ClaudeTriggers()
	{
		EditorApplication.update += Check;
	}

	private static void Check()
	{
		if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;

		if (File.Exists(PortTrigger))
		{
			// Claude: wait until the user leaves Play mode (forcing an exit can crash on legacy Animation cleanup)
			if (EditorApplication.isPlaying) return;
			try { File.Delete(PortTrigger); } catch {}
			ClaudePortV240.Run();
			return;
		}

		if (File.Exists(CopyTrigger))
		{
			if (EditorApplication.isPlaying) return;
			try { File.Delete(CopyTrigger); } catch {}
			RunCopy();
		}
	}

	private static void EnsureFolder(string folder)
	{
		if (AssetDatabase.IsValidFolder(folder)) return;
		string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
		EnsureFolder(parent);
		AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
	}

	private static void RunCopy()
	{
		var log = new System.Text.StringBuilder();
		if (File.Exists(CopyList))
		{
			foreach (string raw in File.ReadAllLines(CopyList))
			{
				string line = raw.Trim();
				if (line.Length == 0 || !line.Contains("|")) continue;
				string[] p = line.Split('|');
				string src = p[0].Trim(), dst = p[1].Trim();
				if (AssetDatabase.LoadAssetAtPath<Object>(dst) != null)
				{
					log.AppendLine("exists: " + dst);
					continue;
				}
				EnsureFolder(Path.GetDirectoryName(dst).Replace('\\', '/'));
				bool ok = AssetDatabase.CopyAsset(src, dst);
				log.AppendLine((ok ? "copied: " : "FAILED: ") + src + " -> " + dst);
			}
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
		}
		File.WriteAllText("Temp/claude_copy_assets.log", log.ToString());
		Debug.Log("[ClaudeTriggers] copy assets:\n" + log);
		if (File.Exists(CopyThenBuild))
		{
			File.Copy(CopyThenBuild, "Temp/custom_bundles.txt", true);
			File.WriteAllText("Temp/custom_target.txt", "Android");
			File.WriteAllText("Temp/build_custom_bundles.trigger", "1");
			try { File.Delete(CopyThenBuild); } catch {}
		}
	}
}
