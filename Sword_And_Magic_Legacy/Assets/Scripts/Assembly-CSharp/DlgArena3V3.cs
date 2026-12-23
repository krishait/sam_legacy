using System.Collections.Generic;
using UnityEngine;

public class DlgArena3V3 : DlgPanel
{
	public DlgButton _returnBtn;

	public UILabel RankLabel;

	public UILabel WeekWinLabel;

	public UILabel WeekFailLabel;

	public UILabel WinTodayLabel;

	public DlgButton JoinBtn;

	public DlgButton CancelBtn;

	public DlgButton TicketBtn;

	public DlgButton HelpBtn;

	public GameObject[] TodayFailFlags;

	public DlgButton ResetButton;

	public DlgButton Awardbutton;

	public DlgScrollView TitleView;

	public DlgButton RankButton;

	public GameObject MailAwardFlag;

	public UILabel CashAwardLabel1;

	public UILabel CashAwardLabel2;

	public UILabel MoneyAwardLabel1;

	public UILabel MoneyAwardLabel2;

	private List<UIDataArena3v3Title> mTitleConfigs;

	public override void OnInit()
	{
		base.OnInit();
		if (JoinBtn != null)
		{
			JoinBtn.SetOnClickCallback(ArenaRegisterHandler);
		}
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(ArenaCancelHandler);
		}
		if (TicketBtn != null)
		{
			TicketBtn.SetOnClickCallback(ArenaTicketHandler);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
		if (_returnBtn != null)
		{
			_returnBtn.SetOnClickCallback(BackToArena);
		}
		if (ResetButton != null)
		{
			ResetButton.SetOnClickCallback(ResetHandler);
		}
		if (Awardbutton != null)
		{
			Awardbutton.SetOnClickCallback(AwardHandler);
		}
		if (RankButton != null)
		{
			RankButton.SetOnClickCallback(RankHandler);
		}
		UETitleMan titleMan = UEGlobal.GetTitleMan();
		mTitleConfigs = UIDataUtil.GetLstArena3v3Title();
		int num = -1;
		if (titleMan != null && titleMan.titleInfo != null && mTitleConfigs != null)
		{
			for (int i = 0; i < titleMan.titleInfo.Count; i++)
			{
				if (titleMan.titleInfo[i].CanUse)
				{
					for (int j = 0; j < mTitleConfigs.Count; j++)
					{
						if (titleMan.titleInfo[i].id == mTitleConfigs[j].titleId)
						{
							num = j;
							break;
						}
					}
				}
				if (num != -1)
				{
					break;
				}
			}
		}
		if (num == -1)
		{
			num = mTitleConfigs.Count - 1;
		}
		if (TitleView != null)
		{
			TitleView.Init(mTitleConfigs.Count, CreateTitleCell, SelectTitleCell);
			TitleView.UpdateView(num);
		}
	}

	private void CreateTitleCell(DlgGridCell cell, int index)
	{
		DlgArena3V3TitleCell component = cell.GetComponent<DlgArena3V3TitleCell>();
		if (component != null)
		{
			component.SetInfo(mTitleConfigs[index]);
		}
	}

	private void SelectTitleCell(DlgGridCell cell, int index)
	{
	}

