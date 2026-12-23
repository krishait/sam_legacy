// Claude: Editor-only helper. "Claude/Dump Cultivate Storages (Play)" writes the package lists of the
// general growth storages from the loaded game data (same data as the server) and whether every package
// has a COMMON_CULTIVATE_PACKAGE_CONFIG, to ClaudeCLI/logs/cultivate_data.txt.
// Storage ids are read from ClaudeCLI/cultivate_storages.txt (one per line), default 23786 23098 23407.
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ClaudeCultivateDataDump
{
	[MenuItem("Claude/Dump Cultivate Storages (Play)")]
	public static void Run()
	{
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
		string outFile = Path.Combine(root, "ClaudeCLI", "logs", "cultivate_data.txt");
		string query = Path.Combine(root, "ClaudeCLI", "cultivate_storages.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(outFile));
		var ids = new List<uint> { 23786u, 23098u, 23407u };
		if (File.Exists(query))
		{
			ids.Clear();
			foreach (string l in File.ReadAllLines(query))
			{
				uint v;
				if (uint.TryParse(l.Trim(), out v)) ids.Add(v);
			}
		}
		var sb = new StringBuilder();
		try
		{
			foreach (uint id in ids)
			{
				COMMON_CULTIVATE_STORAGE_CONFIG st = UEDataUtil.GetCommonCultivateStorageConfig(id);
				if (st == null)
				{
					sb.AppendLine("storage " + id + " NOT FOUND");
					continue;
				}
				sb.AppendLine("storage " + id + " belong=" + st.cultivate_belong);
				for (int i = 0; i < st.cultivate_package_ids.Length; i++)
				{
					uint p = st.cultivate_package_ids[i];
					if (p == 0) continue;
					COMMON_CULTIVATE_PACKAGE_CONFIG pc = UEDataUtil.GetCommonCultivatePackageConfig(p);
					sb.AppendLine(string.Format("  pack {0} cfg={1} active_stage={2} max_stage={3} name={4}", p, pc != null, pc != null ? pc.active_stage : -1, pc != null ? pc.max_stage : -1, pc != null ? Name(pc) : ""));
				}
			}
		}
		catch (System.Exception e)
		{
			sb.AppendLine("EXCEPTION " + e);
		}
		File.WriteAllText(outFile, sb.ToString());
		Debug.Log("[ClaudeCultivateDataDump] written " + outFile);
	}

	private static string Name(object cfg)
	{
		var f = cfg.GetType().GetField("name");
		if (f == null) return "";
		object v = f.GetValue(cfg);
		return v == null ? "" : v.ToString();
	}
}
