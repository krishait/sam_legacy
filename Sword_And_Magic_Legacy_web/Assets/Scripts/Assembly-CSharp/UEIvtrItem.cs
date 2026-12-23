using UEEngine;
using UnityEngine;

public class UEIvtrItem
{
	protected uint mDropModel;

	protected uint mIconFile;

	protected uint mUpdateSendTime;

	protected bool mUpdating;

	public IVTR_ITEMCLASS ClassID { get; protected set; }

	public uint Tid { get; set; }

	public uint ExpireDate { get; set; }

	public int Count { get; set; }

	public uint BindState { get; set; }

	public string Name { get; set; }

	public int Quality { get; set; }

	public int SellPrice { get; set; }

	public int PileLimit { get; set; }

	public int MaxHoldNum { get; set; }

	public uint ProcType { get; set; }

	public int AuctionClass0 { get; set; }

	public int AuctionClass1 { get; set; }

	public int AuctionClass2 { get; set; }

	public bool NeedDetail { get; set; }

	public bool DetailDataReady { get; set; }

	public bool Frozen { get; set; }

	public bool ShowNewTag { get; set; }

	public UEIvtrItem(uint tid, uint expire)
	{
		ClassID = IVTR_ITEMCLASS.ICID_INVALID;
		Tid = tid;
		ExpireDate = expire;
		NeedDetail = false;
		mUpdating = false;
		mUpdateSendTime = 0u;
	}

	public UEIvtrItem(UEIvtrItem srcitem)
	{
		ClassID = srcitem.ClassID;
		Tid = srcitem.Tid;
		ExpireDate = srcitem.ExpireDate;
		Count = srcitem.Count;
		BindState = srcitem.BindState;
		Name = srcitem.Name;
		Quality = srcitem.Quality;
		SellPrice = srcitem.SellPrice;
		PileLimit = srcitem.PileLimit;
		MaxHoldNum = srcitem.MaxHoldNum;
		ProcType = srcitem.ProcType;
		AuctionClass0 = srcitem.AuctionClass0;
		AuctionClass1 = srcitem.AuctionClass1;
		AuctionClass2 = srcitem.AuctionClass2;
		NeedDetail = srcitem.NeedDetail;
		DetailDataReady = srcitem.DetailDataReady;
		Frozen = srcitem.Frozen;
		ShowNewTag = srcitem.ShowNewTag;
		mDropModel = srcitem.mDropModel;
		mIconFile = srcitem.mIconFile;
		mUpdateSendTime = srcitem.mUpdateSendTime;
		mUpdating = srcitem.mUpdating;
	}

	public virtual UEIvtrItem Clone()
	{
		return new UEIvtrItem(this);
	}

	public static UEIvtrItem CreateItem(uint tid, uint expire, int count, byte[] content = null)
	{
		if (UEGlobal.GetDataMan() == null)
		{
			return null;
		}
		if (tid == 0)
		{
			return null;
		}
		UEIvtrItem uEIvtrItem = null;
		DATA_TYPE dataType = UEGlobal.GetDataMan().GetDataType(tid, ID_SPACE.ID_SPACE_ESSENCE);
		if (dataType == DATA_TYPE.DT_INVALID)
		{
			UELogMan.LogError("UEGlobal.GetDataMn().GetDataType Error, tid == " + tid);
		}
		switch (dataType)
		{
		case DATA_TYPE.DT_EQUIPMENT_ESSENCE:
			uEIvtrItem = new UEIvtrEquip(tid, expire);
			break;
		case DATA_TYPE.DT_TASKDICE_ESSENCE:
			uEIvtrItem = new UEIvtrItemTaskTrigger(tid, expire);
			break;
		case DATA_TYPE.DT_ENHANCE_ITEM_ESSENCE:
			uEIvtrItem = new UEIvtrEnhanceMaterial(tid, expire);
			break;
		case DATA_TYPE.DT_COMMON_MATERIAL_ESSENCE:
			uEIvtrItem = new UEIvtrCommonMaterial(tid, expire);
			break;
		case DATA_TYPE.DT_GEM_ESSENCE:
			uEIvtrItem = new UEIvtrGem(tid, expire);
			break;
		case DATA_TYPE.DT_SERVANT_STONE_ESSENCE:
			uEIvtrItem = new UEIvtrServantStone(tid, expire);
			break;
		case DATA_TYPE.DT_EQUIP_MATERIAL_ESSENCE:
			uEIvtrItem = new UEIvtrEquipMaterial(tid, expire);
			break;
		case DATA_TYPE.DT_MINION_MATERIAL_ESSENCE:
			uEIvtrItem = new UEIvtrMinionMaterial(tid, expire);
			break;
		case DATA_TYPE.DT_MOUNT_EQUIP_ESSENCE:
			uEIvtrItem = new UEIvtrMountEquip(tid, expire);
			break;
		case DATA_TYPE.DT_EQUIPSOUL_ESSENCE:
			uEIvtrItem = new UEIvtrEquipSoul(tid, expire);
			break;
		case DATA_TYPE.DT_RANDOM_ESSENCE:
			uEIvtrItem = new UEIvtrRandomEquipSoul(tid, expire);
			break;
		case DATA_TYPE.DT_MILITARY_MEDAL_ESSENCE:
			uEIvtrItem = new UEIvtrMedal(tid, expire);
			break;
		case DATA_TYPE.DT_SERVANT_EQUIP_ESSENCE:
			uEIvtrItem = new UEIvtrServantEquip(tid, expire);
			break;
		}
		if (uEIvtrItem != null)
		{
			uEIvtrItem.Count = count;
			if (content != null)
			{
				uEIvtrItem.SetItemInfo(content);
			}
			uEIvtrItem.UpdateInfoMD5();
		}
		else
		{
			UELogMan.LogError("CreateItem Error, DataType == " + dataType);
		}
		return uEIvtrItem;
	}

