using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgMainMenu : DlgPanel
{
	public DlgButton _invertoryButton;

	public DlgButton _equipButton;

	public DlgButton _dungeonButton;

	public DlgButton _skillButton;

	public DlgButton _adventureButton;

	public DlgButton _activeButton;

	public DlgButton _dailyTaskButton;

	public DlgButton _minionButton;

	public DlgButton _mapButton;

	public DlgButton _welfareButton;

	public DlgButton ButtonLottery;

	public DlgButton ButtonSkin;

	public DlgButton ButtonLeague;

	public DlgButton ButtonPVP;

	public DlgButton ButtonRanks;

	public DlgButton ButtonAuction;

	public DlgButton ButtonExchange;

	public DlgButton ButtonTitle;

	public DlgButton ButtonRandom;

	public DlgButton ButtonAutoMatch;

	public GameObject RegistRandomFlag;

	public GameObject UnRegistRandomFlag;

	public UISlider _expProgress;

	public UILabel _expLabel;

	public UILabel _dailyTaskState;

	public GameObject TeamMatchFlag;

	public UILabel ServerTimeLabel;

	private UECounter mCntFreshInfo;

	private DateTime mServerTime;

	public override void OnInit()
	{
		base.OnInit();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.Reset();
		_invertoryButton.SetOnClickCallback(InvertoryButtonOnClick);
		_equipButton.SetOnClickCallback(EquipButtonOnClick);
		_dungeonButton.SetOnClickCallback(DungeonButtonOnClick);
		_skillButton.SetOnClickCallback(SkillButtonOnClick);
		_adventureButton.SetOnClickCallback(AdventureOnClick);
		_activeButton.SetOnClickCallback(ActiveOnClick);
		_minionButton.SetOnClickCallback(MinionOnClick);
		_mapButton.SetOnClickCallback(MapOnClick);
		ButtonLottery.SetOnClickCallback(ButtonLotteryClick);
		ButtonSkin.SetOnClickCallback(ButtonSkinClick);
		ButtonLeague.SetOnClickCallback(ButtonLeagueClick);
		ButtonPVP.SetOnClickCallback(ButtonPVPClick);
		ButtonRanks.SetOnClickCallback(ButtonRanksClick);
		if (ButtonAuction != null)
		{
			ButtonAuction.SetOnClickCallback(ButtonAuctionClick);
		}
		if (_dailyTaskButton != null)
		{
			_dailyTaskButton.SetOnClickCallback(DailyTaskOnClick);
		}
		if (_welfareButton != null)
		{
			_welfareButton.SetOnClickCallback(WelfareBtnOnClick);
		}
		if (ButtonExchange != null)
		{
			ButtonExchange.SetOnClickCallback(ExchangeBtnOnClick);
		}
		if (ButtonTitle != null)
		{
			ButtonTitle.SetOnClickCallback(ButtonTitleClick);
		}
		if (ButtonRandom != null)
		{
			ButtonRandom.SetOnClickCallback(ButtonRandomClick);
		}
		if (ButtonAutoMatch != null)
		{
			ButtonAutoMatch.SetOnClickCallback(ButtonAutoMatchClick);
		}
		RefreshDailyTaskState();
		if (UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestHostPlayerLeague();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		CheckShowTime();
		CheckTeamMatchFlag();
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
				DisplayExp();
				mCntFreshInfo.Reset();
				CheckShowTime();
			}
		}
	}

	private void CheckShowTime()
	{
		if (UEGlobal.GetGame() == null)
		{
			return;
		}
		if (!UEDistrictConf.IsShowTimeZonesDiff())
		{
			if (ServerTimeLabel != null)
			{
				ServerTimeLabel.text = string.Empty;
			}
			return;
		}
		DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
		if (servLocalTime.Year != mServerTime.Year || servLocalTime.Month != mServerTime.Month || servLocalTime.Day != mServerTime.Day || servLocalTime.Hour != mServerTime.Hour || servLocalTime.Minute != mServerTime.Minute)
		{
			mServerTime = servLocalTime;
			TimeSpan utcOffset = TimeZone.CurrentTimeZone.GetUtcOffset(DateTime.Now);
			int timeZonebias = UEGlobal.GetGame().TimeZonebias;
			int num = (int)utcOffset.TotalHours + timeZonebias / 60;
			if (ServerTimeLabel != null)
			{
				ServerTimeLabel.text = string.Format(UEGlobal.GetString("SERVER_TIME"), mServerTime.Month, mServerTime.Day, mServerTime.ToString("HH:mm"), num);
			}
		}
	}

	public void DisplayExp()
	{
		DlgExpProgress dlgExpProgress = UEGlobal.GetUIMan().OpenDialog<DlgExpProgress>();
		if (dlgExpProgress != null)
		{
			dlgExpProgress.Once = false;
			dlgExpProgress.ShowLabelInMain(false);
		}
	}

	private void InvertoryButtonOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgInventory>();
	}

	private void EquipButtonOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgEquipMain>();
	}

	private void DungeonButtonOnClick()
	{
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_INSTANCE"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_CAN_NOT_INSTANCE"));
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgDungeon>();
		}
	}

	private void SkillButtonOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgSkillMain>();
	}

	private void AdventureOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgAdventureMain>();
	}

	private void ActiveOnClick()
	{
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon == null || dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.APOCALYPSE_MAZE)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("APOCALYPSE_MAZE_CANNOT_OPENACTIVITY"));
				return;
			}
		}
		UEGlobal.GetUIMan().OpenDialog<DlgActivityMain>();
	}

	private void DailyTaskOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgTaskMain>();
	}

	private void WelfareBtnOnClick()
	{
		DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
		if (dlgChargeMain != null)
		{
			dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.WELFARE);
		}
	}

	private void ExchangeBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgExchangeMain>();
	}

	private void ExChangeHandler()
	{
	}

	private void MinionOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMinionMain>();
	}

	private void MapOnClick()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		if (curWorld != null && insanceConf != null)
		{
			InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(curWorld.InstanceID));
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.IsInHomeInstance())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_MAP_HOME"));
			}
			else if (UEPlayerUtil.IsHostInInstance())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_MAP"));
			}
			else
			{
				UEGlobal.GetUIMan().OpenDialog<DlgMap>();
			}
		}
	}

	private void ButtonLotteryClick()
	{
		UEC2SCmd.CmdQueryLuckyDrawData();
		DlgLottery dlgLottery = UEGlobal.GetUIMan().OpenDialog<DlgLottery>();
		if (dlgLottery != null)
		{
			dlgLottery.ShowLotteryType(DlgLottery.SHOW_LOTTERY_TYPE.LUCK);
		}
	}

	private void ButtonSkinClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgSkinMain>();
	}

	private void ButtonLeagueClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		if (UEGlobal.GetHostPlayer().GetLeague() == null)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgLeagueJoinOrCreate>();
			return;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null || hostLeague.GetDetail() == null)
		{
			UELogMan.LogError("league.GetDetail() == null");
			return;
		}
		LEAGUE_CASTES caste = hostLeague.GetDetail().GetCaste(UEGlobal.GetHostPlayerID());
		if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_RECRUIT) && hostLeague.GetDetail().GetLeagueApplyList().Count > 0 && ButtonLeague.GetRedPointType() == DlgButton.RedPointType.New && ButtonLeague.IsRedPointNodeShow())
		{
			DlgLeagueMain dlgLeagueMain = UEGlobal.GetUIMan().OpenDialog<DlgLeagueMain>();
			if (dlgLeagueMain != null)
			{
				dlgLeagueMain._gridViewTab.SelectCell(1);
				DlgLeagueMemberMain dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMemberMain>();
				if (dialog != null)
				{
					dialog._gridViewTab.SelectCell(1);
				}
			}
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgLeagueMain>();
			if (UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestHostPlayerLeague();
			}
		}
	}

	private void ButtonPVPClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgArenaMain>();
	}

	private void ButtonRanksClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgRanksMain>();
	}

	private void ButtonAuctionClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgAuctionMain>();
	}

	private void ButtonTitleClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgTitleMain>();
	}

	private void ButtonRandomClick()
	{
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_RANDOM"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_RANDOM"));
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgDungeonRandom>();
		}
	}

	private void ButtonAutoMatchClick()
	{
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_AUTOMATCH"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_AUTOMATCH"));
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgOneKeyAutoMatch>();
		}
	}

	public void RefreshDailyTaskState()
	{
		string result = string.Empty;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			hostTaskMan.GetDailyTaskCompleteResult(ref result);
		}
		if (_dailyTaskState != null)
		{
			_dailyTaskState.text = result;
		}
	}

	private void CheckTeamMatchFlag()
	{
		if (UEGlobal.GetTeamDungeonMan() == null)
		{
			return;
		}
		List<UETeamPlatformBaseMan.RegisterInfo> registerInfoList = UEGlobal.GetTeamDungeonMan().RegisterInfoList;
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < registerInfoList.Count; i++)
		{
			if (registerInfoList[i].state != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister)
			{
				if (registerInfoList[i].type == UETeamPlatformBaseMan.ClientPlatformType.RANDOM_INSTANCE)
				{
					flag2 = true;
				}
				if (registerInfoList[i].type == UETeamPlatformBaseMan.ClientPlatformType.TEAM_INSTANCE)
				{
					flag = true;
				}
				break;
			}
		}
		if (TeamMatchFlag != null)
		{
			TeamMatchFlag.SetActive(flag);
		}
		if (RegistRandomFlag != null)
		{
			RegistRandomFlag.SetActive(flag2);
		}
		if (UnRegistRandomFlag != null)
		{
			UnRegistRandomFlag.SetActive(!flag2);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		UEGlobal.GetUIMan().HideDialog<DlgExpProgress>();
	}
}
