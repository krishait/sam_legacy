using System.Collections.Generic;
using System.Xml;

public class UEMountConf : UEXmlConfigBase
{
	public List<int> LstMountConf = new List<int>();

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["Minions"];
		if (xmlElement == null)
		{
			return;
		}
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("MountConf");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		foreach (XmlElement item2 in elementsByTagName[0])
		{
			int item = UEXmlTools.GetInt(item2, "id");
			LstMountConf.Add(item);
		}
	}
}
