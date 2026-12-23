using System.Xml;

public class OperateDlgPanel : OperateBase
{
	private string dlgName;

	private string callParam = string.Empty;

	private DlgPanel panel;

	public override void Init(XmlElement element, string param1)
	{
		base.Init(element, param1);
		if (element.HasAttribute("dlgName"))
		{
			dlgName = UEXmlTools.GetStr(element, "dlgName");
		}
		if (element.HasAttribute("param"))
		{
			callParam = UEXmlTools.GetStr(element, "param");
		}
	}

	public override void Begin()
	{
		base.Begin();
		panel = UEGlobal.GetUIMan().OpenDialog(dlgName);
		if (!(panel != null) || !panel.IsShow())
		{
			return;
		}
		if (!string.IsNullOrEmpty(callParam))
		{
			string str = callParam;
			if (!string.IsNullOrEmpty(param1))
			{
				str = callParam.Replace("{0}", param1);
			}
			panel.OperateCall(str);
		}
		End();
	}

	public override void Tick(float deltime)
	{
	}
}
