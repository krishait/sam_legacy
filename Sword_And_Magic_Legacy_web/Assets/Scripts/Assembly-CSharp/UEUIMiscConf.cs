using System.Collections.Generic;
using System.Xml;

public class UEUIMiscConf : UEXmlConfigBase
{
	public class LeagueBossConf
	{
		public string bossName;

		public string bossIconPath;

		public string awardDesc;
	}

	public List<LeagueBossConf> LstLeagueBossConf;

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["Root"];
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("LeagueBoss");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode = elementsByTagName[0];
			int num = UEXmlTools.GetInt((XmlElement)xmlNode, "BossNum");
			LstLeagueBossConf = new List<LeagueBossConf>();
			for (int i = 0; i < num; i++)
			{
				LeagueBossConf leagueBossConf = new LeagueBossConf();
				string str = UEXmlTools.GetStr((XmlElement)xmlNode, "BossName" + i);
				leagueBossConf.bossName = UEXmlConfigMan.GetInstance().GetConfigText(str);
				leagueBossConf.bossIconPath = UEXmlTools.GetStr((XmlElement)xmlNode, "BossIconPath" + i);
				string str2 = UEXmlTools.GetStr((XmlElement)xmlNode, "AwardDesc" + i);
				leagueBossConf.awardDesc = UEXmlConfigMan.GetInstance().GetConfigText(str2);
				leagueBossConf.bossIconPath = leagueBossConf.bossIconPath.Replace("\\", "&");
				LstLeagueBossConf.Add(leagueBossConf);
			}
		}
	}
}
