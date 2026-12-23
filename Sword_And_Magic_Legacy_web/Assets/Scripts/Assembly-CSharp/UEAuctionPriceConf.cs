using System.Collections.Generic;
using System.Xml;

public class UEAuctionPriceConf : UEXmlConfigBase
{
	public struct PriceSection
	{
		public int LowPrice;

		public int HightPrice;
	}

	public Dictionary<int, PriceSection> Data = new Dictionary<int, PriceSection>();

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["root"];
		PriceSection value = default(PriceSection);
		foreach (XmlElement item in xmlElement)
		{
			value.LowPrice = UEXmlTools.GetInt(item, "lowPrice");
			value.HightPrice = UEXmlTools.GetInt(item, "hightPrice");
			int key = UEXmlTools.GetInt(item, "id");
			Data[key] = value;
		}
	}
}
