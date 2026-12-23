// Claude: Editor-only check. Creating Temp/claude_wing_fx.trigger renders the prefabs listed in
// ClaudeCLI/wing_fx_query.txt (one Assets/... path per line) with their particles simulated for 1.5s,
// one PNG per prefab into ClaudeCLI/logs/wing_fx/, plus a report of renderers without material/shader/texture.
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ClaudeWingEffectPreview
{
	static ClaudeWingEffectPreview()
	{
		EditorApplication.update += CheckTrigger;
	}

	private static void CheckTrigger()
	{
		const string trigger = "Temp/claude_wing_fx.trigger";
		if (!File.Exists(trigger)) return;
		try { File.Delete(trigger); } catch { }
		Run();
	}

	public static void Run()
	{
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
		string outDir = Path.Combine(root, "ClaudeCLI", "logs", "wing_fx");
		Directory.CreateDirectory(outDir);
		var report = new StringBuilder();
		foreach (string raw in File.ReadAllLines(Path.Combine(root, "ClaudeCLI", "wing_fx_query.txt")))
		{
			string path = raw.Trim();
			if (path.Length == 0) continue;
			GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
			if (prefab == null) { report.AppendLine("MISSING " + path); continue; }
			GameObject inst = Object.Instantiate(prefab);
			inst.transform.position = Vector3.zero;
			foreach (Renderer r in inst.GetComponentsInChildren<Renderer>(true))
			{
				foreach (Material m in r.sharedMaterials)
				{
					if (m == null) { if (!(r is ParticleSystemRenderer) || ((ParticleSystemRenderer)r).enabled) report.AppendLine("  NO MAT " + prefab.name + "/" + r.name); continue; }
					if (m.shader == null || !m.shader.isSupported || m.shader.name == "Hidden/InternalErrorShader") report.AppendLine("  BAD SHADER " + m.name + " " + (m.shader != null ? m.shader.name : "null"));
					if (m.HasProperty("_MainTex") && m.GetTexture("_MainTex") == null) report.AppendLine("  NO _MainTex " + m.name + " (" + m.shader.name + ")");
				}
			}
			foreach (ParticleSystem ps in inst.GetComponentsInChildren<ParticleSystem>(true))
			{
				ps.Simulate(1.5f, false, true);
			}
			Bounds b = new Bounds(Vector3.zero, Vector3.one * 0.5f);
			foreach (Renderer r in inst.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
			float dim = Mathf.Clamp(Mathf.Max(b.size.x, b.size.y, b.size.z), 0.5f, 50f);
			GameObject camGo = new GameObject("ClaudeFxCam");
			Camera cam = camGo.AddComponent<Camera>();
			cam.clearFlags = CameraClearFlags.SolidColor;
			cam.backgroundColor = new Color(0.1f, 0.1f, 0.14f, 1f);
			cam.nearClipPlane = 0.01f;
			cam.farClipPlane = 500f;
			cam.transform.position = b.center + new Vector3(0f, 0f, -dim * 1.6f);
			cam.transform.LookAt(b.center);
			RenderTexture rt = new RenderTexture(512, 512, 24);
			cam.targetTexture = rt;
			cam.Render();
			RenderTexture.active = rt;
			Texture2D tex = new Texture2D(512, 512, TextureFormat.RGB24, false);
			tex.ReadPixels(new Rect(0, 0, 512, 512), 0, 0);
			tex.Apply();
			File.WriteAllBytes(Path.Combine(outDir, prefab.name + ".png"), tex.EncodeToPNG());
			cam.targetTexture = null;
			RenderTexture.active = null;
			Object.DestroyImmediate(rt);
			Object.DestroyImmediate(tex);
			Object.DestroyImmediate(camGo);
			Object.DestroyImmediate(inst);
			report.AppendLine("OK " + path + " bounds " + b.size);
		}
		File.WriteAllText(Path.Combine(outDir, "report.txt"), report.ToString(), new UTF8Encoding(false));
		Debug.Log("[ClaudeWingEffectPreview] " + outDir);
	}
}
