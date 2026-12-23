using UnityEngine;

public class DlgBattle : DlgPanel
{
	private enum Condition
	{
		FulFillVital = 0,
		FulFillTick = 1,
		VitalNotEnough = 2,
		LevelNotEnough = 3
	}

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

	public DlgButton ModeSelectBtn;

	public UILabel RewardAndCostRatio;

	private const int MAX_PLAYER_LEVEL = 200;

	public string TexturePath = "Interface&Atlas&Textures&Texture_Map&16";

	private DYNAMIC_INSTANCE_CONFIG mConfig;

	private BATTLE_FIELD_CONFIG battle_config;

	private uint mBattleInstanceId;

	private int selected_batch = -1;

	private Condition[] conditions;

	private BATTLE_FIELD_CONFIG.batch_info[] batchinfos;

	private bool[] isticket;

	private int[] ticketneednum;

	private int[] vitalneednum;

	public override void OnInit()
	{
		base.OnInit();
		selected_batch = -1;
		mBattleInstanceId = ((UEGlobal.GetBattleMan() != null) ? UEGlobal.GetBattleMan().GetInstanceId(6899u) : 0u);
		mConfig = ((UEGlobal.GetBattleMan() != null) ? UEGlobal.GetBattleMan().GetBattleInstanceConfig(6899u) : null);
		battle_config = ((UEGlobal.GetBattleMan() != null) ? UEGlobal.GetBattleMan().GetBattleFieldConfig(6899u) : null);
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
		if (ModeSelectBtn != null)
		{
			ModeSelectBtn.SetOnClickCallback(ModeSelectHandler);
		}
		ModeSelectInit();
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
		UETeamPlatformBaseMan.TeamPlatform_STATE battleState = battleMan.GetBattleState(mBattleInstanceId);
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
		UEBattleMan battleMan = UEGlobal.GetBattleMan();
		if (battleMan != null && battleMan.CheckCanRegister(mBattleInstanceId) && UEGlobal.GetGame() != null && mConfig != null)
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
		if (batchinfos == null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BATTLE_ERROR"));
			return;
		}
		if (selected_batch < 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BATTLE_LEVEL_NOT_ENOUGH"));
			return;
		}
		UEBattleMan battleMan = UEGlobal.GetBattleMan();
		if (battleMan != null)
		{
			battleMan.DoRegister(mBattleInstanceId, selected_batch);
		}
	}

	private void CancelClickHandler()
	{
		UEBattleMan battleMan = UEGlobal.GetBattleMan();
		if (battleMan != null)
		{
			UEGlobal.GetBattleMan().DoRegisterCancel(mBattleInstanceId);
		}
	}

