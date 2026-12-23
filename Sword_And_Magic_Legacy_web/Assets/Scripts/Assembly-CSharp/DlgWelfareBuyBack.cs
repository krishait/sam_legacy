using System;
using UnityEngine;

public class DlgWelfareBuyBack : DlgWelfareMultiAward
{
	public DlgButton ClearAllBtn;

	public DlgButton BuyAllBtn;

	private UEWelfareActivityBuyBack mBuyBackActivity;

	public DlgButton EffortBtn;

	public UILabel EffortNum;

	private UECounter refreshCounter = new UECounter();

	private uint peroid = 1000u;

	public override void OnInit()
	{
		base.OnInit();
		if (BuyAllBtn != null)
		{
			BuyAllBtn.SetOnClickCallback(BuyAllBtnOnClick);
		}
		if (ClearAllBtn != null)
		{
			ClearAllBtn.SetOnClickCallback(ClearAllBtnOnClick);
		}
		if (EffortBtn != null)
		{
			EffortBtn.SetOnClickCallback(EffortBtnOnClick);
		}
		refreshCounter.pause = false;
		refreshCounter.period = peroid;
		refreshCounter.Reset();
		if (EffortNum != null)
		{
			EffortNum.text = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL).ToString();
		}
	}

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		SetBtnsState();
	}

	protected override void ChangeWelfareType()
	{
		mBuyBackActivity = mWelfare as UEWelfareActivityBuyBack;
	}

	protected override void OnActivityInfoChanged()
	{
		base.OnActivityInfoChanged();
		SetBtnsState();
	}

	private void SetBtnsState()
	{
		if (mBuyBackActivity != null)
		{
			if (BuyAllBtn != null)
			{
				BuyAllBtn.SetEnable(mBuyBackActivity.HasCanShowAward());
			}
			if (ClearAllBtn != null)
			{
				ClearAllBtn.SetEnable(mBuyBackActivity.HasCanShowAward());
			}
		}
	}

	private void EffortBtnOnClick()
	{
		UIManager.Instance.OpenDialog<DlgBuyBackHelp>();
	}

	private void BuyAllBtnOnClick()
	{
		UEHostTreasure treasure = UEGlobal.GetHostTreasure();
		if (mBuyBackActivity == null)
		{
			return;
		}
		float cash_effortvalue_ratio = UEDataUtil.GetSpecialIDConfig().cash_effortvalue_ratio;
		int buyAllCost = mBuyBackActivity.GetBuyAllCost();
		int reputaionByIndex = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL);
		int CashNeed = ((reputaionByIndex < buyAllCost) ? ((int)Math.Ceiling(((float)buyAllCost - (float)reputaionByIndex) / cash_effortvalue_ratio)) : 0);
		string text = null;
		text = ((CashNeed > 0) ? string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_WELFARE_BUY_BACK_ALL3"), buyAllCost, CashNeed) : string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_WELFARE_BUY_BACK_ALL2"), buyAllCost));
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object info1, object info2, object info3) =>
		{
			if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
			{
				long unbindcost = 0L;
				if (CashNeed <= 0)
				{
					UEC2SCmd.PayBuyBackActivity(0u);
				}
				else if (treasure.CheckCash(CashNeed, ref unbindcost, false, true))
				{
					UEC2SCmd.PayBuyBackActivity(0u);
				}
			}
		});
	}

	private void ClearAllBtnOnClick()
	{
		if (mBuyBackActivity == null)
		{
			return;
		}
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("WELFARE_BUY_BACK_CLEAR"), string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object info1, object info2, object info3) =>
		{
			if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
			{
				UEC2SCmd.ClearBuyBackActivity();
			}
		});
	}

	protected override void Tick()
	{
		base.Tick();
		if (refreshCounter == null)
		{
			return;
		}
		int cnt = (int)(Time.deltaTime * 1000f);
		if (refreshCounter.IncCounter((uint)cnt))
		{
			if (EffortNum != null)
			{
				EffortNum.text = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL).ToString();
			}
			refreshCounter.Reset();
		}
	}
}
