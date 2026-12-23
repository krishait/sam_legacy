// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
// Claude diagnostic tool: dumps DlgNormalDialog portrait state (camera, render texture,
// UITexture, model renderers) and saves the render texture to ClaudeCLI/logs/portrait.png.
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ClaudePortraitDump
{
	private static string Root { get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ClaudeCLI")); } }

	private static object F(object o, string name)
	{
		if (o == null) return null;
		for (System.Type t = o.GetType(); t != null; t = t.BaseType)
		{
			FieldInfo fi = t.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (fi != null) return fi.GetValue(o);
		}
		return null;
	}

	private static void DumpTree(Transform tr, StringBuilder sb, string indent)
	{
		sb.AppendLine(indent + tr.name + " active=" + tr.gameObject.activeInHierarchy + " layer=" + tr.gameObject.layer +
			" wpos=" + tr.position.ToString("F3") + " lscale=" + tr.lossyScale.ToString("F3"));
		Renderer r = tr.GetComponent<Renderer>();
		if (r != null)
		{
			sb.Append(indent + "  R " + r.GetType().Name + " enabled=" + r.enabled + " visible=" + r.isVisible + " bounds=" + r.bounds.center.ToString("F3") + "/" + r.bounds.size.ToString("F3"));
			foreach (Material m in r.sharedMaterials)
				sb.Append(" mat=" + (m == null ? "null" : m.name + "[" + (m.shader == null ? "null" : m.shader.name + " ok=" + m.shader.isSupported) + " q=" + m.renderQueue + "]"));
			sb.AppendLine();
		}
		for (int i = 0; i < tr.childCount; i++) DumpTree(tr.GetChild(i), sb, indent + "  ");
	}

	[MenuItem("Claude/Dump Portrait (Play)")]
	public static void Run()
	{
		var sb = new StringBuilder();
		try
		{
			DlgNormalDialog dlg = Object.FindObjectOfType<DlgNormalDialog>(true);
			if (dlg == null) { sb.AppendLine("no DlgNormalDialog"); return; }
			sb.AppendLine("dlg active=" + dlg.gameObject.activeInHierarchy);
			Camera cam = dlg.picCam;
			RenderTexture rt = F(dlg, "portraitTex") as RenderTexture;
			sb.AppendLine("modelPlayer=" + F(dlg, "modelPlayer") + " waitL=" + F(dlg, "waitLeftCallBack") + " waitR=" + F(dlg, "waitRightCallBack"));
			if (cam != null)
			{
				sb.AppendLine("cam go=" + cam.gameObject.activeInHierarchy + " enabled=" + cam.enabled + " pos=" + cam.transform.position.ToString("F3") +
					" rot=" + cam.transform.eulerAngles.ToString("F1") + " ortho=" + cam.orthographic + " size=" + cam.orthographicSize +
					" near=" + cam.nearClipPlane + " far=" + cam.farClipPlane + " mask=" + cam.cullingMask + " clear=" + cam.clearFlags +
					" bg=" + cam.backgroundColor + " target=" + (cam.targetTexture == null ? "null" : cam.targetTexture.name) +
					" depth=" + cam.depth + " rect=" + cam.rect + " lossyScale=" + cam.transform.lossyScale.ToString("F4"));
			}
			sb.AppendLine("rt=" + (rt == null ? "null" : rt.name + " " + rt.width + "x" + rt.height + " created=" + rt.IsCreated()));
			UITexture tex = dlg.texture;
			if (tex != null)
			{
				sb.AppendLine("uitex go=" + tex.gameObject.activeInHierarchy + " enabled=" + tex.enabled + " main=" + (tex.mainTexture == null ? "null" : tex.mainTexture.name) +
					" shader=" + (tex.shader == null ? "null" : tex.shader.name + " ok=" + tex.shader.isSupported) + " color=" + tex.color + " alpha=" + tex.alpha +
					" finalAlpha=" + tex.finalAlpha + " w=" + tex.width + " h=" + tex.height + " isVisible=" + tex.isVisible + " panel=" + (tex.panel == null ? "null" : tex.panel.name));
				object dc = F(tex, "drawCall");
				sb.AppendLine("drawCall=" + dc);
				UIDrawCall udc = dc as UIDrawCall;
				if (udc != null)
				{
					Material dm = F(udc, "mDynamicMat") as Material;
					sb.AppendLine("  dc depth=" + udc.depthStart + " rq=" + udc.renderQueue + " dynMat=" + (dm == null ? "null" : dm.name + " " + dm.shader.name + " tex=" + dm.mainTexture));
				}
			}
			if (dlg.leftDir != null) DumpTree(dlg.leftDir, sb, "L ");
			if (dlg.rightDir != null) DumpTree(dlg.rightDir, sb, "R ");

			if (cam != null && rt != null)
			{
				cam.Render();
				RenderTexture prev = RenderTexture.active;
				RenderTexture.active = rt;
				Texture2D t2 = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
				t2.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
				t2.Apply();
				RenderTexture.active = prev;
				int a0 = 0, a1 = 0, mid = 0;
				Color32[] px = t2.GetPixels32();
				foreach (Color32 c in px) { if (c.a == 0) a0++; else if (c.a == 255) a1++; else mid++; }
				sb.AppendLine("rt alpha: 0=" + a0 + " 255=" + a1 + " mid=" + mid + " center=" + t2.GetPixel(rt.width / 2, rt.height / 2));
				Color32[] opaque = new Color32[px.Length];
				for (int i = 0; i < px.Length; i++) opaque[i] = new Color32(px[i].r, px[i].g, px[i].b, 255);
				t2.SetPixels32(opaque);
				Directory.CreateDirectory(Path.Combine(Root, "logs"));
				File.WriteAllBytes(Path.Combine(Root, "logs", "portrait.png"), t2.EncodeToPNG());
				Object.DestroyImmediate(t2);
			}
		}
		catch (System.Exception e)
		{
			sb.AppendLine(e.ToString());
		}
		finally
		{
			Directory.CreateDirectory(Path.Combine(Root, "logs"));
			File.WriteAllText(Path.Combine(Root, "logs", "portrait_dump.txt"), sb.ToString());
			Debug.Log("[ClaudePortraitDump] written");
		}
	}
}
