using System;
using UEWelfare;

public class DlgWelfareCashBuy : DlgWelfareBase
{
	public DlgButton BuyBtn;

	public DlgButton PreviewBtn;

	public UILabel CostLabel;

	public UISprite CashIcon;

	public override void OnInit()
	{
		base.OnInit();
		if (BuyBtn != null)
		{
			BuyBtn.SetOnClickCallback(BuyBtnOnClick);
		}
		if (PreviewBtn != null)
		{
			PreviewBtn.SetOnClickCallback(PreviewBtnOnClick);
		}
	}

	protected virtual void PreviewBtnOnClick()
	{
		if (mActivity != null)
		{
			Close();
			DlgWelfareBase dlgWelfareBase = DlgWelfareCell.OpenRefPanel(mActivity.GetRefAwardPanelName());
			if (dlgWelfareBase != null)
			{
				dlgWelfareBase.InitActivity(mActivity);
			}
		}
	}

	protected virtual void BuyBtnOnClick()
	{
		if (mActivity != null)
		{
			BuyWelfareByCash(mActivity, mActivity.GetPrice(), OnPayActivityAward);
		}
	}

	public static void BuyWelfareByCash(UEWelfareActivity activity, int costCash, Action onPayActivityAward = null)
	{
		if (activity == null || UEGlobal.GetHostTreasure() == null)
		{
			return;
		}
		uint itemId = 0u;
		UEWelfareActivity.CostType costType = activity.GetCostType(ref itemId);
		switch (costType)
		{
		case UEWelfareActivity.CostType.Default:
		case UEWelfareActivity.CostType.Cash:
		{
			long unbindcost = 0L;
			if (!UEGlobal.GetHostTreasure().CheckCash(costCash, ref unbindcost, costType == UEWelfareActivity.CostType.BindCash, true))
			{
				return;
			}
			break;
		}
		case UEWelfareActivity.CostType.BindCash:
		{
			long unbindcost2 = 0L;
			if (!UEGlobal.GetHostTreasure().CheckCash(costCash, ref unbindcost2, costType == UEWelfareActivity.CostType.BindCash, true))
			{
				return;
			}
			break;
		}
		case UEWelfareActivity.CostType.OnlyBindCash:
			if (!UEGlobal.GetHostTreasure().CheckBindCash(costCash))
			{
				return;
			}
			break;
		case UEWelfareActivity.CostType.Item:
		{
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			if (hostPackSet.GetItemNum(itemId, false) < costCash)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("WELFARE_BUY_NO_ITEM"));
				return;
			}
			break;
		}
		}
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CASHPAY_DOUBLECHECK))
		{
			string empty = string.Empty;
			if (costType == UEWelfareActivity.CostType.Item)
			{
				string itemName = UEDataUtil.GetItemName(itemId);
				empty = string.Format(UEGlobal.GetString("WELFARE_BUY_ITEM_CONFIRM"), itemName, costCash);
			}
			else
			{
				empty = string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_WELFARE"), costCash);
			}
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, empty, string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object info1, object info2, object info3) =>
			{
				if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
				{
					UEC2SCmd.PayActivityAward((uint)info1, (WelfareCondition)info2);
					if (onPayActivityAward != null)
					{
						onPayActivityAward();
					}
				}
			}, (uint)activity.GetID(), activity.GetCondition());
		}
		else
		{
			UEC2SCmd.PayActivityAward((uint)activity.GetID(), activity.GetCondition());
			if (onPayActivityAward != null)
			{
				onPayActivityAward();
			}
		}
	}

	protected virtual void OnPayActivityAward()
	{
	}

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (mActivity == null)
		{
			return;
		}
		if (CostLabel != null)
		{
			CostLabel.text = mActivity.GetPrice().ToString();
		}
		if (CashIcon != null)
		{
			string text = mActivity.GetCostIcon();
			if (string.IsNullOrEmpty(text))
			{
				text = "common_ico_diamond_gold";
			}
			UEUITools.SetSpriteName(CashIcon, text);
		}
	}
}
