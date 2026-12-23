using System.Xml;
using UnityEngine;

public class OperateAddEffect : OperateBase
{
	private string dlgName;

	private string path;

	private string effectPath;

	public override void Init(XmlElement element, string param1)
	{
		base.Init(element, param1);
		dlgName = UEXmlTools.GetStr(element, "dlgName");
		path = UEXmlTools.GetStr(element, "path");
		effectPath = UEXmlTools.GetStr(element, "effect");
	}

	public override void Begin()
	{
		base.Begin();
		DlgPanel dialog = UEGlobal.GetUIMan().GetDialog(dlgName);
		if (dialog == null || !dialog.IsShow())
		{
			End();
			return;
		}
		Transform transform = dialog.transform.Find(path);
		if (transform != null)
		{
			effectPath = effectPath.Replace("/", "&");
			UEGlobal.AddUIEffect(effectPath, transform, callBack);
		}
	}

	private void callBack(UIEffect effect)
	{
		End();
	}
}
