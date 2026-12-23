using UnityEngine;

internal class DlgChaosBattle : DlgPanel
{
	public DlgButton BloodSkillbtn;

	public DlgButton ExchangeBtn;

	public DlgButton JoinBtn;

	public DlgButton CancelBtn;

	public DlgButton PrizeBtn;

	public UILabel CostLabel;

	public DlgInventoryItem costItem;

	public DlgButton CostItemHoverBtn;

	public DlgButton BuyItemBtn;

	public DlgButton HelpBtn;

	public UITexture MapTexture;

	private UECounter mCounter;

	public int BloodSkillLinkOperate = 135;

	public int ExchangeChaosWarLinkOperate = 136;

	public string mTexturePath = "Interface&Atlas&Textures&Texture_Map&10";

	private DYNAMIC_INSTANCE_CONFIG mConfig;

	public override void OnInit()
	{
		base.OnInit();
		mConfig = ((UEGlobal.GetChaorsWarMan() != null) ? UEGlobal.GetChaorsWarMan().GetChaorsWarInstanceConfig(7248u) : null);
		mCounter = new UECounter();
		mCounter.period = 1000u;
		mCounter.Reset();
		if (BloodSkillbtn != null)
		{
			BloodSkillbtn.SetOnClickCallback(BloodSkillbtnClickHandler);
		}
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
		if (mConfig != null && mConfig.premise_item != null)
		{
			if (costItem != null)
			{
				costItem.SetItem((uint)mConfig.premise_item.id);
			}
			bool flag = false;
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mConfig.premise_item.id) : 0);
			if (mConfig.premise_item.cost <= num)
			{
				flag = true;
			}
			if (CostLabel != null && mConfig != null)
			{
				CostLabel.text = mConfig.premise_item.cost + "/" + num;
			}
			if (BuyItemBtn != null)
			{
				BuyItemBtn.SetOnClickCallback(BuyItemClickHandler);
				BuyItemBtn.Show(!flag);
			}
			if (MapTexture != null)
			{
				UEGlobal.GetUIAsset(mTexturePath, MapTextureLoaded);
			}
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
		UEChaorsWarMan chaorsWarMan = UEGlobal.GetChaorsWarMan();
		if (chaorsWarMan == null)
		{
			Close();
			return;
		}
		UETeamPlatformBaseMan.TeamPlatform_STATE chaorsWarState = chaorsWarMan.GetChaorsWarState();
		if (JoinBtn != null)
		{
			JoinBtn.Show(chaorsWarState == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister);
		}
		if (CancelBtn != null)
		{
			CancelBtn.Show(chaorsWarState != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null)
		{
			mCounter.IncCounter(UEGlobal.GetTickTime());
			if (mCounter.IsFull())
			{
				Refresh();
				mCounter.Reset();
			}
		}
	}

	private void Refresh()
	{
		if (mConfig != null && 0 == 0)
		{
			bool flag = false;
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mConfig.premise_item.id) : 0);
			if (mConfig.premise_item.cost <= num)
			{
				flag = true;
			}
			if (CostLabel != null && mConfig != null)
			{
				CostLabel.text = mConfig.premise_item.cost + "/" + num;
			}
			if (BuyItemBtn != null)
			{
				BuyItemBtn.Show(!flag);
			}
		}
	}

	private void JoinClickHandler()
	{
		if (UEGlobal.GetChaorsWarMan() != null && UEGlobal.GetChaorsWarMan().CheckCanRegister(7250u) && UEGlobal.GetGame() != null)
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
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("ARENA_LOW_NET"), UEGlobal.GetString("CHAOS_WAR"), RegisterConfirm);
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
		if (UEGlobal.GetChaorsWarMan() != null)
		{
			UEGlobal.GetChaorsWarMan().DoRegister(7250u);
		}
	}

	private void CancelClickHandler()
	{
		if (UEGlobal.GetChaorsWarMan() != null)
		{
			switch (UEGlobal.GetChaorsWarMan().GetChaorsWarState())
			{
			case UETeamPlatformBaseMan.TeamPlatform_STATE.MatchOk:
			case UETeamPlatformBaseMan.TeamPlatform_STATE.Ready:
			case UETeamPlatformBaseMan.TeamPlatform_STATE.AllReady:
				UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_MATCH_CANCEL_ERRO"));
				break;
			case UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister:
				break;
			default:
				UEGlobal.GetChaorsWarMan().DoRegisterCancel(7250u);
				break;
			}
		}
	}

	public void RefreshRegisterState()
	{
		if (UEGlobal.GetChaorsWarMan() != null)
		{
			UETeamPlatformBaseMan.TeamPlatform_STATE chaorsWarState = UEGlobal.GetChaorsWarMan().GetChaorsWarState();
			if (JoinBtn != null)
			{
				JoinBtn.Show(chaorsWarState == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister);
			}
			if (CancelBtn != null)
			{
				CancelBtn.Show(chaorsWarState != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister);
			}
		}
	}

	private void BloodSkillbtnClickHandler()
	{
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(BloodSkillLinkOperate, string.Empty);
		}
	}

	private void ExchangeClickHandler()
	{
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(ExchangeChaosWarLinkOperate, string.Empty);
		}
	}

	private void PrizeClickHandler()
	{
		UEC2SCmd.GetSacrificeData();
		UEGlobal.GetUIMan().OpenDialog<DlgChaosBattleAward>();
	}

	private void BuyItemClickHandler()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null && mConfig.premise_item.id > 0)
		{
			dlgGeneralItemBuy.InitData((uint)mConfig.premise_item.id);
		}
	}

	private void HelpClickHandler()
	{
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
			UEUITools.ReleaseAsset(mTexturePath, MapTextureLoaded);
		}
	}
}