	private void BackToArena()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgArenaMain>();
		Close();
	}

	private void HelpBtnHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgArena3V3Help>();
	}

	public override void OnShow()
	{
		base.OnShow();
		UEC2SDlv.GetArenaInfo();
	}

	public void UpdateArenaInfo()
	{
		UEArenaMan arenaMan = UEGlobal.GetArenaMan();
		if (arenaMan == null)
		{
			return;
		}
		if (RankLabel != null)
		{
			if (arenaMan.MyRank == 0)
			{
				RankLabel.text = UEGlobal.GetString("NO_RANK");
			}
			else
			{
				RankLabel.text = arenaMan.MyRank.ToString();
			}
		}
		if (WeekWinLabel != null)
		{
			WeekWinLabel.text = arenaMan.WeekWinNum.ToString();
		}
		if (WeekFailLabel != null)
		{
			WeekFailLabel.text = arenaMan.WeekFailNum.ToString();
		}
		if (WinTodayLabel != null)
		{
			WinTodayLabel.text = arenaMan.TodayWinNum.ToString();
		}
		if (TodayFailFlags != null)
		{
			for (int i = 0; i < TodayFailFlags.Length; i++)
			{
				if (!(TodayFailFlags[i] == null))
				{
					if (i < arenaMan.TodayFailNum)
					{
						TodayFailFlags[i].SetActive(true);
					}
					else
					{
						TodayFailFlags[i].SetActive(false);
					}
				}
			}
		}
		ARENA_CONFIG arenaConfig = UEDataUtil.GetArenaConfig();
		if (arenaConfig != null)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (arenaMan.ArenaTicketStatus == UEArenaMan.TICKET_STATUS.TICKET_STATUS_NULL && arenaMan.TodayWinNum == 0 && arenaMan.TodayFailNum == 0)
			{
				num = 0;
				num2 = 0;
				num3 = 0;
				num4 = 0;
			}
			else
			{
				if (arenaMan.TodayWinNum < arenaConfig.moneyAwards.Length)
				{
					if (arenaConfig.moneyAwards[arenaMan.TodayWinNum].awards.Length > 0)
					{
						num = arenaConfig.moneyAwards[arenaMan.TodayWinNum].awards[0].mount;
					}
					if (arenaConfig.moneyAwards[arenaMan.TodayWinNum].awards.Length > 1)
					{
						num2 = arenaConfig.moneyAwards[arenaMan.TodayWinNum].awards[1].mount;
					}
				}
				if (arenaMan.TodayWinNum < arenaConfig.moneyAwards.Length)
				{
					if (arenaConfig.cashAwards[arenaMan.TodayWinNum].awards.Length > 0)
					{
						num3 = arenaConfig.cashAwards[arenaMan.TodayWinNum].awards[0].mount;
					}
					if (arenaConfig.cashAwards[arenaMan.TodayWinNum].awards.Length > 1)
					{
						num4 = arenaConfig.cashAwards[arenaMan.TodayWinNum].awards[1].mount;
					}
				}
			}
			if (MoneyAwardLabel1 != null)
			{
				MoneyAwardLabel1.text = num.ToString();
			}
			if (MoneyAwardLabel2 != null)
			{
				MoneyAwardLabel2.text = num2.ToString();
			}
			if (CashAwardLabel1 != null)
			{
				CashAwardLabel1.text = num3.ToString();
			}
			if (CashAwardLabel2 != null)
			{
				CashAwardLabel2.text = num4.ToString();
			}
		}
		if (MailAwardFlag != null)
		{
			if (arenaMan.ArenaTicketStatus != UEArenaMan.TICKET_STATUS.TICKET_STATUS_NULL && (arenaMan.TodayWinNum == 5 || arenaMan.TodayFailNum == 3))
			{
				MailAwardFlag.SetActive(true);
			}
			else
			{
				MailAwardFlag.SetActive(false);
			}
		}
		RefreshRegisterState();
	}

	public void RefreshRegisterState()
	{
		if (UEGlobal.GetArenaMan() != null && UEGlobal.GetArenaMan().GetArenaState() == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister)
		{
			if (UEGlobal.GetArenaMan().ArenaTicketStatus == UEArenaMan.TICKET_STATUS.TICKET_STATUS_NULL)
			{
				if (JoinBtn != null)
				{
					JoinBtn.Show(false);
				}
				if (TicketBtn != null)
				{
					TicketBtn.Show(true);
				}
			}
			else
			{
				if (JoinBtn != null)
				{
					JoinBtn.Show(true);
				}
				if (TicketBtn != null)
				{
					TicketBtn.Show(false);
				}
			}
			if (CancelBtn != null)
			{
				CancelBtn.Show(false);
			}
		}
		else
		{
			if (JoinBtn != null)
			{
				JoinBtn.Show(false);
			}
			if (TicketBtn != null)
			{
				TicketBtn.Show(false);
			}
			if (CancelBtn != null)
			{
				CancelBtn.Show(true);
			}
		}
	}

	private void ArenaRegisterHandler()
	{
		if (UEGlobal.GetArenaMan() != null && UEGlobal.GetArenaMan().CheckCanRegister(4301u) && UEGlobal.GetGame() != null)
		{
			UELocalInfo localInfo = UEGlobal.GetGame().LocalInfo;
			PING_STATE pING_STATE = PING_STATE.GOOD;
			if (localInfo != null)
			{
				float ping = 0f;
				pING_STATE = localInfo.GetPingPercent(ref ping);
			}
			if (pING_STATE >= PING_STATE.MIDDLE_LOWER)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("ARENA_LOW_NET"), UEGlobal.GetString("ARENA_3V3"), RegisterConfirm);
			}
			else
			{
				DoRegishter();
			}
		}
	}

	private void RegisterConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK && UEGlobal.GetArenaMan() != null && UEGlobal.GetArenaMan().CheckCanRegister(4301u))
		{
			DoRegishter();
		}
	}

	private void DoRegishter()
	{
		if (UEGlobal.GetArenaMan() != null)
		{
			UEGlobal.GetArenaMan().DoRegister(0u);
		}
	}

	private void ArenaCancelHandler()
	{
		if (UEGlobal.GetArenaMan() == null)
		{
			return;
		}
		if (UEGlobal.GetArenaMan().GetArenaState() == UETeamPlatformBaseMan.TeamPlatform_STATE.MatchOk || UEGlobal.GetArenaMan().GetArenaState() == UETeamPlatformBaseMan.TeamPlatform_STATE.Ready || UEGlobal.GetArenaMan().GetArenaState() == UETeamPlatformBaseMan.TeamPlatform_STATE.AllReady)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_MATCH_CANCEL_ERRO"));
		}
		else if (UEGlobal.GetArenaMan().GetArenaState() != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() != hostPlayer.CID)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_MATCH_ONLY_LEADER"));
			}
			else
			{
				UEGlobal.GetArenaMan().DoRegisterCancel(0u);
			}
		}
	}

	private void ArenaTicketHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgArena3V3Ticket>();
	}

	private void ResetHandler()
	{
		ARENA_CONFIG arenaConfig = UEDataUtil.GetArenaConfig();
		if (arenaConfig == null)
		{
			return;
		}
		DATA_TYPE dt;
		DUNGEON_TIMES_PRICE_CONFIG dUNGEON_TIMES_PRICE_CONFIG = UEGlobal.GetDataMan().GetData((uint)arenaConfig.cash_reset_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as DUNGEON_TIMES_PRICE_CONFIG;
		if (dUNGEON_TIMES_PRICE_CONFIG == null || UEGlobal.GetArenaMan() == null)
		{
			return;
		}
		if (UEGlobal.GetArenaMan().ResetTimes >= dUNGEON_TIMES_PRICE_CONFIG.price_conf.Length)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_RESETRECORD_NO_TIMES"));
			return;
		}
		int num = dUNGEON_TIMES_PRICE_CONFIG.price_conf[UEGlobal.GetArenaMan().ResetTimes];
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		long unbindcost = 0L;
		if (hostTreasure != null && hostTreasure.CheckCash(num, ref unbindcost, true, true))
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("ARENA_RESETRECORD_PRICE"), num), UEGlobal.GetString("AREAN_RESETRECORD_TITLE"), ResetConfirm, unbindcost, num - unbindcost);
		}
	}

	private void AwardHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgArena3V3Award>();
	}

	private void ResetConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.Arena3V3ResetRecord();
		}
	}

	private void RankHandler()
	{
		DlgRanksMain dlgRanksMain = UEGlobal.GetUIMan().OpenDialog<DlgRanksMain>();
		if (dlgRanksMain != null)
		{
			DlgRanksList dialog = UEGlobal.GetUIMan().GetDialog<DlgRanksList>();
			if (dialog != null)
			{
				dialog.SelectRank(DlgRanksList.RankType.ARENA3V3_RANK);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mTitleConfigs = null;
	}
}
