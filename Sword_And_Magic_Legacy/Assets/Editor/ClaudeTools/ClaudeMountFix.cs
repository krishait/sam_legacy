// Claude: Editor-only. Repairs ported mount skin prefabs.
// Start: Temp/claude_mount_fix.trigger, commands in Temp/claude_mount_fix.txt (one per line):
//   shader|<prefab path>                      materials with missing/error shader -> UE/Mount/Mount, remove missing scripts
//   retex|<prefab path>|<png asset path>|<new material name>
//        move png next to the prefab's current main texture, copy the prefab's material to <new material name>.mat
//        beside the original material, set _MainTex to the png and assign the new material to the prefab renderer
//   copynode|<src prefab>|<dst prefab>|<node name>
//        copy the node (with child transforms, no components) under the bone of the same parent name in dst, same local TRS
//   addnode|<prefab>|<parent bone name>|<new name>|px,py,pz|qx,qy,qz,qw
// Optional Temp/claude_mount_fix_build.txt: bundle list; after the fix it is copied to Temp/custom_bundles.txt
// and Temp/build_custom_bundles.trigger is created.
// Then runs ClaudeMountCheck (Temp/claude_mount_check.txt). Log: ClaudeCLI/logs/mount_fix.txt
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ClaudeMountFix
{
	private const string Trigger = "Temp/claude_mount_fix.trigger";
	private const string Trigger2 = "Temp/claude_mount_fix_v2.trigger";
	private const string ListFile = "Temp/claude_mount_fix.txt";
	private const string BuildFile = "Temp/claude_mount_fix_build.txt";
	private const string MountShader = "UE/Mount/Mount";

	static ClaudeMountFix()
	{
		EditorApplication.update += Check;
	}

	private static void Check()
	{
		// v2 trigger: only seen by this version (has copynode/addnode), so it never runs on the old compiled code
		string trig = File.Exists(Trigger2) ? Trigger2 : (File.Exists(Trigger) ? Trigger : null);
		if (trig == null) return;
		if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlaying) return;
		try { File.Delete(trig); } catch {}
		Run();
	}

	[MenuItem("Claude/Fix Mount Prefabs")]
	public static void Run()
	{
		var log = new StringBuilder();
		string[] lines = File.Exists(ListFile) ? File.ReadAllLines(ListFile) : new string[0];
		Shader shader = Shader.Find(MountShader);
		log.AppendLine("shader " + MountShader + " found=" + (shader != null));
		foreach (string raw in lines)
		{
			string line = raw.Trim();
			if (line.Length == 0) continue;
			string[] p = line.Split('|');
			try
			{
				if (p[0] == "shader") FixShader(p[1], shader, log);
				else if (p[0] == "retex") Retex(p[1], p[2], p[3], shader, log);
				else if (p[0] == "copynode") CopyNode(p[1], p[2], p[3], log);
				else if (p[0] == "addnode") AddNode(p[1], p[2], p[3], p[4], p[5], log);
			}
			catch (System.Exception ex)
			{
				log.AppendLine("ERROR " + line + " : " + ex);
			}
		}
		AssetDatabase.SaveAssets();
		AssetDatabase.Refresh();
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
		string outFile = Path.Combine(root, "ClaudeCLI", "logs", "mount_fix.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(outFile));
		File.WriteAllText(outFile, log.ToString(), new UTF8Encoding(false));
		Debug.Log("[ClaudeMountFix]\n" + log);
		try { ClaudeMountCheck.Run(); } catch (System.Exception ex) { Debug.LogError("[ClaudeMountFix] check failed: " + ex); }
		if (File.Exists(BuildFile))
		{
			File.Copy(BuildFile, "Temp/custom_bundles.txt", true);
			File.Delete(BuildFile);
			File.WriteAllText("Temp/build_custom_bundles.trigger", "1");
		}
	}

	private static string OldShaderGuid(string matPath)
	{
		try
		{
			string txt = File.ReadAllText(matPath);
			Match m = Regex.Match(txt, @"m_Shader: \{fileID: (-?\d+), guid: ([0-9a-f]+)");
			return m.Success ? (m.Groups[2].Value + "/" + m.Groups[1].Value) : "?";
		}
		catch { return "?"; }
	}

	private static void FixShader(string prefabPath, Shader shader, StringBuilder log)
	{
		GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
		if (root == null) { log.AppendLine("MISSING PREFAB " + prefabPath); return; }
		int removed = 0;
		foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
			removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
		foreach (var r in root.GetComponentsInChildren<Renderer>(true))
		{
			foreach (var m in r.sharedMaterials)
			{
				if (m == null) { log.AppendLine(prefabPath + " NULL material"); continue; }
				string mp = AssetDatabase.GetAssetPath(m);
				string before = m.shader != null ? m.shader.name : "null";
				if ((m.shader == null || m.shader.name == "Hidden/InternalErrorShader") && shader != null)
				{
					string oldGuid = OldShaderGuid(mp);
					m.shader = shader;
					EditorUtility.SetDirty(m);
					log.AppendLine("shader fixed " + mp + " old=" + before + " oldGuid=" + oldGuid);
				}
				Texture tex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
				log.AppendLine("  " + prefabPath + " mat=" + mp + " shader=" + m.shader.name + " tex=" + (tex != null ? AssetDatabase.GetAssetPath(tex) : "NONE"));
			}
		}
		PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
		PrefabUtility.UnloadPrefabContents(root);
		log.AppendLine("prefab " + prefabPath + " removedMissingScripts=" + removed);
	}

	private static void Retex(string prefabPath, string pngPath, string newMatName, Shader shader, StringBuilder log)
	{
		GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
		if (root == null) { log.AppendLine("MISSING PREFAB " + prefabPath); return; }
		var smr = root.GetComponentInChildren<SkinnedMeshRenderer>(true);
		Material src = smr != null ? smr.sharedMaterial : null;
		if (src == null) { log.AppendLine("no material in " + prefabPath); PrefabUtility.UnloadPrefabContents(root); return; }
		string srcMatPath = AssetDatabase.GetAssetPath(src);
		Texture srcTex = src.HasProperty("_MainTex") ? src.GetTexture("_MainTex") : null;
		string texDir = srcTex != null ? Path.GetDirectoryName(AssetDatabase.GetAssetPath(srcTex)) : Path.GetDirectoryName(srcMatPath);
		string newTexPath = (texDir + "/" + Path.GetFileName(pngPath)).Replace('\\', '/');
		if (AssetDatabase.LoadAssetAtPath<Texture2D>(newTexPath) == null)
		{
			string err = AssetDatabase.MoveAsset(pngPath, newTexPath);
			if (!string.IsNullOrEmpty(err)) { log.AppendLine("move failed " + pngPath + " -> " + newTexPath + ": " + err); newTexPath = pngPath; }
		}
		// copy importer settings from the original texture
		var srcImp = srcTex != null ? AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(srcTex)) as TextureImporter : null;
		var dstImp = AssetImporter.GetAtPath(newTexPath) as TextureImporter;
		if (srcImp != null && dstImp != null)
		{
			var s = new TextureImporterSettings();
			srcImp.ReadTextureSettings(s);
			dstImp.SetTextureSettings(s);
			dstImp.SetPlatformTextureSettings(srcImp.GetPlatformTextureSettings("Android"));
			dstImp.SaveAndReimport();
		}
		Texture2D newTex = AssetDatabase.LoadAssetAtPath<Texture2D>(newTexPath);
		string newMatPath = (Path.GetDirectoryName(srcMatPath) + "/" + newMatName + ".mat").Replace('\\', '/');
		Material nm = AssetDatabase.LoadAssetAtPath<Material>(newMatPath);
		if (nm == null)
		{
			nm = new Material(src);
			AssetDatabase.CreateAsset(nm, newMatPath);
		}
		if ((nm.shader == null || nm.shader.name == "Hidden/InternalErrorShader") && shader != null) nm.shader = shader;
		nm.SetTexture("_MainTex", newTex);
		EditorUtility.SetDirty(nm);
		smr.sharedMaterial = nm;
		PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
		PrefabUtility.UnloadPrefabContents(root);
		log.AppendLine("retex " + prefabPath + " mat=" + newMatPath + " tex=" + newTexPath + " (from " + srcMatPath + ")");
	}

	private static Transform FindDeep(Transform root, string name)
	{
		foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
			if (t.name == name) return t;
		return null;
	}

	private static void CloneTransforms(Transform src, Transform dstParent)
	{
		var go = new GameObject(src.name);
		go.transform.SetParent(dstParent, false);
		go.transform.localPosition = src.localPosition;
		go.transform.localRotation = src.localRotation;
		go.transform.localScale = src.localScale;
		for (int i = 0; i < src.childCount; i++) CloneTransforms(src.GetChild(i), go.transform);
	}

	private static void CopyNode(string srcPath, string dstPath, string node, StringBuilder log)
	{
		var srcGo = AssetDatabase.LoadAssetAtPath<GameObject>(srcPath);
		Transform srcNode = srcGo != null ? FindDeep(srcGo.transform, node) : null;
		if (srcNode == null || srcNode.parent == null) { log.AppendLine("copynode: no " + node + " in " + srcPath); return; }
		GameObject root = PrefabUtility.LoadPrefabContents(dstPath);
		if (root == null) { log.AppendLine("MISSING PREFAB " + dstPath); return; }
		if (FindDeep(root.transform, node) != null) { log.AppendLine("copynode: " + dstPath + " already has " + node); PrefabUtility.UnloadPrefabContents(root); return; }
		Transform parent = FindDeep(root.transform, srcNode.parent.name);
		if (parent == null) { log.AppendLine("copynode: no parent " + srcNode.parent.name + " in " + dstPath); PrefabUtility.UnloadPrefabContents(root); return; }
		CloneTransforms(srcNode, parent);
		log.AppendLine("copynode " + node + " (" + srcNode.childCount + " children) from " + srcPath + " -> " + dstPath + " under " + parent.name);
		PrefabUtility.SaveAsPrefabAsset(root, dstPath);
		PrefabUtility.UnloadPrefabContents(root);
	}

	private static float[] Floats(string csv)
	{
		string[] a = csv.Split(',');
		var r = new float[a.Length];
		for (int i = 0; i < a.Length; i++) r[i] = float.Parse(a[i].Trim(), System.Globalization.CultureInfo.InvariantCulture);
		return r;
	}

	private static void AddNode(string prefabPath, string parentName, string name, string pos, string rot, StringBuilder log)
	{
		GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
		if (root == null) { log.AppendLine("MISSING PREFAB " + prefabPath); return; }
		if (FindDeep(root.transform, name) != null) { log.AppendLine("addnode: " + prefabPath + " already has " + name); PrefabUtility.UnloadPrefabContents(root); return; }
		Transform parent = FindDeep(root.transform, parentName);
		if (parent == null) { log.AppendLine("addnode: no parent " + parentName + " in " + prefabPath); PrefabUtility.UnloadPrefabContents(root); return; }
		float[] p = Floats(pos), q = Floats(rot);
		var go = new GameObject(name);
		go.transform.SetParent(parent, false);
		go.transform.localPosition = new Vector3(p[0], p[1], p[2]);
		go.transform.localRotation = new Quaternion(q[0], q[1], q[2], q[3]);
		go.transform.localScale = Vector3.one;
		log.AppendLine("addnode " + name + " under " + parentName + " in " + prefabPath + " world fwd=" + go.transform.forward + " up=" + go.transform.up + " pos=" + go.transform.position);
		PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
		PrefabUtility.UnloadPrefabContents(root);
	}
}
