using UnityEngine;

public class DlgInventoryUnlock : DlgItemCountSetBase
{
	public UILabel _PackName;

	public UILabel _unboundCash;

	public UILabel _boundCash;

	public DlgInventoryItem _myItem;

	public DlgButton _myItemBtn;

	public UILabel _myItemLabel;

	public UILabel _costAmount;

	public UISprite _costIcon;

	public DlgInventoryItem _costItem;

	public IVTR_TYPE CurPackType;

	private int mTotalCostCash;

	private const int ITEM_TO_CASH_COST = 1;

	private UECounter mCntFreshInfo;

	public override void OnInit()
	{
		base.OnInit();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 10000u;
		mCntFreshInfo.Reset();
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		_myItem.SetItem((uint)specialIDConfig.expand_pack_cost_item);
		_costItem.SetItem((uint)specialIDConfig.expand_pack_cost_item);
		if (_myItemBtn != null)
		{
			_myItemBtn.SetOnClickCallback(ItemBtnOnClick);
		}
	}

	public override void InitData(int maxValue)
	{
		base.InitData(maxValue);
	}

	protected override void ClickSureBtn()
	{
		base.ClickSureBtn();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (hostPack == null || specialIDConfig == null || base.ItemCount <= 0)
		{
			return;
		}
		int itemTotalNum = hostPack.GetItemTotalNum((uint)specialIDConfig.expand_pack_cost_item);
		int totalCost = GetTotalCost(base.ItemCount);
		long num = totalCost - itemTotalNum;
		if (num <= 0)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("PACK_EXTEND_BUY_ITEM"), totalCost), string.Empty, CallbackBuy, base.ItemCount, CurPackType);
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		if (itemTotalNum > 0)
		{
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(num, ref unbindcost, true, true))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("PACK_EXTEND_BUY_ITEM_CASH"), itemTotalNum, num), string.Empty, CallbackBuy, base.ItemCount, CurPackType);
			}
		}
		else
		{
			long unbindcost2 = 0L;
			if (hostTreasure.CheckCash(num, ref unbindcost2, true, true))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("PACK_EXTEND_BUY_CASH"), num), string.Empty, CallbackBuy, base.ItemCount, CurPackType);
			}
		}
	}

	protected void CallbackBuy(DlgMsgBox.MB_BUTTON btn, object extendcount = null, object extendPackType = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (hostPack == null || specialIDConfig == null || (int)extendcount <= 0)
		{
			return;
		}
		UEInventory hostPack2 = UEGlobal.GetHostPack((IVTR_TYPE)extendPackType);
		if (hostPack2 == null)
		{
			return;
		}
		int size = hostPack2.GetSize();
		int itemTotalNum = hostPack.GetItemTotalNum((uint)specialIDConfig.expand_pack_cost_item);
		int totalCost = GetTotalCost(base.ItemCount);
		long num = totalCost - itemTotalNum;
		if (num <= 0)
		{
			UEC2SCmd.CmdSetInventorySize((IVTR_TYPE)extendPackType, size + (int)extendcount);
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(num, ref unbindcost, true, true))
			{
				UEC2SCmd.CmdSetInventorySize((IVTR_TYPE)extendPackType, size + (int)extendcount);
			}
		}
	}

	public void BuySucceed()
	{
		UEGlobal.ShowNotify(UEGlobal.GetString("BUY_SUCCEED"));
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > 500)
			{
				UpdateUI();
				mCntFreshInfo.Reset();
			}
		}
	}

	public void setBuyCount(int num)
	{
		if (num > 0)
		{
			base.ItemCount = num;
		}
	}

	public int GetTotalCost(int num)
	{
		UEInventory hostPack = UEGlobal.GetHostPack(CurPackType);
		int num2 = ((hostPack != null) ? hostPack.GetSize() : 0);
		int num3 = 0;
		for (int i = 0; i < num; i++)
		{
			int expidx = num2 + 1 - 48 + i;
			num3 += GetUnlockCostByExpandIndex(expidx);
		}
		return num3;
	}

	private int GetUnlockCostByExpandIndex(int expidx)
	{
		if (expidx <= 0)
		{
			return 0;
		}
		if (expidx <= 48)
		{
			return expidx;
		}
		return expidx * 2;
	}

	private void ItemBtnOnClick()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		UIUtility.ShowIvtrItemHover((uint)specialIDConfig.expand_pack_cost_item);
	}

	protected override void UpdateUI()
	{
		base.UpdateUI();
		if (_PackName != null)
		{
			string text = string.Empty;
			switch (CurPackType)
			{
			case IVTR_TYPE.IVTR_EQUIP_PACK:
				text = UEGlobal.GetString("PACK_TAB1");
				break;
			case IVTR_TYPE.IVTR_MINION_PACK:
				text = UEGlobal.GetString("PACK_TAB2");
				break;
			case IVTR_TYPE.IVTR_NORMAL_PACK:
				text = UEGlobal.GetString("PACK_TAB3");
				break;
			}
			_PackName.text = text + UEGlobal.GetString("PACK_EXTEND_NAME");
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			if (_boundCash != null)
			{
				_boundCash.text = hostTreasure.GetBindCashStr();
			}
			if (_unboundCash != null)
			{
				_unboundCash.text = hostTreasure.GetCashStr();
			}
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			int itemTotalNum = hostPack.GetItemTotalNum((uint)specialIDConfig.expand_pack_cost_item);
			if (_myItemLabel != null)
			{
				_myItemLabel.text = itemTotalNum.ToString();
			}
			mTotalCostCash = GetTotalCost(base.ItemCount);
			if (itemTotalNum > 0)
			{
				_costItem.gameObject.SetActive(true);
				_costIcon.gameObject.SetActive(false);
			}
			else
			{
				_costItem.gameObject.SetActive(false);
				_costIcon.gameObject.SetActive(true);
			}
			if (_costIcon != null)
			{
				UEUITools.SetSpriteName(_costIcon, (hostTreasure.BindCash <= 0) ? "common_ico_diamond_gold" : "common_ico_diamond_blue");
			}
			if (_costAmount != null)
			{
				_costAmount.text = mTotalCostCash.ToString();
				long unbindcost = 0L;
				_costAmount.color = ((!hostTreasure.CheckCash(mTotalCostCash, ref unbindcost)) ? Color.red : Color.white);
			}
		}
	}
}