	public virtual bool SetItemInfo(byte[] info)
	{
		DetailDataReady = info != null && info.Length > 0;
		return false;
	}

	public virtual bool SetEmptyInfo()
	{
		NeedDetail = false;
		mUpdating = false;
		return true;
	}

	public void GetDetailDataFromSev(IVTR_TYPE ivtr, int slot)
	{
		if (NeedDetail && (!mUpdating || UETimeUtil.GetMilliSecond() >= mUpdateSendTime + 5000))
		{
			mUpdateSendTime = UETimeUtil.GetMilliSecond();
			mUpdating = true;
			UEC2SCmd.CmdGetItemInfo(ivtr, slot);
		}
	}

	public void GetDetailDataFromLocal()
	{
		SetEmptyInfo();
	}

	public virtual void Tick()
	{
	}

	public virtual bool Use(IVTR_TYPE ivtr, int slot)
	{
		return false;
	}

	public virtual void CancelUse()
	{
	}

	public virtual int CheckCanUse(IVTR_TYPE ivtr, int slot)
	{
		return -1;
	}

	public virtual int CheckUseCondition()
	{
		return 0;
	}

	public virtual bool CanUse(IVTR_TYPE ivtr, int slot, bool notifyerr = true)
	{
		return true;
	}

	public virtual bool SortCompareItem(UEIvtrItem item)
	{
		if (item == null)
		{
			return false;
		}
		if (ClassID < item.ClassID)
		{
			return true;
		}
		if (ClassID > item.ClassID)
		{
			return false;
		}
		if (Tid < item.Tid)
		{
			return true;
		}
		if (Tid > item.Tid)
		{
			return false;
		}
		if (Count > item.Count)
		{
			return true;
		}
		if (Count < item.Count)
		{
			return false;
		}
		return false;
	}

	public Color32 GetNameColor()
	{
		return UEUtility.GetQualityColor32(Quality);
	}

	public string GetNameColorStr()
	{
		return UEUtility.GetQualityColorStr(Quality);
	}

	public int AddCount(int amount)
	{
		int val = Count + amount;
		UEMathUtil.Clamp(ref val, 0, PileLimit);
		Count = val;
		return Count;
	}

	public virtual string GetIconName()
	{
		return UIUtility.GetIconName(mIconFile);
	}

	public virtual string GetDropModel()
	{
		if (mDropModel != 0)
		{
			return UEGlobal.GetDataMan().GetPathByID(mDropModel);
		}
		return null;
	}

	public bool IsBind()
	{
		return ((BindState & 1) != 0) ? true : false;
	}

	public bool IsPickBind()
	{
		return ((BindState & 4) != 0) ? true : false;
	}

	public void SetBind(bool bind)
	{
		if (bind)
		{
			BindState |= 1u;
		}
		else
		{
			BindState &= 4294967294u;
		}
	}

	public bool CanBeMailed()
	{
		return ((ProcType & 2) == 0 && !IsBind()) ? true : false;
	}

	public bool CanBeSold()
	{
		return (ProcType & 1) == 0;
	}

	public bool CanBeAuctioned()
	{
		return ((ProcType & 0x200) == 0 && !IsBind()) ? true : false;
	}

