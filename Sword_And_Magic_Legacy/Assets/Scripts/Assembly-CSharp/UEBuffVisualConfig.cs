using System.Collections.Generic;
using System.Xml;
using UEEngine;

public class UEBuffVisualConfig : UEXmlConfigBase
{
	private static Dictionary<int, UEBuffVisual> _buffVisualDic = new Dictionary<int, UEBuffVisual>();

	public static UEBuffVisual GetBuffVisualById(int id)
	{
		UEBuffVisual value = null;
		_buffVisualDic.TryGetValue(id, out value);
		return value;
	}

	protected override void ParseData(XmlDocument document)
	{
		_buffVisualDic.Clear();
		XmlElement xmlElement = document["BuffVisualList"];
		foreach (XmlElement item in xmlElement)
		{
			UEBuffVisual uEBuffVisual = new UEBuffVisual();
			uEBuffVisual.id = UEXmlTools.GetInt(item, "id");
			uEBuffVisual.actName = UEXmlTools.GetStr(item, "actName", false);
			uEBuffVisual.actDuration = UEXmlTools.GetInt(item, "actDuration", false);
			uEBuffVisual.effectName = item.SelectSingleNode("effectPath").InnerText;
			uEBuffVisual.bindPoint = UEXmlTools.GetStr(item, "bindPoint", false);
			uEBuffVisual.isFollow = UEXmlTools.GetInt(item, "isFollow") > 0;
			uEBuffVisual.setScale = UEXmlTools.GetFloat(item, "changeScale");
			uEBuffVisual.shaderType = (BuffVisualShaderType)UEXmlTools.GetInt(item, "shaderType", false);
			if (!_buffVisualDic.ContainsKey(uEBuffVisual.id))
			{
				_buffVisualDic.Add(uEBuffVisual.id, uEBuffVisual);
			}
			else
			{
				UELogMan.LogError("BuffVisualConfig Error, already Contains key " + uEBuffVisual.id);
			}
		}
	}
}
