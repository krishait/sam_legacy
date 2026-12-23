using System;
using System.Text.RegularExpressions;
using UEWelfare;
using UnityEngine;

public class DlgWelfareBatchAwardCellBase : DlgScrollCell
{
	public UILabel Name;

	public UILabel[] AwardNames;

	public UISprite Icon;

	public GameObject[] AwardStates;

	public int[] AwardStatesTween;

	public bool PlayOnlyStateChanged = true;

	public DlgButton GetPrizeBtn;

	public DlgButton GetLifetimeCardPrizeBtn;

	public DlgButton GoToBtn;

	public GameObject MonthCardRoot;

	public GameObject VipRoot;

	public UILabel VipLabel;

	public UILabel NeedDesc;

	public UILabel BtnLabel;

	public UILabel LeftNumLabel;

	public UILabel OriPriceLabel;

	public UILabel PriceLabel;

	public UISprite CashIcon;

	public GameObject[] VipStates;

	public UILabel ChargeName;

	protected bool NormalAwardAcceptedFlags;

	protected bool ExtraAwardAcceptedFlags;

	public bool AllowGetMultiPrize;

	protected BatchAward mBatchAward;

	protected UEWelfareBase mWelfare;

	protected UEWelfareActivity mLifetimeCardActivity;

	protected BatchAward mExtraAward;

	protected BatchAwardState mState = BatchAwardState.None;

	protected BatchAwardState mExtraAwardState = BatchAwardState.None;

	public override void OnInit()
	{
		base.OnInit();
		if (GoToBtn != null)
		{
			GoToBtn.SetOnClickCallback(GoToBtnOnClick);
		}
		if (GetPrizeBtn != null)
		{
			GetPrizeBtn.SetOnClickCallback(GetPrizeBtnOnClick);
		}
		if (GetLifetimeCardPrizeBtn != null)
		{
			GetLifetimeCardPrizeBtn.SetOnClickCallback(GetVIPPrizeBtnOnClick);
		}
	}

