internal class DlgExpCompensation : DlgPanel
{
	public UILabel FreeExpRatio;

	public UILabel FreeExp;

	public UILabel FreeExpPercent;

	public DlgButton FreeBtn;

	public UISprite FreevipIcon;

	public UILabel FreevipExpAddLabel;

	public UISprite FreeRepuIcon;

	public UILabel FreeRepuLabel;

	public UILabel TwoExpRatio;

	public UILabel TwoExp;

	public UILabel TwoExpPercent;

	public UILabel TwoCostItem;

	public UISprite TwoItemIcon;

	public DlgButton TwoBtn;

	public UISprite TwovipIcon;

	public UILabel TwovipExpAddLabel;

	public UISprite TwoRepuIcon;

	public UILabel TwoRepuLabel;

	public UILabel ThreeExpRatio;

	public UILabel ThreeExp;

	public UILabel ThreeExpPercent;

	public UILabel ThreeCostItem;

	public UISprite ThreeItemIcon;

	public DlgButton ThreeBtn;

	public UISprite ThreevipIcon;

	public UILabel ThreevipExpAddLabel;

	public UISprite ThreeRepuIcon;

	public UILabel ThreeRepuLabel;

	public UILabel DownGetExp;

	private UEExpCompensationMan expCompensation;

	private SPECIAL_ID_CONFIG specialConfig;

