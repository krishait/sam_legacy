using System;
using UnityEngine;

public class DlgHorcruxBreakChild : DlgChild
{
	public UILabel CDTimeLabel;

	public UILabel ProbabilityLabel;

	public DlgInventoryItem NeedItem;

	public UILabel ItemNumLabel;

	public DlgButton ItemHoverBtn;

	public DlgButton BuyBtn;

	public DlgButton BreakBtn;

	public UILabel NeedMoneyLabel;

	public DlgButton ActiveBtn;

	public DlgButton UnActiveBtn;

	private string mProgressEffectPath = "Effect&UI&Prefabs&UI_JingDuTiao";

	private string mFlayEffectPath = "Effect&UI&Prefabs&UI_JingYanHuoDe";

	private uint mHorId;

	private UEHostHorcrux mHorMan;

	private UnlockHorInfo mHorInfo;

	private UECounter mCounter;

	private HORCRUX_STAGE_CONFIG stageConfig;

	public override void Init()
	{
		base.Init();
		mHorMan = UEGlobal.GetHostHorcruxMan();
		if (ItemHoverBtn != null)
		{
			ItemHoverBtn.SetOnClickCallback(ItemHoverBtnOnClick);
		}
		if (BuyBtn != null)
		{
			BuyBtn.SetOnClickCallback(BuyBtnOnClick);
		}
		if (BreakBtn != null)
		{
			BreakBtn.SetOnClickCallback(BreakBtnOnClick);
		}
		if (ActiveBtn != null)
		{
			ActiveBtn.SetOnClickCallback(ActiveBtnOnClick);
		}
		if (UnActiveBtn != null)
		{
			UnActiveBtn.SetOnClickCallback(UnActiveBtnOnClick);
		}
		mCounter = new UECounter();
		mCounter.period = 1000u;
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshConsumes();
	}

	public void ResetHorcruxInfo(UIDataHorcrux uidata)
	{
		if (uidata == null || mHorMan == null)
		{
			return;
		}
		mHorId = uidata.tid;
		mHorInfo = mHorMan.GetUnlockHorInfoById(mHorId);
		if (mHorInfo != null)
		{
			stageConfig = mHorInfo.GetStageConfig();
			if (stageConfig != null)
			{
				if (NeedItem != null)
				{
					NeedItem.SetItem(stageConfig.break_next_need_item_id);
				}
				if ((bool)NeedMoneyLabel)
				{
					NeedMoneyLabel.text = stageConfig.break_next_need_money.ToString();
				}
			}
		}
		RefreshConsumes();
		RefreshProgress();
		RefreshActive();
	}

	public void RefreshConsumes()
	{
		if (mHorInfo == null)
		{
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (stageConfig != null && hostPackSet != null)
		{
			int itemNum = hostPackSet.GetItemNum(stageConfig.break_next_need_item_id);
			if (ItemNumLabel != null)
			{
				ItemNumLabel.text = itemNum + "/" + stageConfig.break_next_need_item_num;
			}
			if (BuyBtn != null)
			{
				BuyBtn.Show(itemNum < stageConfig.break_next_need_item_num);
			}
		}
	}

	private void RefreshProgress()
	{
		if (mHorInfo != null && stageConfig != null)
		{
			float num = mHorInfo.breakPro + stageConfig.break_success_ratio;
			if (ProbabilityLabel != null)
			{
				ProbabilityLabel.text = string.Format(UEGlobal.GetString("HORCRUX_BREAK_PRO"), Math.Round(num * 100f, 2));
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mHorInfo != null)
		{
			uint cnt = (uint)(Time.deltaTime * 1000f);
			if (mCounter != null && mCounter.IncCounter(cnt))
			{
				mCounter.Reset();
				RefreshTime();
			}
		}
	}

	private void RefreshTime()
	{
		if (!(CDTimeLabel == null))
		{
			int second = UETimeUtil.GetOneDayTotalSeconds() - UETimeUtil.GetTodayPassSeconds(true);
			CDTimeLabel.text = UIUtility.TimeToString(second);
		}
	}

	private void ItemHoverBtnOnClick()
	{
		if (mHorInfo != null && stageConfig != null)
		{
			UIUtility.ShowIvtrItemHover(stageConfig.break_next_need_item_id);
		}
	}

	private void BuyBtnOnClick()
	{
		if (mHorInfo != null && stageConfig != null)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData(stageConfig.break_next_need_item_id);
			}
		}
	}

	private void BreakBtnOnClick()
	{
		if (mHorInfo != null && mHorInfo.CheckBreak(true))
		{
			UEC2SCmd.HorcruxBreak(mHorId);
		}
	}

	public void BreakRe(uint horId, bool success)
	{
		RefreshConsumes();
		if (!success && mHorInfo != null)
		{
			float num = stageConfig.break_success_ratio + mHorInfo.breakPro;
			if (ProbabilityLabel != null)
			{
				ProbabilityLabel.text = string.Format(UEGlobal.GetString("HORCRUX_BREAK_PRO"), Math.Round(num * 100f, 2));
			}
		}
	}

	private void ActiveBtnOnClick()
	{
		UEC2SCmd.HorcruxActive(mHorId, true);
	}

	private void UnActiveBtnOnClick()
	{
		UEC2SCmd.HorcruxActive(mHorId, false);
	}

	public void RefreshActive()
	{
		HORCRUX_CONFIG horcruxConfig = UEHostHorcrux.GetHorcruxConfig(mHorId);
		if (mHorInfo == null || horcruxConfig == null || mHorMan == null)
		{
			return;
		}
		if (mHorInfo.HorcruxStage < horcruxConfig.activeStage)
		{
			if (ActiveBtn != null)
			{
				ActiveBtn.Hide();
			}
			if (UnActiveBtn != null)
			{
				UnActiveBtn.Hide();
			}
		}
		else if (mHorMan.GetActiveHorcruxId() == mHorId)
		{
			if (ActiveBtn != null)
			{
				ActiveBtn.Hide();
			}
			if (UnActiveBtn != null)
			{
				UnActiveBtn.Show();
			}
		}
		else
		{
			if (ActiveBtn != null)
			{
				ActiveBtn.Show();
			}
			if (UnActiveBtn != null)
			{
				UnActiveBtn.Hide();
			}
		}
	}
}