	public bool CanBeDestroyed()
	{
		return (ProcType & 0x20) == 0;
	}

	public bool IsPileLimit()
	{
		return (PileLimit > 1) ? true : false;
	}

	public bool IsEquipment()
	{
		return ClassID == IVTR_ITEMCLASS.ICID_EQUIP;
	}

	public bool CanMergePile(uint tid, uint expire, bool bound)
	{
		if (!IsPileLimit() || Count >= PileLimit || Tid != tid || expire != ExpireDate || IsBind() != bound)
		{
			return false;
		}
		return true;
	}

	public int MergePile(uint tid, uint expire, bool bound, int amount)
	{
		if (!CanMergePile(tid, expire, bound))
		{
			return 0;
		}
		int num = amount;
		if (Count + num > PileLimit)
		{
			num = PileLimit - Count;
		}
		Count += num;
		return num;
	}

	public virtual string GetNameDesc()
	{
		return Name;
	}

	public virtual string GetDesc(int iType = 0)
	{
		return null;
	}

	protected void InitItemCommonData(ITEM_PROP prop)
	{
		Quality = prop.item_quality;
		ProcType = prop.proc_type;
		mDropModel = prop.drop_model;
		mIconFile = prop.icon_path;
		SellPrice = prop.sell_price;
		PileLimit = prop.pile_num_max;
		MaxHoldNum = prop.max_hold;
		AuctionClass0 = prop.auction_type0;
		AuctionClass1 = prop.auction_type1;
		AuctionClass2 = prop.auction_type2;
	}

	protected void CalculateInfoMD5(byte[] md5)
	{
	}

	protected string GetDescText(int colidx, bool newline, string format, params object[] args)
	{
		if (format == null)
		{
			return string.Empty;
		}
		string text = null;
		if (newline)
		{
			return string.Format("{0}{1}{2}", UEUtility.GetColorStr(colidx), string.Format(format, args), "[-]\n");
		}
		return string.Format("{0}{1}{2}", UEUtility.GetColorStr(colidx), string.Format(format, args), "[-]");
	}

	public virtual ItemUseError CheckItemIconState()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return ItemUseError.ERR_COMMON;
		}
		return ItemUseError.ERR_SUCCESS;
	}

	public void UpdateInfoMD5()
	{
	}

	public virtual bool CompareItemSequence(UEIvtrItem item)
	{
		if (item == null)
		{
			return false;
		}
		if (ClassID < item.ClassID)
		{
			return true;
		}
		if (ClassID > item.ClassID)
		{
			return false;
		}
		if (Tid < item.Tid)
		{
			return true;
		}
		if (Tid > item.Tid)
		{
			return false;
		}
		if (Count > item.Count)
		{
			return true;
		}
		if (Count < item.Count)
		{
			return false;
		}
		return false;
	}

	public int MergeItem(uint tid, uint expireDate, bool bind, int amount)
	{
		if (!IsMergeable(tid, expireDate, bind))
		{
			return 0;
		}
		int num = amount;
		if (PileLimit < 1)
		{
			UELogMan.LogError("MergeItem Error : PileLimit < 1, tid == " + tid);
		}
		if (Count + num > PileLimit)
		{
			num = PileLimit - Count;
		}
		Count += num;
		return num;
	}

	public void InitNewItemState()
	{
	}

	public bool IsMergeable(uint tid, uint expireDate, bool isBind)
	{
		if (!IsPileLimit() || Count >= PileLimit || Tid != tid || ExpireDate != expireDate || IsBind() != isBind)
		{
			return false;
		}
		return true;
	}

	public bool IsMergeable(UEIvtrItem itemSrc)
	{
		if (itemSrc == null)
		{
			return false;
		}
		return IsMergeable(itemSrc.Tid, itemSrc.ExpireDate, itemSrc.IsBind());
	}

	public void Freeze(bool isLock)
	{
		Frozen = isLock;
	}

	public string GetLinkName()
	{
		return string.Format(UEGlobal.GetString("ITEM_LINK_NAME"), Name);
	}

	public string GetLinkNameWithColor()
	{
		return GetNameColorStr() + GetLinkName() + "[-]";
	}

	public string GetNameWithColor()
	{
		return GetNameColorStr() + Name + "[-]";
	}

	public virtual uint GetLevelPathId()
	{
		return 0u;
	}

	public virtual uint GetStarPathId()
	{
		return 0u;
	}

	public virtual int GetReinforceLv()
	{
		return 0;
	}
}
