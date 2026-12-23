// Claude: Editor-only. Checks and repairs legacy animation clips of mount models.
// Start: Temp/claude_anim_fix.trigger, folders in Temp/claude_anim_fix.txt (one asset folder per line, e.g.
// Assets/bundleresources/model/npc/groundmount/ShiTouRenZuoQi). For every .anim under the folder:
//   - marks the clip Legacy (the engine plays clips through the legacy Animation component)
//   - sets wrapMode Loop for looping clips (everything except mount-up / run-stop clips)
//   - rebinds curve paths that do not exist in the folder's skeleton prefab, by bone name
// Optional Temp/claude_anim_fix_build.txt: bundle list, copied to Temp/custom_bundles.txt + build trigger afterwards.
// Log: ClaudeCLI/logs/anim_fix.txt
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ClaudeAnimFix
{
	private const string Trigger = "Temp/claude_anim_fix.trigger";
	private const string ListFile = "Temp/claude_anim_fix.txt";
	private const string BuildFile = "Temp/claude_anim_fix_build.txt";
	private static readonly string[] OneShot = { "shangzuoqi", "shangzuoji", "shanzuoji", "benpaohuanchong", "bnepaohuanchong" };

	static ClaudeAnimFix()
	{
		EditorApplication.update += Check;
	}

	private static void Check()
	{
		if (!File.Exists(Trigger)) return;
		if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlaying) return;
		try { File.Delete(Trigger); } catch {}
		Run();
	}

	[MenuItem("Claude/Fix Mount Animations")]
	public static void Run()
	{
		var log = new StringBuilder();
		string[] folders = File.Exists(ListFile) ? File.ReadAllLines(ListFile) : new string[0];
		foreach (string raw in folders)
		{
			string folder = raw.Trim().TrimEnd('/');
			if (folder.Length == 0) continue;
			try { FixFolder(folder, log); }
			catch (System.Exception ex) { log.AppendLine("ERROR " + folder + ": " + ex); }
		}
		AssetDatabase.SaveAssets();
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
		string outFile = Path.Combine(root, "ClaudeCLI", "logs", "anim_fix.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(outFile));
		File.WriteAllText(outFile, log.ToString(), new UTF8Encoding(false));
		Debug.Log("[ClaudeAnimFix]\n" + log);
		if (File.Exists(BuildFile))
		{
			File.Copy(BuildFile, "Temp/custom_bundles.txt", true);
			File.Delete(BuildFile);
			File.WriteAllText("Temp/build_custom_bundles.trigger", "1");
		}
	}

	private static Dictionary<string, string> BonePaths(GameObject prefab)
	{
		var d = new Dictionary<string, string>();
		foreach (Transform t in prefab.GetComponentsInChildren<Transform>(true))
		{
			if (t == prefab.transform) continue;
			string p = AnimationUtility.CalculateTransformPath(t, prefab.transform);
			if (!d.ContainsKey(t.name)) d[t.name] = p;
		}
		return d;
	}

	private static void FixFolder(string folder, StringBuilder log)
	{
		// skeleton = prefab in the folder (not a skin) with the most transforms
		GameObject skel = null;
		int best = -1;
		foreach (string guid in AssetDatabase.FindAssets("t:GameObject", new[] { folder }))
		{
			string p = AssetDatabase.GUIDToAssetPath(guid);
			if (p.Contains("MengPi") || Path.GetDirectoryName(p).Replace('\\', '/') != folder) continue;
			var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
			int n = go != null ? go.GetComponentsInChildren<Transform>(true).Length : 0;
			if (n > best) { best = n; skel = go; }
		}
		log.AppendLine("== " + folder + " skeleton=" + (skel != null ? AssetDatabase.GetAssetPath(skel) : "NONE"));
		var byName = skel != null ? BonePaths(skel) : new Dictionary<string, string>();
		var allPaths = new HashSet<string>(byName.Values);
		foreach (string guid in AssetDatabase.FindAssets("t:AnimationClip", new[] { folder }))
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			if (!path.EndsWith(".anim")) continue;
			var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
			if (clip == null) continue;
			var so = new SerializedObject(clip);
			var legacyProp = so.FindProperty("m_Legacy");
			bool wasLegacy = legacyProp != null && legacyProp.boolValue;
			WrapMode oldWrap = clip.wrapMode;
			if (legacyProp != null && !legacyProp.boolValue) { legacyProp.boolValue = true; so.ApplyModifiedPropertiesWithoutUndo(); }
			string lname = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
			bool loop = !OneShot.Contains(lname);
			clip.wrapMode = loop ? WrapMode.Loop : WrapMode.Once;
			// curve paths
			var bindings = AnimationUtility.GetCurveBindings(clip);
			int found = 0, rebound = 0, lost = 0;
			foreach (var b in bindings)
			{
				if (b.path.Length == 0 || allPaths.Contains(b.path)) { found++; continue; }
				string bone = b.path.Substring(b.path.LastIndexOf('/') + 1);
				string np;
				if (byName.TryGetValue(bone, out np))
				{
					var curve = AnimationUtility.GetEditorCurve(clip, b);
					AnimationUtility.SetEditorCurve(clip, b, null);
					var nb = b; nb.path = np;
					AnimationUtility.SetEditorCurve(clip, nb, curve);
					rebound++;
				}
				else lost++;
			}
			EditorUtility.SetDirty(clip);
			log.AppendLine(string.Format("  {0} legacy {1}->true wrap {2}->{3} len={4:0.00} curves={5} ok={6} rebound={7} unknown={8}",
				Path.GetFileName(path), wasLegacy, oldWrap, clip.wrapMode, clip.length, bindings.Length, found, rebound, lost));
		}
	}
}
