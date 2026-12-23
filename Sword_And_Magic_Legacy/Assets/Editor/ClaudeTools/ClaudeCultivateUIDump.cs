// Deprecated Unity find/shader APIs are fine for these editor-only tools.
#pragma warning disable 0618
// Claude: Editor-only helper. "Claude/Dump Cultivate Info UI (Play)" writes the hierarchy of the open
// DlgCommonCultivateInfo (widgets with bounds relative to the dialog root, labels with text/font) and the
// weapon preview roots / loaded model to ClaudeCLI/logs/cultivate_ui.txt.
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ClaudeCultivateUIDump
{
	[MenuItem("Claude/Dump Cultivate Info UI (Play)")]
	public static void Run()
	{
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
		string outFile = Path.Combine(root, "ClaudeCLI", "logs", "cultivate_ui.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(outFile));
		var sb = new StringBuilder();
		try
		{
			DlgCommonCultivateInfo info = Object.FindFirstObjectByType<DlgCommonCultivateInfo>(FindObjectsInactive.Exclude);
			if (info == null)
			{
				sb.AppendLine("no active DlgCommonCultivateInfo");
			}
			else
			{
				sb.AppendLine("== DlgCommonCultivateInfo " + UEUITools.GetHierarchy(info.gameObject));
				Dump(sb, info.transform, info.transform, 0);
				DlgCommonCultivateUpgradeChild up = Object.FindFirstObjectByType<DlgCommonCultivateUpgradeChild>(FindObjectsInactive.Include);
				if (up != null)
				{
					sb.AppendLine("== UpgradeChild " + UEUITools.GetHierarchy(up.gameObject));
					Dump(sb, up.transform, info.transform, 0);
				}
				DlgWeaponPreivew wp = Object.FindFirstObjectByType<DlgWeaponPreivew>(FindObjectsInactive.Include);
				if (wp != null)
				{
					sb.AppendLine("== DlgWeaponPreivew " + UEUITools.GetHierarchy(wp.gameObject) + " active=" + wp.gameObject.activeInHierarchy);
					foreach (string f in new[] { "_modelRoot_single", "_modelRoot_Dancer", "_modelDoubleRoot", "_modelRoot_left", "_modelRoot_right" })
					{
						Transform t = typeof(DlgWeaponPreivew).GetField(f).GetValue(wp) as Transform;
						if (t == null) { sb.AppendLine(f + " null"); continue; }
						sb.AppendLine(string.Format("{0} {1} worldPos={2} lpos={3} lrot={4} lscale={5} layer={6}", f, UEUITools.GetHierarchy(t.gameObject), V(t.position), V(t.localPosition), V(t.localEulerAngles), V(t.localScale), t.gameObject.layer));
						for (int i = 0; i < t.childCount; i++)
						{
							Transform c = t.GetChild(i);
							sb.AppendLine(string.Format("   child {0} lpos={1} lrot={2} lscale={3}", c.name, V(c.localPosition), V(c.localEulerAngles), V(c.localScale)));
							foreach (Renderer r in c.GetComponentsInChildren<Renderer>(true))
							{
								sb.AppendLine(string.Format("      r {0} bounds c={1} s={2}", r.name, V(r.bounds.center), V(r.bounds.size)));
							}
						}
					}
					Camera cam = DlgRoot.Instance != null ? DlgRoot.Instance.Camera3DViewport : null;
					if (cam != null)
					{
						sb.AppendLine(string.Format("Camera3DViewport pos={0} rot={1} ortho={2} size={3} fov={4} rect={5}", V(cam.transform.position), V(cam.transform.eulerAngles), cam.orthographic, cam.orthographicSize, cam.fieldOfView, cam.rect));
					}
				}
			}
		}
		catch (System.Exception e)
		{
			sb.AppendLine("EXCEPTION " + e);
		}
		File.WriteAllText(outFile, sb.ToString());
		Debug.Log("[ClaudeCultivateUIDump] written " + outFile);
	}

	private static string V(Vector3 v)
	{
		return string.Format("({0:0.###},{1:0.###},{2:0.###})", v.x, v.y, v.z);
	}

	private static void Dump(StringBuilder sb, Transform t, Transform rel, int depth)
	{
		var line = new StringBuilder();
		line.Append(new string(' ', depth * 2)).Append(t.name).Append(t.gameObject.activeSelf ? "" : " [off]");
		line.Append(" lpos=").Append(V(t.localPosition));
		UIWidget w = t.GetComponent<UIWidget>();
		if (w != null)
		{
			Bounds b = NGUIMath.CalculateRelativeWidgetBounds(rel, t, true, false);
			line.AppendFormat(" {0} {1}x{2} depth={3} rel=[{4:0},{5:0} .. {6:0},{7:0}]", w.GetType().Name, w.width, w.height, w.depth, b.min.x, b.min.y, b.max.x, b.max.y);
			UILabel l = w as UILabel;
			if (l != null)
			{
				line.AppendFormat(" text=\"{0}\" font={1} trueType={2} size={3} color={4}", l.text, l.bitmapFont != null ? l.bitmapFont.name : "-", l.trueTypeFont != null ? l.trueTypeFont.name : "-", l.fontSize, l.color);
			}
			UISprite s = w as UISprite;
			if (s != null)
			{
				line.AppendFormat(" sprite={0}/{1}", s.atlas != null ? ((Object)s.atlas).name : "-", s.spriteName);
			}
		}
		foreach (MonoBehaviour mb in t.GetComponents<MonoBehaviour>())
		{
			if (mb is DlgObject) line.Append(" <").Append(mb.GetType().Name).Append(">");
		}
		sb.AppendLine(line.ToString());
		if (depth > 12) return;
		for (int i = 0; i < t.childCount; i++)
		{
			Dump(sb, t.GetChild(i), rel, depth + 1);
		}
	}
}
