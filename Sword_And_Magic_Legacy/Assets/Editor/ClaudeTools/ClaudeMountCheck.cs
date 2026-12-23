// Claude: Editor-only. Checks mount model prefabs for broken references.
// Start: create Temp/claude_mount_check.trigger (list of prefab paths in Temp/claude_mount_check.txt, one per line).
// Waits until Temp/claude_copy_assets.trigger is gone (so freshly copied prefabs are imported first).
// Result: ClaudeCLI/logs/mount_check.txt
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ClaudeMountCheck
{
	private const string Trigger = "Temp/claude_mount_check.trigger";
	private const string ListFile = "Temp/claude_mount_check.txt";

	static ClaudeMountCheck()
	{
		EditorApplication.update += Check;
	}

	private static void Check()
	{
		if (!File.Exists(Trigger)) return;
		if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlaying) return;
		if (File.Exists("Temp/claude_copy_assets.trigger")) return;
		try { File.Delete(Trigger); } catch {}
		Run();
	}

	[MenuItem("Claude/Check Mount Prefabs")]
	public static void Run()
	{
		var sb = new StringBuilder();
		string[] lines = File.Exists(ListFile) ? File.ReadAllLines(ListFile) : new string[0];
		foreach (string raw in lines)
		{
			string path = raw.Trim();
			if (path.Length == 0) continue;
			GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
			if (go == null)
			{
				sb.AppendLine("MISSING PREFAB\t" + path);
				continue;
			}
			int missingScripts = 0;
			foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
			{
				missingScripts += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
			}
			var line = new StringBuilder();
			line.Append(path).Append("\tmissingScripts=").Append(missingScripts);
			var smrs = go.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			var mrs = go.GetComponentsInChildren<MeshFilter>(true);
			line.Append("\tskinned=").Append(smrs.Length).Append("\tmeshFilters=").Append(mrs.Length);
			bool bad = false;
			foreach (var smr in smrs)
			{
				line.Append("\t[").Append(smr.name).Append(" mesh=").Append(smr.sharedMesh != null ? smr.sharedMesh.name + "/" + smr.sharedMesh.vertexCount + "v" : "NULL");
				if (smr.sharedMesh == null) bad = true;
				foreach (var m in smr.sharedMaterials)
				{
					if (m == null) { line.Append(" mat=NULL"); bad = true; continue; }
					line.Append(" mat=").Append(m.name).Append("(").Append(m.shader != null ? m.shader.name : "NO SHADER").Append(")");
					if (m.shader == null || m.shader.name == "Hidden/InternalErrorShader") bad = true;
					Texture tex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
					line.Append(" tex=").Append(tex != null ? tex.name : "none");
				}
				line.Append("]");
			}
			foreach (var mf in mrs)
			{
				line.Append("\t[").Append(mf.name).Append(" mesh=").Append(mf.sharedMesh != null ? mf.sharedMesh.name : "NULL").Append("]");
				if (mf.sharedMesh == null) bad = true;
			}
			var anim = go.GetComponentInChildren<Animation>(true);
			if (anim != null) line.Append("\tanimation=yes");
			sb.AppendLine((bad ? "BAD\t" : "OK\t") + line);
		}
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
		string outFile = Path.Combine(root, "ClaudeCLI", "logs", "mount_check.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(outFile));
		File.WriteAllText(outFile, sb.ToString(), new UTF8Encoding(false));
		Debug.Log("[ClaudeMountCheck] " + outFile + "\n" + sb);
	}
}
