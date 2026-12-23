using System.Collections.Generic;
using System.Xml;

public class UEGemComposeConf : UEXmlConfigBase
{
	public struct GemComposeInfo
	{
		public uint id;

		public string icon;

		public string name;

		public uint matrrialGemId;
	}

	public struct GemTypeInfo
	{
		public string name;

		public string icon;

		public List<GemComposeInfo> Gems;
	}

	public List<GemTypeInfo> typeList = new List<GemTypeInfo>();

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["Root"];
		foreach (XmlElement item3 in xmlElement)
		{
			GemTypeInfo item = default(GemTypeInfo);
			string str = UEXmlTools.GetStr(item3, "name");
			item.name = UEXmlConfigMan.GetInstance().GetConfigText(str);
			item.icon = UEXmlTools.GetStr(item3, "icon");
			item.Gems = new List<GemComposeInfo>();
			foreach (XmlElement item4 in item3)
			{
				GemComposeInfo item2 = new GemComposeInfo
				{
					id = UEXmlTools.GetUInt(item4, "id")
				};
				str = UEXmlTools.GetStr(item4, "name");
				item2.name = UEXmlConfigMan.GetInstance().GetConfigText(str);
				item2.icon = UEXmlTools.GetStr(item4, "icon");
				item2.matrrialGemId = UEXmlTools.GetUInt(item4, "materialGemId");
				item.Gems.Add(item2);
			}
			typeList.Add(item);
		}
	}
}
