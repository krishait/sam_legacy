// Claude test tool: opens a NORMAL-type talk dialog (DlgNormalDialog) in Play mode
// so the 3D portrait can be checked without playing through a quest.
// Optional: ClaudeCLI/dialog_test.txt with a talk id on the first line.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UEEngine;
using UnityEditor;
using UnityEngine;

public static class ClaudeDialogTest
{
	private static string Root { get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ClaudeCLI")); } }

	[MenuItem("Claude/Test Normal Dialog (Play)")]
	public static void Run()
	{
		var log = new StringBuilder();
		try
		{
			if (!Application.isPlaying) { log.AppendLine("Not in Play mode"); return; }
			DataMan dm = UEGlobal.GetDataMan();
			if (dm == null) { log.AppendLine("DataMan null"); return; }

			uint forced = 0;
			string cfg = Path.Combine(Root, "dialog_test.txt");
			if (File.Exists(cfg))
			{
				string[] lines = File.ReadAllLines(cfg);
				if (lines.Length > 0) uint.TryParse(lines[0].Trim(), out forced);
			}

			uint pick = forced;
			if (pick == 0)
			{
				FieldInfo fi = typeof(DataMan).GetField("mLstID2WapDict", BindingFlags.NonPublic | BindingFlags.Instance);
				IList lst = fi.GetValue(dm) as IList;
				IDictionary dict = lst[(int)ID_SPACE.ID_SPACE_TALK] as IDictionary;
				var keys = new List<uint>();
				foreach (object k in dict.Keys) keys.Add((uint)k);
				keys.Sort();
				int shown = 0;
				foreach (uint id in keys)
				{
					DATA_TYPE dt;
					TALK_PROC tp = dm.GetData(id, ID_SPACE.ID_SPACE_TALK, out dt) as TALK_PROC;
					if (tp == null || tp.type != TALK_PROC.TalkType.NORMAL) continue;
					if (shown < 40)
					{
						log.AppendLine("talk " + id + " model=" + tp.modelID + " dir=" + tp.modelDir + " next=" + tp.nextDialogID);
						shown++;
					}
					if (pick == 0 && tp.modelID > 0) pick = id;
				}
			}
			log.AppendLine("PICK " + pick);
			if (pick != 0 && UEGlobal.GetDialogMan() != null)
			{
				bool ok = UEGlobal.GetDialogMan().ShowTalk(pick, default(UETalkType));
				log.AppendLine("ShowTalk " + ok);
			}
		}
		catch (System.Exception e)
		{
			log.AppendLine(e.ToString());
		}
		finally
		{
			Directory.CreateDirectory(Path.Combine(Root, "logs"));
			File.WriteAllText(Path.Combine(Root, "logs", "dialog_test.txt"), log.ToString());
			Debug.Log("[ClaudeDialogTest] " + log.ToString());
		}
	}
}