	public void RefreshRegisterState()
	{
		if (UEGlobal.GetBattleMan() != null)
		{
			UETeamPlatformBaseMan.TeamPlatform_STATE battleState = UEGlobal.GetBattleMan().GetBattleState(mBattleInstanceId);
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
				dialog.SelectShop(7054);
			}
		}
	}

	private void PrizeClickHandler()
	{
		DlgBattleAward dlgBattleAward = UEGlobal.GetUIMan().OpenDialog<DlgBattleAward>();
		if (dlgBattleAward != null)
		{
			dlgBattleAward.SetInfo(6899u);
		}
	}

	private void HelpClickHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgBattleInfo>();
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

	private void ModeSelectHandler()
	{
		DlgBattleModeSelect dlgBattleModeSelect = UIManager.Instance.OpenDialog<DlgBattleModeSelect>();
		UEBattleMan battleMan = UEGlobal.GetBattleMan();
		if (battleMan == null || batchinfos == null)
		{
			return;
		}
		if (battleMan.GetBattleState(6899u) != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BATTLE_ALREADY_REGISTER"));
		}
		else if (selected_batch < 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BATTLE_LEVEL_NOT_ENOUGH"));
		}
		else if (selected_batch >= batchinfos.Length)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BATTLE_ERROR"));
		}
		else if (dlgBattleModeSelect != null)
		{
			dlgBattleModeSelect.InitModelSelect(this, ModeCellOnCreate, ModeCellOnSelect);
			if (selected_batch >= 0 && selected_batch < batchinfos.Length)
			{
				dlgBattleModeSelect.SelectModeCell(selected_batch);
			}
		}
	}

	private void ModeSelectInit()
	{
		if (mConfig == null || battle_config == null || battle_config.batch_infos == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostPlayer == null || hostTreasure == null)
		{
			return;
		}
		if (conditions == null)
		{
			conditions = new Condition[battle_config.batch_infos.Length];
		}
		if (ticketneednum == null)
		{
			ticketneednum = new int[battle_config.batch_infos.Length];
		}
		if (vitalneednum == null)
		{
			vitalneednum = new int[battle_config.batch_infos.Length];
		}
		if (isticket == null)
		{
			isticket = new bool[battle_config.batch_infos.Length];
		}
		batchinfos = battle_config.batch_infos;
		int curVital = hostTreasure.CurVital;
		int num = 0;
		if (mConfig.premise_item != null)
		{
			num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mConfig.premise_item.id) : 0);
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		for (int i = 0; i < batchinfos.Length; i++)
		{
			flag = false;
			flag2 = false;
			flag3 = false;
			if (mConfig.premise_item != null)
			{
				ticketneednum[i] = (int)((float)mConfig.premise_item.cost * batchinfos[i].coef);
				if (mConfig.premise_item.cost > 0)
				{
					if (num >= ticketneednum[i])
					{
						isticket[i] = true;
						flag = true;
					}
					else
					{
						flag = false;
						isticket[i] = false;
					}
				}
			}
			else
			{
				isticket[i] = false;
				ticketneednum[i] = 0;
			}
			vitalneednum[i] = (int)((float)mConfig.min_vital_req * batchinfos[i].coef);
			if (hostTreasure.CurVital >= vitalneednum[i])
			{
				flag2 = true;
			}
			if (hostPlayer.Level >= batchinfos[i].level)
			{
				flag3 = true;
			}
			if (!flag3)
			{
				conditions[i] = Condition.LevelNotEnough;
			}
			else if (flag)
			{
				conditions[i] = Condition.FulFillTick;
			}
			else if (flag2)
			{
				conditions[i] = Condition.FulFillVital;
			}
			else
			{
				conditions[i] = Condition.VitalNotEnough;
			}
		}
		selected_batch = -1;
		UEBattleMan battleMan = UEGlobal.GetBattleMan();
		if (battleMan == null)
		{
			return;
		}
		if (battleMan.GetBattleState(6899u) == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister)
		{
			for (int num2 = conditions.Length - 1; num2 >= 0; num2--)
			{
				if (conditions[num2] == Condition.FulFillVital || conditions[num2] == Condition.FulFillTick)
				{
					selected_batch = num2;
					if (isticket[num2])
					{
						UpdateModeInfomation(isticket[num2], ticketneednum[num2], batchinfos[num2].coef, num2);
					}
					else
					{
						UpdateModeInfomation(isticket[num2], vitalneednum[num2], batchinfos[num2].coef, num2);
					}
					break;
				}
			}
			if (selected_batch == -1)
			{
				if (isticket[0])
				{
					UpdateModeInfomation(isticket[0], ticketneednum[0], batchinfos[0].coef, 0);
				}
				else
				{
					UpdateModeInfomation(isticket[0], vitalneednum[0], batchinfos[0].coef, 0);
				}
			}
			battleMan.selected_batch = selected_batch;
		}
		else
		{
			selected_batch = battleMan.selected_batch;
			if (selected_batch == -1)
			{
				UpdateModeInfomation(isticket[0], ticketneednum[0], batchinfos[0].coef, 0);
			}
			else if (isticket[selected_batch])
			{
				UpdateModeInfomation(isticket[selected_batch], ticketneednum[selected_batch], batchinfos[selected_batch].coef, selected_batch);
			}
			else
			{
				UpdateModeInfomation(isticket[selected_batch], vitalneednum[selected_batch], batchinfos[selected_batch].coef, selected_batch);
			}
		}
	}

	private void ModeCellOnCreate(DlgBattleModeCell cell, int index)
	{
		if (!(cell == null) && batchinfos != null && index >= 0 && index < batchinfos.Length)
		{
			if (isticket[index])
			{
				cell.InitCellUI(isticket[index], ticketneednum[index], batchinfos[index].coef, batchinfos[index].level);
			}
			else
			{
				cell.InitCellUI(isticket[index], vitalneednum[index], batchinfos[index].coef, batchinfos[index].level);
			}
		}
	}

	private void ModeCellOnSelect(DlgBattleModeCell cell, int index)
	{
		if (cell == null || batchinfos == null || index < 0 || index >= batchinfos.Length)
		{
			return;
		}
		UEBattleMan battleMan = UEGlobal.GetBattleMan();
		if (battleMan == null || battleMan.GetBattleState(6779u) != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister)
		{
			return;
		}
		if (conditions[index] == Condition.FulFillTick || conditions[index] == Condition.FulFillVital)
		{
			cell.SetSelectEffect(true);
			DlgBattleModeSelect modeselect_parent = cell.modeselect_parent;
			if (modeselect_parent != null)
			{
				modeselect_parent.UnCheckOtherCellBut(index);
			}
			if (isticket[index])
			{
				UpdateModeInfomation(isticket[index], ticketneednum[index], batchinfos[index].coef, index);
			}
			else
			{
				UpdateModeInfomation(isticket[index], vitalneednum[index], batchinfos[index].coef, index);
			}
			selected_batch = index;
			battleMan.selected_batch = index;
		}
		else
		{
			switch (conditions[index])
			{
			case Condition.LevelNotEnough:
				UEGlobal.ShowNotify(UEGlobal.GetString("BATTLE_LEVEL_NOT_ENOUGH"));
				break;
			case Condition.VitalNotEnough:
				UEGlobal.ShowNotify(UEGlobal.GetString("BATTLE_VITAL_NOT_ENOUGH"));
				break;
			}
		}
	}

	public void UpdateModeInfomation(bool isusingticket, int num, float coef, int batchindex)
	{
		selected_batch = batchindex;
		if (isusingticket)
		{
			if (CostTipLabel != null)
			{
				CostTipLabel.text = UEGlobal.GetString("BATTLE_COST_ITEM3");
			}
			if (CostLabel != null)
			{
				CostLabel.text = num.ToString();
			}
			if (CostVitalSp != null)
			{
				CostVitalSp.gameObject.SetActive(false);
			}
			if (CostItemSp != null)
			{
				CostItemSp.gameObject.SetActive(true);
			}
		}
		else
		{
			if (CostTipLabel != null)
			{
				CostTipLabel.text = UEGlobal.GetString("BATTLE_COST_VITAL3");
			}
			if (CostLabel != null)
			{
				CostLabel.text = num.ToString();
			}
			if (CostVitalSp != null)
			{
				CostVitalSp.gameObject.SetActive(true);
			}
			if (CostItemSp != null)
			{
				CostItemSp.gameObject.SetActive(false);
			}
		}
		if (RewardAndCostRatio != null)
		{
			RewardAndCostRatio.text = string.Format(UEGlobal.GetString("BATTLE_COEF2"), coef.ToString("0.0"));
		}
	}
}
