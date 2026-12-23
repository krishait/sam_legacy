using System.Collections.Generic;
using System.Xml;

public class UEActionNameConf : UEXmlConfigBase
{
	public Dictionary<int, string> DictPlayerNormalAct = new Dictionary<int, string>();

	public Dictionary<int, string> DictNPCNormalAct = new Dictionary<int, string>();

	public Dictionary<int, string> DictMatterNormalAct = new Dictionary<int, string>();

	public Dictionary<int, string> DictActFormat = new Dictionary<int, string>();

	public Dictionary<int, string> DictWingAct = new Dictionary<int, string>();

	protected override void ParseData(XmlDocument document)
	{
		DictPlayerNormalAct.Clear();
		DictNPCNormalAct.Clear();
		XmlElement xmlElement = document["ActionNames"];
		foreach (XmlElement item in xmlElement)
		{
			switch (UEXmlTools.GetStr(item, "name"))
			{
			case "PlayerNames":
				foreach (XmlElement item2 in item)
				{
					int key5 = UEXmlTools.GetInt(item2, "id");
					string str5 = UEXmlTools.GetStr(item2, "name");
					DictPlayerNormalAct.Add(key5, str5);
				}
				break;
			case "NPCNames":
				foreach (XmlElement item3 in item)
				{
					int key4 = UEXmlTools.GetInt(item3, "id");
					string str4 = UEXmlTools.GetStr(item3, "name");
					DictNPCNormalAct.Add(key4, str4);
				}
				break;
			case "MatterNames":
				foreach (XmlElement item4 in item)
				{
					int key3 = UEXmlTools.GetInt(item4, "id");
					string str3 = UEXmlTools.GetStr(item4, "name");
					DictMatterNormalAct.Add(key3, str3);
				}
				break;
			case "ActionFormat":
				foreach (XmlElement item5 in item)
				{
					int key2 = UEXmlTools.GetInt(item5, "id");
					string str2 = UEXmlTools.GetStr(item5, "name");
					DictActFormat.Add(key2, str2);
				}
				break;
			case "WingNames":
				foreach (XmlElement item6 in item)
				{
					int key = UEXmlTools.GetInt(item6, "id");
					string str = UEXmlTools.GetStr(item6, "name");
					DictWingAct.Add(key, str);
				}
				break;
			}
		}
	}
}
