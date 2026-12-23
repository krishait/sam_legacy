using System.Collections.Generic;
using System.Xml;

public class UEAuctionConf : UEXmlConfigBase
{
	public class AuctionConfType
	{
		public string name;

		public int id;

		public List<AuctionConfType> subList = new List<AuctionConfType>();
	}

	public List<AuctionConfType> DataList = new List<AuctionConfType>();

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["root"];
		foreach (XmlElement item in xmlElement)
		{
			AuctionConfType info = GetInfo(item);
			DataList.Add(info);
			foreach (XmlElement item2 in item)
			{
				AuctionConfType info2 = GetInfo(item2);
				info.subList.Add(info2);
				foreach (XmlElement item3 in item2)
				{
					AuctionConfType info3 = GetInfo(item3);
					info2.subList.Add(info3);
				}
			}
		}
	}

	private AuctionConfType GetInfo(XmlElement conf)
	{
		AuctionConfType auctionConfType = new AuctionConfType();
		string str = UEXmlTools.GetStr(conf, "name");
		auctionConfType.name = UEXmlConfigMan.GetInstance().GetConfigText(str);
		auctionConfType.id = UEXmlTools.GetInt(conf, "id");
		return auctionConfType;
	}
}
