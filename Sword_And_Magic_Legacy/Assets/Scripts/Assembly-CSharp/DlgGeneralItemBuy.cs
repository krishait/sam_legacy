using UnityEngine;

public class DlgGeneralItemBuy : DlgItemCountSetBase
{
	public UILabel _unboundCash;

	public UILabel _boundCash;

	public UILabel _money;

	public UILabel _vital;

	public UILabel _costAmount;

	public UISprite _costIcon;

	private UEItemPriceConf.CostType mCostType;

	private int mCostCount;

	private int mPrice;

	private UEItemPriceConf mPriceConf;

	private UECounter mCntFreshInfo;

	public override void OnInit()
	{
		base.OnInit();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 10000u;
		mCntFreshInfo.Reset();
	}

	public override void InitData(uint id, int maxValue = -1)
	{
		base.InitData(id);
		mPriceConf = UEGlobal.GetItemPriceConf();
		if (mPriceConf != null)
		{
			mCostType = mPriceConf.GetCostType((int)id);
			mPrice = mPriceConf.GetPrice((int)id);
		}
		if (mPrice <= 0)
		{
			Close();
		}
	}

	protected override void ClickSureBtn()
	{
		base.ClickSureBtn();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null || UEGlobal.GetHostPackSet() == null || mCostType == UEItemPriceConf.CostType.INVALID)
		{
			return;
		}
		long unbindcost = 0L;
		if (!hostTreasure.CheckCash(mCostCount, ref unbindcost, mCostType == UEItemPriceConf.CostType.BIND_CASH, true))
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			switch (hostPackSet.GetPackType(mItemTid))
			{
			case IVTR_TYPE.IVTR_EQUIP_PACK:
				num = 0;
				num2 = 1;
				num3 = 0;
				break;
			case IVTR_TYPE.IVTR_MINION_PACK:
				num = 0;
				num2 = 0;
				num3 = 1;
				break;
			case IVTR_TYPE.IVTR_NORMAL_PACK:
				num = 1;
				num2 = 0;
				num3 = 0;
				break;
			default:
				num = 1;
				num2 = 1;
				num3 = 1;
				break;
			}
		}
		else
		{
			num = 1;
			num2 = 1;
			num3 = 1;
		}
		if (UEGlobal.GetHostPackSet().CheckPackRoom(num, num2, num3, true))
		{
			string format = null;
			if (mCostType == UEItemPriceConf.CostType.BIND_CASH)
			{
				format = UEGlobal.GetString("CONFIRM_BUY_ITEM_BIND_CASH");
			}
			else if (mCostType == UEItemPriceConf.CostType.CASH)
			{
				format = UEGlobal.GetString("CONFIRM_BUY_ITEM_CASH");
			}
			if (base.ItemCount > 0 && mItemTid != 0)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(format, mCostCount), string.Empty, CallbackBuy, mItemTid, base.ItemCount, mCostCount);
			}
		}
	}

	protected void CallbackBuy(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			int num = (int)info3;
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(num, ref unbindcost, mCostType == UEItemPriceConf.CostType.BIND_CASH, true))
			{
				UEC2SCmd.CmdFastShopping((uint)info1, (int)info2);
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

	protected override void UpdateUI()
	{
		base.UpdateUI();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		if (_boundCash != null)
		{
			_boundCash.text = hostTreasure.GetBindCashStr();
		}
		if (_unboundCash != null)
		{
			_unboundCash.text = hostTreasure.GetCashStr();
		}
		if (_money != null)
		{
			_money.text = hostTreasure.GetMoneyStr();
		}
		if (_vital != null)
		{
			_vital.text = hostTreasure.GetVitalStr(true);
		}
		if (_costIcon != null)
		{
			string spriteName = null;
			if (mCostType == UEItemPriceConf.CostType.CASH)
			{
				spriteName = "common_ico_diamond_gold";
			}
			else if (mCostType == UEItemPriceConf.CostType.BIND_CASH)
			{
				spriteName = ((hostTreasure.BindCash <= 0) ? "common_ico_diamond_gold" : "common_ico_diamond_blue");
			}
			UEUITools.SetSpriteName(_costIcon, spriteName);
		}
		mCostCount = base.ItemCount * mPrice;
		if (_costAmount != null)
		{
			_costAmount.text = mCostCount.ToString();
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		uint id = uint.Parse(str);
		InitData(id);
	}
}
