using System.Collections.Generic;
using GNET;
using GNET.Rpcdata;

public class UEAuctionMan
{
	public enum PRIOR_TYPE
	{
		PRICE = 0,
		QUALITY = 1,
		USE_LEVEL = 2
	}

	public enum SORT_TYPE
	{
		HIGHT_TO_LOW = 0,
		LOW_TO_HIGHT = 1
	}

	public struct LimitCondition
	{
		public byte Item_level_l;

		public byte Item_level_u;

		public byte Item_quality_l;

		public byte Item_quality_u;
	}

	public struct SortCondition
	{
		public SORT_TYPE Price_sort;

		public SORT_TYPE Quality_sort;

		public SORT_TYPE Use_level_sort;

		public PRIOR_TYPE PriorType;
	}

	public enum SearchType
	{
		Condition = 0,
		ItemName = 1,
		SellerName = 2
	}

	public enum AUCTIONCELL_STATE
	{
		LOCK = 0,
		NOITEM = 1,
		SELL = 2,
		OFF = 3,
		SOLD = 4
	}

	public class AuctionInfo
	{
		public uint AuctionId;

		public ushort MailId;

		public AUCTIONCELL_STATE state;

		public uint Price;

		public uint Count;

		public uint SoldItemId;

		public uint SoldCash;

		public long EndTime;

		public RoleItem Item;
	}

	public const uint AUCTIONLIST_FILTERMASK_NAME = 1u;

	public const uint AUCTIONLIST_FILTERMASK_LEVEL = 2u;

	public const uint AUCTIONLIST_FILTERMASK_QUALITY = 4u;

	public const uint AUCTIONLIST_FILTERMASK_CLASS = 8u;

	public const uint AUCTIONLIST_FILTERMASK_IDS = 16u;

	public const uint AUCTIONLIST_FILTERMASK_FIGHTVALUE = 32u;

	public const uint AUCTIONLIST_FILTERMASK_SPEC_ROLE = 64u;

	public const uint AUCTIONLIST_FILTERMASK_NAME_SELLER = 128u;

	public uint TotalPage;

	public uint CurPage;

	public SortCondition CurSortConditon;

	public LimitCondition CurLimitConditon;

	public int CurMainType;

	public int CurSubType;

	public int CurLeafType;

	public string CurItemKeyworld;

	public string CurSellerKeyworld;

	public SearchType CurSearchType;

	public int CacheMainType = -1;

	public int CacheSubType = -1;

	public int CacheLeafType = -1;

	public bool HaveSoldAuction;

	public List<AuctionInfo> AuctionList = new List<AuctionInfo>();

	public int HostBarlock;

	public const int INIT_BAR_LOCK = 16;

	public UEAuctionMan()
	{
		Init();
	}

	public void Init()
	{
		CurSortConditon.PriorType = PRIOR_TYPE.PRICE;
		CurSortConditon.Price_sort = SORT_TYPE.LOW_TO_HIGHT;
		CurSortConditon.Quality_sort = SORT_TYPE.HIGHT_TO_LOW;
		CurSortConditon.Use_level_sort = SORT_TYPE.LOW_TO_HIGHT;
		CurLimitConditon = GetDefaultLimitCondition();
		CurPage = 0u;
	}

	public int GetUnlockCash(int selectID)
	{
		int result = 0;
		int num = 160 + (HostBarlock - 16 + 1) * 20;
		int num2 = 160 + (selectID - 16) * 20;
		int num3 = selectID - HostBarlock + 1;
		if (num3 > 0)
		{
			result = (num + num2) * num3 / 2;
		}
		return result;
	}

	public LimitCondition GetDefaultLimitCondition()
	{
		LimitCondition result = default(LimitCondition);
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		int num = UEGlobal.GetPlayerMaxLevelLimit();
		int num2 = 1;
		List<UIDataLevelInterval> lstLevelInterval = UIDataUtil.GetLstLevelInterval();
		for (int i = 0; i < lstLevelInterval.Count; i++)
		{
			if (lstLevelInterval[i].lowLevel <= hostPlayerLevel && lstLevelInterval[i].topLevel >= hostPlayerLevel)
			{
				num = lstLevelInterval[i].topLevel;
				num2 = lstLevelInterval[i].lowLevel;
			}
		}
		result.Item_level_l = (byte)num2;
		result.Item_level_u = (byte)num;
		result.Item_quality_l = 1;
		result.Item_quality_u = (byte)UEDataUtil.GetSpecialIDConfig().auction_filter_open_max_quality;
		return result;
	}

