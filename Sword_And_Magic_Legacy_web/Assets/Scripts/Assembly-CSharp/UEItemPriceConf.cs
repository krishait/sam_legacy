using System.Collections.Generic;
using System.Xml;

public class UEItemPriceConf : UEXmlConfigBase
{
	public enum CostType
	{
		INVALID = -1,
		BIND_CASH = 0,
		CASH = 1
	}

	private class ItemBuyInfo
	{
		public CostType costType;

		public int price;

		public int maxCount;
	}

	private Dictionary<int, ItemBuyInfo> mDictItemPrice;

	private void InitDic()
	{
		mDictItemPrice = new Dictionary<int, ItemBuyInfo>();
	}

	protected override void ParseData(XmlDocument document)
	{
		InitDic();
		XmlElement xmlElement = document["ItemPriceConfig"];
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("BindCashPriceList");
		mDictItemPrice.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode = elementsByTagName[0];
			if (xmlNode != null)
			{
				foreach (XmlElement item in xmlNode)
				{
					int key = UEXmlTools.GetInt(item, "tid");
					int price = UEXmlTools.GetInt(item, "needCash");
					int maxCount = UEXmlTools.GetInt(item, "maxCount", false);
					ItemBuyInfo itemBuyInfo = new ItemBuyInfo();
					itemBuyInfo.costType = CostType.BIND_CASH;
					itemBuyInfo.maxCount = maxCount;
					itemBuyInfo.price = price;
					mDictItemPrice.Add(key, itemBuyInfo);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("CashPriceList");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		XmlNode xmlNode2 = elementsByTagName[0];
		if (xmlNode2 == null)
		{
			return;
		}
		foreach (XmlElement item2 in xmlNode2)
		{
			int key2 = UEXmlTools.GetInt(item2, "tid");
			int price2 = UEXmlTools.GetInt(item2, "needCash");
			int maxCount2 = UEXmlTools.GetInt(item2, "maxCount", false);
			ItemBuyInfo itemBuyInfo2 = new ItemBuyInfo();
			itemBuyInfo2.costType = CostType.CASH;
			itemBuyInfo2.maxCount = maxCount2;
			itemBuyInfo2.price = price2;
			mDictItemPrice.Add(key2, itemBuyInfo2);
		}
	}

	public int GetPrice(int tid)
	{
		ItemBuyInfo value;
		mDictItemPrice.TryGetValue(tid, out value);
		if (value == null)
		{
			return 0;
		}
		return value.price;
	}

	public int GetMaxCount(int tid)
	{
		ItemBuyInfo value;
		mDictItemPrice.TryGetValue(tid, out value);
		if (value == null)
		{
			return -1;
		}
		return value.maxCount;
	}

	public CostType GetCostType(int tid)
	{
		ItemBuyInfo value;
		mDictItemPrice.TryGetValue(tid, out value);
		if (value == null)
		{
			return CostType.INVALID;
		}
		return value.costType;
	}
}
