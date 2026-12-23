using System.Collections.Generic;
using System.Xml;
using UEPlatform;

public class UEChargeConf : UEXmlConfigBase
{
	public enum ItemType
	{
		ACTIVITY = 0,
		CASH = 1
	}

	public class ItemConf
	{
		public string itemID;

		public string itemName;

		public string itemDes;

		public string itemPrice;

		public string priceRate;

		public int activityID;

		public string cashAdd;

		public ItemType itemType;

		public int itemSubType;

		public string vipWeight;

		public string channelID;

		public int reportID;
	}

	public List<ItemConf> data = new List<ItemConf>();

	protected override void ParseData(XmlDocument document)
	{
		data.Clear();
		List<ItemConf> list = new List<ItemConf>();
		XmlElement xmlElement = document["root"];
		foreach (XmlElement item in xmlElement)
		{
			ItemConf itemConf = new ItemConf();
			itemConf.itemID = UEXmlTools.GetStr(item, "itemID");
			itemConf.itemName = UEXmlTools.GetStr(item, "itemName");
			itemConf.itemDes = UEXmlTools.GetStr(item, "itemDes");
			itemConf.itemPrice = UEXmlTools.GetStr(item, "itemPrice");
			itemConf.priceRate = UEXmlTools.GetStr(item, "priceRate");
			itemConf.activityID = UEXmlTools.GetInt(item, "activityID");
			itemConf.cashAdd = UEXmlTools.GetStr(item, "cashAdd");
			itemConf.itemType = (ItemType)UEXmlTools.GetInt(item, "itemType");
			itemConf.itemSubType = UEXmlTools.GetInt(item, "itemSubType");
			itemConf.vipWeight = UEXmlTools.GetStr(item, "vipWeight");
			itemConf.channelID = UEXmlTools.GetStr(item, "channelID", false);
			if (string.IsNullOrEmpty(itemConf.channelID))
			{
				list.Add(itemConf);
			}
			else if (itemConf.channelID.Equals(Platform.GameID.ToString()))
			{
				data.Add(itemConf);
			}
			itemConf.reportID = UEXmlTools.GetInt(item, "reportId", false);
		}
		if (data.Count < 1)
		{
			data = list;
		}
	}

	public ItemConf GetChargeItemData(string itemID)
	{
		for (int i = 0; i < data.Count; i++)
		{
			if (data[i].itemID.Equals(itemID))
			{
				return data[i];
			}
		}
		return null;
	}

	public ItemConf GetChargeItemData(int index)
	{
		if (index < data.Count)
		{
			return data[index];
		}
		return null;
	}
}