	private void GoToBtnOnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else if (mState == BatchAwardState.Unfinished && mWelfare != null && mBatchAward != null)
		{
			if (mWelfare.GetCondition() == WelfareCondition.COND_VIP || mWelfare.GetCondition() == WelfareCondition.COND_OPEN_SERVER)
			{
				UEWelfareActivity activity = mWelfare as UEWelfareActivity;
				DlgWelfareCashBuy.BuyWelfareByCash(activity, mBatchAward.GetPrice());
			}
			else if (mWelfare.IsBuyBackActivity())
			{
				PayBuyBackActivity();
			}
			else
			{
				mWelfare.DoLink(mBatchAward.GetChargeID());
			}
		}
	}

	private void GetVIPPrizeBtnOnClick()
	{
		RequestGetVIPPrize();
	}

	private void RequestGetVIPPrize()
	{
		if (mExtraAwardState == BatchAwardState.Ungeted && mExtraAward != null && mLifetimeCardActivity != null)
		{
			if (UEGlobal.GetWelfareMan().HasWelfareCard(WelfareCardType.LifeTimeCard))
			{
				UEC2SCmd.CmdAcceptActivityAward(mLifetimeCardActivity.GetID(), base.Index);
			}
			else
			{
				UEGlobal.GetUIMan().OpenDialog<DlgWelfareSignInAccumulatePop>();
			}
		}
	}

	private void PayBuyBackActivity()
	{
		if (UEGlobal.GetHostTreasure() == null)
		{
			return;
		}
		long unbindcost = 0L;
		long num = mBatchAward.GetPrice();
		int reputaionByIndex = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL);
		float cash_effortvalue_ratio = UEDataUtil.GetSpecialIDConfig().cash_effortvalue_ratio;
		int CashNeed = ((reputaionByIndex < num) ? ((int)Math.Ceiling(((float)num - (float)reputaionByIndex) / cash_effortvalue_ratio)) : 0);
		if (reputaionByIndex >= num)
		{
			string text = string.Format(UEGlobal.GetString("REPU_PAY_CONFIRM_WELFARE_BUY_BACK"), num);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object info1, object info2, object info3) =>
			{
				if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
				{
					UEC2SCmd.PayBuyBackActivity((uint)info1);
				}
			}, mBatchAward.GetBuyBackID());
			return;
		}
		string text2 = string.Format(UEGlobal.GetString("REPU_PAY_CONFIRM_WELFARE_BUY_BACK2"), num, CashNeed);
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text2, string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object info1, object info2, object info3) =>
		{
			if (whickBtn == DlgMsgBox.MB_BUTTON.OK && UEGlobal.GetHostTreasure().CheckCash(CashNeed, ref unbindcost, false, true))
			{
				UEC2SCmd.PayBuyBackActivity((uint)info1);
			}
		}, mBatchAward.GetBuyBackID());
	}

	private void GetPrizeBtnOnClick()
	{
		RequestGetPrize();
	}

	public void RequestGetPrize()
	{
		if (mState == BatchAwardState.Ungeted && mLifetimeCardActivity == null)
		{
			if (mBatchAward != null && mWelfare != null)
			{
				if (UEDistrictConf.IsDiaLogComment() && mWelfare.GetID() == 6 && base.Index == 0)
				{
					SDKMan.GetInstance().DiaLogComment();
				}
				if (AllowGetMultiPrize)
				{
					UEC2SCmd.CmdAcceptActivityAward(mWelfare.GetID(), mWelfare.GetUngetedAwardsIndex());
					return;
				}
				UEC2SCmd.CmdAcceptActivityAward(mWelfare.GetID(), base.Index);
			}
		}
		else if (mState == BatchAwardState.Ungeted && mLifetimeCardActivity != null && mBatchAward != null && mWelfare != null && mExtraAward != null)
		{
			if (!UEGlobal.GetWelfareMan().HasWelfareCard(WelfareCardType.LifeTimeCard))
			{
				UEC2SCmd.CmdAcceptActivityAward(mWelfare.GetID(), base.Index);
				return;
			}
			UEC2SCmd.CmdAcceptActivityAward(mWelfare.GetID(), base.Index);
			UEC2SCmd.CmdAcceptActivityAward(mLifetimeCardActivity.GetID(), base.Index);
		}
	}

	public void Init(BatchAward batchAward, BatchAward extraAward = null)
	{
		mBatchAward = batchAward;
		mExtraAward = extraAward;
		NormalAwardAcceptedFlags = false;
		ExtraAwardAcceptedFlags = false;
		if (mBatchAward == null)
		{
			return;
		}
		mWelfare = mBatchAward.GetActivity();
		if (extraAward != null)
		{
			mLifetimeCardActivity = mExtraAward.GetActivity() as UEWelfareActivity;
		}
		if (mWelfare == null)
		{
			return;
		}
		SetName(mBatchAward.GetName());
		SetChargeName();
		if (Icon != null)
		{
			UEUITools.SetSpriteName(Icon, mBatchAward.GetIcon());
		}
		if (BtnLabel != null)
		{
			BtnLabel.text = mWelfare.GetCondBtnText();
		}
		if (NeedDesc != null)
		{
			if (mWelfare.GetCondition() == WelfareCondition.COND_BLACK_CAT)
			{
				NeedDesc.text = string.Empty;
			}
			else if (mWelfare.IsContinueCharge())
			{
				if (!mWelfare.HasFinishCurAward() && mIndex == mWelfare.GetAwardIndex() + 1)
				{
					NeedDesc.text = string.Format(mWelfare.GetCondParam2Desc(), mBatchAward.GetCondNeedValue());
					if (GoToBtn != null)
					{
						GoToBtn.Show(true);
					}
				}
				else
				{
					NeedDesc.text = string.Empty;
					if (GoToBtn != null)
					{
						GoToBtn.Show(false);
					}
				}
			}
			else
			{
				NeedDesc.text = string.Format(mWelfare.GetCondLeftDesc(), mBatchAward.GetCondNeedValue());
			}
		}
		BatchAwardState state = mBatchAward.GetState();
		BatchAwardState extraAwardState = BatchAwardState.None;
		if (mExtraAward == null)
		{
			ShowAwardStates((int)state);
		}
		else
		{
			extraAwardState = mExtraAward.GetState();
			ShowAwardStatesProxy(state, extraAwardState);
		}
		if (mState != BatchAwardState.None && mState != state)
		{
			OnStateChanged(state);
			PlayStateTween(state);
		}
		else if (!PlayOnlyStateChanged)
		{
			PlayStateTween(state);
		}
		mState = state;
		mExtraAwardState = extraAwardState;
		if (VipRoot != null)
		{
			VipRoot.SetActive(mBatchAward.GetDoubleVipLevel() > 0);
		}
		if (VipLabel != null)
		{
			string text = string.Format(UEGlobal.GetString("WELFARE_DOUBLE_VIP"), mBatchAward.GetDoubleVipLevel());
			if (text.StartsWith("2x"))
			{
				Regex regex = new Regex("2x");
				string vipStr = regex.Replace(text, "Double");
				vipStr = UIUtility.FormatVipText(vipStr);
				Regex regex2 = new Regex("Double");
				vipStr = regex2.Replace(vipStr, "2x");
				VipLabel.text = vipStr;
			}
			else
			{
				VipLabel.text = UIUtility.FormatVipText(text);
			}
		}
		if (mWelfare.IsBuyBackActivity())
		{
			ShowBuyBackLeftTimes();
		}
		else if (UEGlobal.GetVipInfo() != null)
		{
			ShowVipStates(mBatchAward.GetCurVip() - UEGlobal.GetVipInfo().VipLevel);
		}
		if (OriPriceLabel != null)
		{
			OriPriceLabel.text = mBatchAward.GetOriPrice().ToString();
		}
		if (PriceLabel != null)
		{
			PriceLabel.text = mBatchAward.GetPrice().ToString();
		}
		if (CashIcon != null)
		{
			if (mWelfare.IsBuyBackActivity())
			{
				REPUTATION_CONFIG reputationConfig = UEDataUtil.GetReputationConfig();
				if (reputationConfig != null && reputationConfig.reputation_data.Length > 52)
				{
					REPUTATION_CONFIG.ReputaionData reputaionData = reputationConfig.reputation_data[52];
					if (CashIcon != null)
					{
						UEUITools.SetSpriteName(CashIcon, UIUtility.GetIconName(reputaionData.repu_icon));
					}
				}
			}
			else
			{
				UEWelfareActivity uEWelfareActivity = mWelfare as UEWelfareActivity;
				string text2 = uEWelfareActivity.GetCostIcon();
				if (string.IsNullOrEmpty(text2))
				{
					text2 = "common_ico_diamond_gold";
				}
				UEUITools.SetSpriteName(CashIcon, text2);
			}
		}
		if (MonthCardRoot != null)
		{
		}
		OnInitAward();
	}

	public void ShowAwardStates(int stateIndex)
	{
		if (AwardStates == null)
		{
			return;
		}
		for (int i = 0; i < AwardStates.Length; i++)
		{
			if (AwardStates[i] != null && stateIndex != i)
			{
				AwardStates[i].SetActive(false);
			}
		}
		if (stateIndex >= 0 && stateIndex < AwardStates.Length && AwardStates[stateIndex] != null)
		{
			AwardStates[stateIndex].SetActive(true);
		}
	}

	private void ShowAwardStatesProxy(BatchAwardState awardState, BatchAwardState extraAwardState)
	{
		int num = -1;
		if (awardState == BatchAwardState.Unfinished)
		{
			NormalAwardAcceptedFlags = false;
			ExtraAwardAcceptedFlags = false;
			num = 0;
		}
		else if (awardState == BatchAwardState.Ungeted)
		{
			NormalAwardAcceptedFlags = false;
			ExtraAwardAcceptedFlags = false;
			num = 1;
		}
		else if (awardState == BatchAwardState.Geted && extraAwardState == BatchAwardState.Ungeted)
		{
			NormalAwardAcceptedFlags = true;
			ExtraAwardAcceptedFlags = false;
			num = 3;
		}
		else if (awardState == BatchAwardState.Geted && extraAwardState == BatchAwardState.Geted)
		{
			NormalAwardAcceptedFlags = true;
			ExtraAwardAcceptedFlags = true;
			num = 2;
		}
		if (num >= 0)
		{
			ShowAwardStates(num);
		}
	}

	public void ShowVipStates(int vipDiff)
	{
		int num = 0;
		string text = string.Empty;
		if (vipDiff < 0)
		{
			num = 0;
			text = string.Empty;
		}
		else if (vipDiff == 0)
		{
			num = 1;
			text = string.Format(UEGlobal.GetString("WELFARE_EQUAL_TO_CUR_VIP_LEFT_NUMBER"), mBatchAward.GetNumber());
		}
		else if (vipDiff > 0)
		{
			num = 2;
			text = string.Format(UEGlobal.GetString("WELFARE_GREATER_THAN_CUR_VIP_LEFT_NUMBER"), mBatchAward.GetNumber());
		}
		if (LeftNumLabel != null)
		{
			LeftNumLabel.text = text;
		}
		if (VipStates == null)
		{
			return;
		}
		for (int i = 0; i < VipStates.Length; i++)
		{
			if (VipStates[i] != null && num != i)
			{
				VipStates[i].SetActive(false);
			}
		}
		if (num >= 0 && num < VipStates.Length && VipStates[num] != null)
		{
			VipStates[num].SetActive(true);
		}
	}

	protected virtual void OnStateChanged(BatchAwardState newState)
	{
	}

	protected virtual void PlayStateTween(BatchAwardState state)
	{
		if (AwardStatesTween != null)
		{
			if (state >= BatchAwardState.Unfinished && (int)state < AwardStatesTween.Length && AwardStatesTween[(int)state] != 0)
			{
				UEUITools.PlayTween(this, AwardStatesTween[(int)state]);
			}
		}
	}

	protected virtual void OnInitAward()
	{
	}

	protected void InitAwardCell(DlgAwardCell awardCell, Award award)
	{
		if (awardCell != null && award != null)
		{
			awardCell.InitAward(award.GetAwardType(), award.awardAmount, (uint)award.awardID);
		}
	}

	public BatchAward GetBatchAward()
	{
		return mBatchAward;
	}

	public void ClearName()
	{
		SetName(string.Empty);
	}

	private void SetName(string name)
	{
		if (Name != null)
		{
			Name.text = name;
		}
		if (AwardNames == null)
		{
			return;
		}
		for (int i = 0; i < AwardNames.Length; i++)
		{
			if (AwardNames[i] != null)
			{
				AwardNames[i].text = name;
			}
		}
	}

	private void ShowBuyBackLeftTimes()
	{
		if (LeftNumLabel != null)
		{
			LeftNumLabel.text = string.Format(UEGlobal.GetString("WELFARE_BUY_BACK_LEFT_NUMBER"), mBatchAward.GetNumber());
		}
	}

	private void SetChargeName()
	{
		if (ChargeName != null)
		{
			UEChargeConf config = UEGlobal.GetXmlConfigMan().GetConfig<UEChargeConf>(UEXmlConfigMan.ConfigType.Charge);
			UEChargeConf.ItemConf itemConf = null;
			if (!string.IsNullOrEmpty(mBatchAward.GetChargeID()))
			{
				itemConf = config.GetChargeItemData(mBatchAward.GetChargeID());
			}
			if (itemConf != null)
			{
				ChargeName.text = itemConf.itemDes;
			}
			else
			{
				ChargeName.text = mBatchAward.GetName();
			}
		}
	}
}