	public override void OnInit()
	{
		base.OnInit();
		expCompensation = UEGlobal.GetExpCompensation();
		if (FreeBtn != null)
		{
			FreeBtn.SetOnClickCallback(FreeOnlcik);
		}
		if (TwoBtn != null)
		{
			TwoBtn.SetOnClickCallback(TwoOnclick);
		}
		if (ThreeBtn != null)
		{
			ThreeBtn.SetOnClickCallback(ThreeOnclick);
		}
		int level = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
		if (FreevipIcon != null && FreevipExpAddLabel != null)
		{
			FreevipExpAddLabel.text = UEHostVip.GetShowExpString(UEHostVip.EXP_RATIO.COMPENSATE_EXT_RATIO);
			if (UEHostVip.IsMyVipHaveExpAddtion(UEHostVip.EXP_RATIO.COMPENSATE_EXT_RATIO))
			{
				UEUITools.SetSpriteName(FreevipIcon, UEHostVip.GetVipIconName(level));
				FreevipIcon.SetGray(false);
				FreevipExpAddLabel.SetGray(false);
			}
			else
			{
				UEUITools.SetSpriteName(FreevipIcon, UEHostVip.GetVipIconName(UEHostVip.GetFirstExpHaveAddition(UEHostVip.EXP_RATIO.COMPENSATE_EXT_RATIO)));
				FreevipIcon.SetGray(true);
				FreevipExpAddLabel.SetGray(true);
			}
		}
		if (TwovipIcon != null && TwovipExpAddLabel != null)
		{
			TwovipExpAddLabel.text = UEHostVip.GetShowExpString(UEHostVip.EXP_RATIO.COMPENSATE_EXT_RATIO);
			if (UEHostVip.IsMyVipHaveExpAddtion(UEHostVip.EXP_RATIO.COMPENSATE_EXT_RATIO))
			{
				UEUITools.SetSpriteName(TwovipIcon, UEHostVip.GetVipIconName(level));
				TwovipIcon.SetGray(false);
				TwovipExpAddLabel.SetGray(false);
			}
			else
			{
				UEUITools.SetSpriteName(TwovipIcon, UEHostVip.GetVipIconName(UEHostVip.GetFirstExpHaveAddition(UEHostVip.EXP_RATIO.COMPENSATE_EXT_RATIO)));
				TwovipIcon.SetGray(true);
				TwovipExpAddLabel.SetGray(true);
			}
		}
		if (ThreevipIcon != null && ThreevipExpAddLabel != null)
		{
			ThreevipExpAddLabel.text = UEHostVip.GetShowExpString(UEHostVip.EXP_RATIO.COMPENSATE_EXT_RATIO);
			if (UEHostVip.IsMyVipHaveExpAddtion(UEHostVip.EXP_RATIO.COMPENSATE_EXT_RATIO))
			{
				UEUITools.SetSpriteName(ThreevipIcon, UEHostVip.GetVipIconName(level));
				ThreevipIcon.SetGray(false);
				ThreevipExpAddLabel.SetGray(false);
			}
			else
			{
				UEUITools.SetSpriteName(ThreevipIcon, UEHostVip.GetVipIconName(UEHostVip.GetFirstExpHaveAddition(UEHostVip.EXP_RATIO.COMPENSATE_EXT_RATIO)));
				ThreevipIcon.SetGray(true);
				ThreevipExpAddLabel.SetGray(true);
			}
		}
		REPUTATION_CONFIG reputationConfig = UEDataUtil.GetReputationConfig();
		if (reputationConfig != null && reputationConfig.reputation_data.Length > 52)
		{
			REPUTATION_CONFIG.ReputaionData reputaionData = reputationConfig.reputation_data[52];
			if (FreeRepuIcon != null)
			{
				UEUITools.SetSpriteName(FreeRepuIcon, UIUtility.GetIconName(reputaionData.repu_icon));
			}
			if (TwoRepuIcon != null)
			{
				UEUITools.SetSpriteName(FreeRepuIcon, UIUtility.GetIconName(reputaionData.repu_icon));
			}
			if (ThreeRepuIcon != null)
			{
				UEUITools.SetSpriteName(FreeRepuIcon, UIUtility.GetIconName(reputaionData.repu_icon));
			}
		}
		specialConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialConfig != null)
		{
			if (FreeExpRatio != null)
			{
				FreeExpRatio.text = specialConfig.compensate_exp_info[0].compensate_exp_ratio * 100f + "%";
			}
			if (TwoExpRatio != null)
			{
				TwoExpRatio.text = specialConfig.compensate_exp_info[1].compensate_exp_ratio * 100f + "%";
			}
			if (ThreeExpRatio != null)
			{
				ThreeExpRatio.text = specialConfig.compensate_exp_info[2].compensate_exp_ratio * 100f + "%";
			}
			ShowUIIcon(TwoItemIcon, specialConfig.compensate_exp_info[1].compensate_exp_item);
			ShowUIIcon(ThreeItemIcon, specialConfig.compensate_exp_info[2].compensate_exp_item);
		}
	}

	private void ShowUIIcon(UISprite sp, int type)
	{
		switch (type)
		{
		case 0:
			SetSprite(sp, UIAtlasMan.AtlasType.Main, string.Empty);
			break;
		case 1:
			SetSprite(sp, UIAtlasMan.AtlasType.Main, "common_ico_gold");
			break;
		case 2:
			SetSprite(sp, UIAtlasMan.AtlasType.Main, "common_ico_diamond_blue");
			break;
		case 3:
			SetSprite(sp, UIAtlasMan.AtlasType.Main, "common_ico_diamond_gold");
			break;
		}
	}

	private void SetSprite(UISprite IconSprite, UIAtlasMan.AtlasType atlasType, string spriteName)
	{
		if (IconSprite != null)
		{
			IconSprite.atlas = UEGlobal.GetAtlasMan().GetAltas(atlasType);
			IconSprite.spriteName = spriteName;
		}
	}

	public void UpdateView()
	{
		long needExp = 0L;
		long curExp = 0L;
		UEPlayerUtil.GetExp(out curExp, out needExp);
		if (expCompensation != null)
		{
			if (FreeExp != null)
			{
				FreeExp.text = expCompensation.exp1.ToString();
			}
			if (FreeExpPercent != null)
			{
				FreeExpPercent.text = (expCompensation.exp1 * 100 / needExp).ToString("0") + "%";
			}
			if (TwoExp != null)
			{
				TwoExp.text = expCompensation.exp2.ToString();
			}
			if (TwoExpPercent != null)
			{
				TwoExpPercent.text = (expCompensation.exp2 * 100 / needExp).ToString("0") + "%";
			}
			if (ThreeExp != null)
			{
				ThreeExp.text = expCompensation.exp3.ToString();
			}
			if (ThreeExpPercent != null)
			{
				ThreeExpPercent.text = (expCompensation.exp3 * 100 / needExp).ToString("0") + "%";
			}
			if (DownGetExp != null)
			{
				DownGetExp.text = expCompensation.exp1.ToString();
			}
			if (TwoCostItem != null)
			{
				TwoCostItem.text = expCompensation.cashCost2.ToString();
			}
			if (ThreeCostItem != null)
			{
				ThreeCostItem.text = expCompensation.cashCost3.ToString();
			}
			if (FreeRepuLabel != null)
			{
				FreeRepuLabel.text = expCompensation.repuCost1.ToString();
			}
			if (TwoRepuLabel != null)
			{
				TwoRepuLabel.text = expCompensation.repuCost2.ToString();
			}
			if (ThreeRepuLabel != null)
			{
				ThreeRepuLabel.text = expCompensation.repuCost3.ToString();
			}
		}
	}

	public void FreeOnlcik()
	{
		int compensate_exp_item = specialConfig.compensate_exp_info[0].compensate_exp_item;
		if (expCompensation != null && specialConfig != null)
		{
			int repuCost = expCompensation.repuCost1;
			int reputaionByIndex = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL);
			string text = null;
			text = string.Format(UEGlobal.GetString("EXPCOMPENSATION_FREE"), expCompensation.repuCost1, expCompensation.exp1);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text, string.Empty, CallbackBuy, 0, repuCost);
		}
	}

	public void TwoOnclick()
	{
		if (expCompensation != null)
		{
			int cashCost = expCompensation.cashCost2;
			int compensate_exp_item = specialConfig.compensate_exp_info[1].compensate_exp_item;
			long exp = expCompensation.exp2;
			GetGain(cashCost, compensate_exp_item, exp, 1);
		}
	}

	public void ThreeOnclick()
	{
		if (expCompensation != null)
		{
			int cashCost = expCompensation.cashCost3;
			int compensate_exp_item = specialConfig.compensate_exp_info[2].compensate_exp_item;
			long exp = expCompensation.exp3;
			GetGain(cashCost, compensate_exp_item, exp, 2);
		}
	}

	public void GetGain(int mCostCount, int costType, long exp, int index)
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null && index >= 0 && index <= 2)
		{
			int num = 0;
			switch (index)
			{
			case 0:
				num = expCompensation.repuCost1;
				break;
			case 1:
				num = expCompensation.repuCost2;
				break;
			case 2:
				num = expCompensation.repuCost3;
				break;
			}
			int reputaionByIndex = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL);
			float cash_effortvalue_ratio = specialConfig.cash_effortvalue_ratio;
			switch (costType)
			{
			case 1:
			{
				string text3 = null;
				text3 = string.Format(UEGlobal.GetString("EXPCOMPENSATION_COIN"), mCostCount, num, exp);
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text3, string.Empty, CallbackBuy, index, num);
				break;
			}
			case 2:
			{
				string text2 = null;
				text2 = string.Format(UEGlobal.GetString("EXPCOMPENSATION_BLUE"), mCostCount, num, exp);
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text2, string.Empty, CallbackBuy, index, num);
				break;
			}
			case 3:
			{
				string text = null;
				text = string.Format(UEGlobal.GetString("EXPCOMPENSATION_GOLD"), mCostCount, num, exp);
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text, string.Empty, CallbackBuy, index, num);
				break;
			}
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
		if (hostTreasure == null || expCompensation == null)
		{
			return;
		}
		int num = (int)info1;
		int num2 = (int)info2;
		int reputaionByIndex = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL);
		if (reputaionByIndex < num2)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("EFFORT_NOT_ENOUGH"));
		}
		else
		{
			if (num < 0 || num > 2)
			{
				return;
			}
			int compensate_exp_item = specialConfig.compensate_exp_info[num].compensate_exp_item;
			int num3 = 0;
			switch (num)
			{
			case 0:
				num3 = expCompensation.cashCost1;
				break;
			case 1:
				num3 = expCompensation.cashCost2;
				break;
			case 2:
				num3 = expCompensation.cashCost3;
				break;
			}
			switch (compensate_exp_item)
			{
			case 0:
				UEC2SCmd.GainCompensateExp((byte)num);
				break;
			case 1:
				if (hostTreasure.CheckMoney(num3, true))
				{
					UEC2SCmd.GainCompensateExp((byte)num);
				}
				break;
			case 2:
			{
				long unbindcost2 = 0L;
				if (hostTreasure.CheckCash(num3, ref unbindcost2, true, true))
				{
					UEC2SCmd.GainCompensateExp((byte)num);
				}
				break;
			}
			case 3:
			{
				long unbindcost = 0L;
				if (hostTreasure.CheckCash(num3, ref unbindcost, false, true))
				{
					UEC2SCmd.GainCompensateExp((byte)num);
				}
				break;
			}
			}
		}
	}
}
