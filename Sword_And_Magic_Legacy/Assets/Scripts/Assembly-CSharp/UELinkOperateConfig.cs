using System.Collections.Generic;
using System.Xml;
using UEEngine;

public class UELinkOperateConfig : UEXmlConfigBase
{
	private Dictionary<int, XmlElement> linkMap = new Dictionary<int, XmlElement>();

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["Links"];
		int num = -1;
		foreach (XmlElement item in xmlElement)
		{
			num = UEXmlTools.GetInt(item, "id");
			if (linkMap.ContainsKey(num))
			{
				UELogMan.LogError("LinkOperate.xml id不能重复 " + num);
			}
			linkMap[num] = item;
		}
	}

	public XmlElement GetLinkInfoById(int linkId)
	{
		XmlElement value;
		linkMap.TryGetValue(linkId, out value);
		return value;
	}
}
