using UnityEngine;

public class DlgActivityFestivalBattle : DlgPanel
{
	public DlgButton ExchangeBtn;

	public DlgButton JoinBtn;

	public DlgButton CancelBtn;

	public DlgButton PrizeBtn;

	public UILabel WaitPlayerLabel;

	public UILabel WaitTimeLabel;

	public UILabel CostLabel;

	public UISprite CostItemSp;

	public DlgButton CostItemHoverBtn;

	public UISprite CostVitalSp;

	public UILabel CostTipLabel;

	public DlgButton HelpBtn;

	public UITexture MapTexture;

	public string TexturePath = "Interface&Atlas&Textures&Texture_Map&6";

	private DYNAMIC_INSTANCE_CONFIG mConfig;

	private uint mFestivalInstanceId;

	public override void OnInit()
	{
		base.OnInit();
		mFestivalInstanceId = ((UEGlobal.GetBattleMan() != null) ? UEGlobal.GetBattleMan().GetInstanceId(9105u) : 0u);
		mConfig = ((UEGlobal.GetBattleMan() != null) ? UEGlobal.GetBattleMan().GetBattleInstanceConfig(9105u) : null);
		if (ExchangeBtn != null)
		{
			ExchangeBtn.SetOnClickCallback(ExchangeClickHandler);
		}
		if (JoinBtn != null)
		{
			JoinBtn.SetOnClickCallback(JoinClickHandler);
		}
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(CancelClickHandler);
		}
		if (PrizeBtn != null)
		{
			PrizeBtn.SetOnClickCallback(PrizeClickHandler);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpClickHandler);
		}
		if (CostItemHoverBtn != null)
		{
			CostItemHoverBtn.SetOnClickCallback(ShowHoverHandler);
		}
		bool flag = false;
		DATA_ESSENCE dATA_ESSENCE = null;
		if (mConfig != null && mConfig.premise_item != null)
		{
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mConfig.premise_item.id) : 0);
			if (mConfig.premise_item.cost > 0 && mConfig.premise_item.cost <= num)
			{
				flag = true;
				DATA_TYPE dt;
				dATA_ESSENCE = (DATA_ESSENCE)UEGlobal.GetDataMan().GetData((uint)mConfig.premise_item.id, ID_SPACE.ID_SPACE_ESSENCE, out dt);
			}
		}
		if (CostLabel != null && mConfig != null)
		{
			if (!flag)
			{
				CostLabel.text = mConfig.min_vital_req.ToString();
			}
			else
			{
				CostLabel.text = mConfig.premise_item.cost.ToString();
			}
		}
		if (CostVitalSp != null)
		{
			CostVitalSp.gameObject.SetActive(!flag);
		}
		if (CostItemSp != null)
		{
			CostItemSp.gameObject.SetActive(flag);
			if (flag && dATA_ESSENCE != null)
			{
				UEUITools.SetSpriteName(CostItemSp, UIUtility.GetIconName(dATA_ESSENCE.item_prop.icon_path));
			}
		}
		if (CostTipLabel != null)
		{
			if (!flag)
			{
				CostTipLabel.text = UEGlobal.GetString("BATTLE_COST_VITAL");
			}
			else if (dATA_ESSENCE != null)
			{
				CostTipLabel.text = string.Format(UEGlobal.GetString("BATTLE_COST_ITEM"), dATA_ESSENCE.name);
			}
		}
		if (MapTexture != null)
		{
			UEGlobal.GetUIAsset(TexturePath, MapTextureLoaded);
		}
	}

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null && MapTexture != null)
		{
			MapTexture.mainTexture = obj as Texture;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UEBattleMan battleMan = UEGlobal.GetBattleMan();
		if (battleMan == null)
		{
			Close();
			return;
		}
		UETeamPlatformBaseMan.TeamPlatform_STATE battleState = battleMan.GetBattleState(mFestivalInstanceId);
		if (JoinBtn != null)
		{
			JoinBtn.Show(battleState == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister);
		}
		if (CancelBtn != null)
		{
			CancelBtn.Show(battleState != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister);
		}
	}

	private void JoinClickHandler()
	{
		if (UEGlobal.GetBattleMan() != null && UEGlobal.GetBattleMan().CheckCanRegister(mFestivalInstanceId) && UEGlobal.GetGame() != null && mConfig != null)
		{
			UELocalInfo localInfo = UEGlobal.GetGame().LocalInfo;
			PING_STATE pING_STATE = PING_STATE.GOOD;
			if (localInfo != null)
			{
				float ping = 0f;
				pING_STATE = localInfo.GetPingPercent(ref ping);
			}
			if (pING_STATE == PING_STATE.MIDDLE_LOWER)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("ARENA_LOW_NET"), mConfig.name, RegisterConfirm);
			}
			else
			{
				DoRegishter();
			}
		}
	}

	private void RegisterConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			DoRegishter();
		}
	}

	private void DoRegishter()
	{
		if (UEGlobal.GetBattleMan() != null)
		{
			UEGlobal.GetBattleMan().DoRegister(mFestivalInstanceId);
		}
	}

	private void CancelClickHandler()
	{
		if (UEGlobal.GetBattleMan() != null)
		{
			UEGlobal.GetBattleMan().DoRegisterCancel(mFestivalInstanceId);
		}
	}

	public void RefreshRegisterState()
	{
		if (UEGlobal.GetBattleMan() != null)
		{
			UETeamPlatformBaseMan.TeamPlatform_STATE battleState = UEGlobal.GetBattleMan().GetBattleState(mFestivalInstanceId);
			if (JoinBtn != null)
			{
				JoinBtn.Show(battleState == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister);
			}
			if (CancelBtn != null)
			{
				CancelBtn.Show(battleState != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister);
			}
		}
	}

	private void ExchangeClickHandler()
	{
		DlgExchangeMain dlgExchangeMain = UEGlobal.GetUIMan().OpenDialog<DlgExchangeMain>();
		if (dlgExchangeMain != null)
		{
			DlgExchange dialog = UEGlobal.GetUIMan().GetDialog<DlgExchange>();
			if (dialog != null)
			{
				dialog.SelectShop(8472);
			}
		}
	}

	private void PrizeClickHandler()
	{
		DlgActivityFestivalBattleAward dlgActivityFestivalBattleAward = UEGlobal.GetUIMan().OpenDialog<DlgActivityFestivalBattleAward>();
		if (dlgActivityFestivalBattleAward != null)
		{
			dlgActivityFestivalBattleAward.SetInfo(9105u);
		}
	}

	private void HelpClickHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgActivityFestivalBattleHelp>();
	}

	private void ShowHoverHandler()
	{
		if (mConfig != null && mConfig.premise_item != null)
		{
			UIUtility.ShowIvtrItemHover((uint)mConfig.premise_item.id);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (MapTexture != null)
		{
			MapTexture.mainTexture = null;
			UEUITools.ReleaseAsset(TexturePath, MapTextureLoaded);
		}
	}
}