	public float GetTax()
	{
		float result = 0f;
		int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig != null && num < vipConfig.level_conf.Length)
		{
			result = vipConfig.level_conf[num].auction_tax;
		}
		return result;
	}

	public void AuctionSearch()
	{
		AuctionListWithFilters auctionListWithFilters = new AuctionListWithFilters();
		auctionListWithFilters.roleid = UEGlobal.GetHostPlayerID();
		auctionListWithFilters.begin = CurPage;
		auctionListWithFilters.sort_type.price_sort = (byte)CurSortConditon.Price_sort;
		auctionListWithFilters.sort_type.quality_sort = (byte)CurSortConditon.Quality_sort;
		auctionListWithFilters.sort_type.level_sort = (byte)CurSortConditon.Use_level_sort;
		auctionListWithFilters.sort_priority = (byte)CurSortConditon.PriorType;
		uint num = 0u;
		switch (CurSearchType)
		{
		case SearchType.Condition:
			num |= 2;
			auctionListWithFilters.filter_info.item_level_l = CurLimitConditon.Item_level_l;
			auctionListWithFilters.filter_info.item_level_u = CurLimitConditon.Item_level_u;
			num |= 4;
			auctionListWithFilters.filter_info.item_quality_l = CurLimitConditon.Item_quality_l;
			auctionListWithFilters.filter_info.item_quality_u = CurLimitConditon.Item_quality_u;
			num |= 8;
			auctionListWithFilters.filter_info.item_class0 = (byte)CurMainType;
			auctionListWithFilters.filter_info.item_class1 = (byte)CurSubType;
			auctionListWithFilters.filter_info.item_class2 = (byte)CurLeafType;
			break;
		case SearchType.ItemName:
			if (!string.IsNullOrEmpty(CurItemKeyworld))
			{
				num |= 1;
				auctionListWithFilters.filter_namesubstr = UEDataUtil.MarshalString(CurItemKeyworld, false);
			}
			break;
		case SearchType.SellerName:
			if (!string.IsNullOrEmpty(CurSellerKeyworld))
			{
				num |= 0x80;
				auctionListWithFilters.filter_namesubstr = UEDataUtil.MarshalString(CurSellerKeyworld, false);
			}
			break;
		}
		auctionListWithFilters.filter_mask = num;
		UEC2SDlv.AuctionGetListWithFilters(auctionListWithFilters);
	}

	public AuctionInfo GetAuctionInfo(AuctionDetail detail, AUCTIONCELL_STATE state)
	{
		AuctionInfo auctionInfo = new AuctionInfo();
		auctionInfo.AuctionId = detail.info.auction_id;
		auctionInfo.Price = detail.info.price;
		auctionInfo.EndTime = detail.info.end_time;
		auctionInfo.Count = detail.info.count;
		auctionInfo.Item = detail.item;
		auctionInfo.state = state;
		return auctionInfo;
	}

	public AuctionInfo GetAuctionInfo(Mail mail, AUCTIONCELL_STATE state)
	{
		AuctionInfo auctionInfo = new AuctionInfo();
		if (mail == null || mail.header == null)
		{
			return auctionInfo;
		}
		UEMailMan.AUCTION_MAIL_TITLE aUCTION_MAIL_TITLE = UEMailMan.UnMarshAuctionTitle(mail.header.title);
		auctionInfo.MailId = mail.header.id;
		auctionInfo.state = state;
		if (UEDistrictConf.IsAuctionGetBindCash())
		{
			auctionInfo.SoldCash = (uint)mail.attach_bind_cash;
		}
		else
		{
			auctionInfo.SoldCash = (uint)mail.attach_cash;
		}
		auctionInfo.AuctionId = aUCTION_MAIL_TITLE.auctionId;
		auctionInfo.SoldItemId = aUCTION_MAIL_TITLE.soldItemId;
		auctionInfo.Count = aUCTION_MAIL_TITLE.count;
		auctionInfo.Price = aUCTION_MAIL_TITLE.price;
		if (mail.attach_objs.Count > 0)
		{
			auctionInfo.Item = mail.attach_objs[0] as RoleItem;
		}
		return auctionInfo;
	}

	public void CheckHaveSoldAuciton()
	{
		HaveSoldAuction = false;
		for (int i = 0; i < AuctionList.Count; i++)
		{
			if (AuctionList[i].state == AUCTIONCELL_STATE.SOLD || AuctionList[i].state == AUCTIONCELL_STATE.OFF)
			{
				HaveSoldAuction = true;
				break;
			}
		}
	}
}
