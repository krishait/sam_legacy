using System.Collections.Generic;
using GNET;
using UEEngine;

public class UEGSCmdDungeon
{
	public static int On_GSCmd_INSTANCE_CREATE_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CInstanceCreateResult uEGSS2CInstanceCreateResult = gsCmd as UEGSS2CInstanceCreateResult;
		if (uEGSS2CInstanceCreateResult != null)
		{
			if (uEGSS2CInstanceCreateResult.result == 0)
			{
				DlgArenaMain dialog = UEGlobal.GetUIMan().GetDialog<DlgArenaMain>();
				if (dialog != null)
				{
					dialog.Close();
				}
			}
			else if (uEGSS2CInstanceCreateResult.result == 377)
			{
				long hostPlayerID = UEGlobal.GetHostPlayerID();
				string empty = string.Empty;
				empty = ((uEGSS2CInstanceCreateResult.who != hostPlayerID) ? string.Format(UEGlobal.GetString("DUNGEON_MEMBER_DAY_TIMES_LIMIT"), UEGlobal.GetPlayerName(uEGSS2CInstanceCreateResult.who, true)) : string.Format(UEGlobal.GetString("DUNGEON_SELF_DAY_TIMES_LIMIT")));
				UEGlobal.ShowNotify(empty);
			}
			else if (uEGSS2CInstanceCreateResult.result == 378)
			{
				long hostPlayerID2 = UEGlobal.GetHostPlayerID();
				string empty2 = string.Empty;
				empty2 = ((uEGSS2CInstanceCreateResult.who != hostPlayerID2) ? string.Format(UEGlobal.GetString("DUNGEON_MEMBER_WEEK_TIMES_LIMIT"), UEGlobal.GetPlayerName(uEGSS2CInstanceCreateResult.who, true)) : string.Format(UEGlobal.GetString("DUNGEON_SELF_WEEK_TIMES_LIMIT")));
				UEGlobal.ShowNotify(empty2);
			}
			else if (uEGSS2CInstanceCreateResult.result == 379)
			{
				UETeamDungeonMan teamDungeonMan = UEGlobal.GetTeamDungeonMan();
				if (teamDungeonMan != null)
				{
					teamDungeonMan.PremiseNotEnough(uEGSS2CInstanceCreateResult.tid, uEGSS2CInstanceCreateResult.who);
				}
			}
			else
			{
				UEGlobal.NotifyNetError((NET_ERROR)uEGSS2CInstanceCreateResult.result);
			}
		}
		return 0;
	}

	public static int On_GSCmd_INSTANCE_CREATE_ASK(UEGSCmd gsCmd)
	{
		UEGSS2CInstanceCreateAsk uEGSS2CInstanceCreateAsk = gsCmd as UEGSS2CInstanceCreateAsk;
		return 0;
	}

	public static int On_GSCmd_INSTANCE_CREATE_NOTIFY(UEGSCmd gsCmd)
	{
		UEGSS2CInstanceCreateNotify uEGSS2CInstanceCreateNotify = gsCmd as UEGSS2CInstanceCreateNotify;
		return 0;
	}

	public static int On_GSCmd_INSTANCE_ENTER_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CInstanceEnterResult uEGSS2CInstanceEnterResult = gsCmd as UEGSS2CInstanceEnterResult;
		return 0;
	}

	public static int On_GSCmd_INSTANCE_LEAVE_TIME_NOTIFY(UEGSCmd gsCmd)
	{
		UEGSS2CInstanceLeaveTimeNotify uEGSS2CInstanceLeaveTimeNotify = gsCmd as UEGSS2CInstanceLeaveTimeNotify;
		if (uEGSS2CInstanceLeaveTimeNotify.countdown_time <= 0 && UEGlobal.GetDungeon() != null)
		{
			if (uEGSS2CInstanceLeaveTimeNotify.reason == 4 || uEGSS2CInstanceLeaveTimeNotify.reason == 0 || uEGSS2CInstanceLeaveTimeNotify.reason == 1)
			{
				UEGrowthyMan.SendGrowthyPlayEndEvent(new UEPlayEndParam
				{
					ULV = UEGlobal.GetHostPlayerLevel().ToString(),
					PlayedStage = UEGlobal.GetDungeon().CurTemplID.ToString(),
					LTG = GROWTHY_PLAYEND_TAG.PLAYEND.ToString(),
					Mod = GROWTHY_PLAYEND_GMOD.EVENT
				});
			}
			UEGlobal.GetDungeon().EndDungeon();
		}
		return 0;
	}

	public static int On_GSCmd_INSTANCE_AWARD(UEGSCmd gsCmd)
	{
		UEGSS2CInstanceAward uEGSS2CInstanceAward = gsCmd as UEGSS2CInstanceAward;
		return 0;
	}

	public static int On_GSCmd_INSTANCE_ENTER_FIRSTTIME(UEGSCmd gsCmd)
	{
		UEGSS2CInstanceEnterFirstTime uEGSS2CInstanceEnterFirstTime = gsCmd as UEGSS2CInstanceEnterFirstTime;
		return 0;
	}

	public static int On_GSCmd_PLAYER_INSTANCE_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerInstanceInfo uEGSS2CPlayerInstanceInfo = gsCmd as UEGSS2CPlayerInstanceInfo;
		return 0;
	}

	public static int On_GSCmd_INSTANCE_GRADE(UEGSCmd gsCmd)
	{
		UERobot robot = UEGlobal.GetRobot();
		if (robot != null)
		{
			robot.SetRun(false);
		}
		UECamCtrlMan camCtrlMan = UEGlobal.GetGameRun().CamCtrlMan;
		if (camCtrlMan != null && camCtrlMan.GetCurCtrlAsAnim() != null)
		{
			return 2;
		}
		UEGSS2CInstanceGrade uEGSS2CInstanceGrade = gsCmd as UEGSS2CInstanceGrade;
		DATA_TYPE dt = DATA_TYPE.DT_INVALID;
		DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = ((UEGlobal.GetDataMan() == null) ? null : ((DYNAMIC_INSTANCE_CONFIG)UEGlobal.GetDataMan().GetData(uEGSS2CInstanceGrade.inst_id, ID_SPACE.ID_SPACE_CONFIG, out dt)));
		if (dYNAMIC_INSTANCE_CONFIG == null)
		{
			return 0;
		}
		bool flag = false;
		List<List<UIDataDungeon>> lstDungeons = UIDataUtil.GetLstDungeons();
		for (int i = 0; i < lstDungeons.Count; i++)
		{
			for (int j = 0; j < lstDungeons[i].Count; j++)
			{
				UIDataDungeon uIDataDungeon = lstDungeons[i][j];
				if (uIDataDungeon != null && (dYNAMIC_INSTANCE_CONFIG.id_instance == uIDataDungeon.sp_id || dYNAMIC_INSTANCE_CONFIG.id_instance == uIDataDungeon.mp_id))
				{
					flag = true;
				}
			}
		}
		DlgInstanceTime dialog = UEGlobal.GetUIMan().GetDialog<DlgInstanceTime>();
		UEGrowthyMan.SendSingleDungeonEvent(uEGSS2CInstanceGrade, dYNAMIC_INSTANCE_CONFIG);
		if (uEGSS2CInstanceGrade.grade == 0)
		{
			if (dialog != null)
			{
				dialog._passTween[2].StopAll();
				dialog._passTween[1].ResetTween(true);
				dialog._passTween[1].Play(true);
			}
			if (flag && UEGlobal.GetFightPowerMan() != null)
			{
				UEGlobal.GetFightPowerMan().setOpenType(UEFightPowerMan.OpenType.DUNGEON);
			}
			if (dYNAMIC_INSTANCE_CONFIG.type == 12)
			{
				DlgArenaResult dlgArenaResult = UEGlobal.GetUIMan().OpenDialog<DlgArenaResult>();
				if (dlgArenaResult != null)
				{
					dlgArenaResult.Init(false, UEDungeon.DUNGEON_TYPE.TOWER);
				}
			}
			else if (dYNAMIC_INSTANCE_CONFIG.type == 14)
			{
				UEHostApocalypseMaze apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
				if (apocalypseMazeMan != null)
				{
					apocalypseMazeMan.ShowMazeResult(false, (int)uEGSS2CInstanceGrade.inst_id);
				}
			}
			UELogMan.LogError("fail...");
		}
		else
		{
			UEPreCacheMan.PreCacheInGame(GAME_PRECACHE_DEFINE.DUNGEON_END_UI_EFFECT_ID);
			if (dialog != null)
			{
				dialog._passTween[0].ResetTween(true);
				dialog._passTween[0].Play(true);
				dialog.ShowResult();
			}
			if (dYNAMIC_INSTANCE_CONFIG != null && (dYNAMIC_INSTANCE_CONFIG.type == 0 || dYNAMIC_INSTANCE_CONFIG.type == 1) && dYNAMIC_INSTANCE_CONFIG.eva_entry[0].eva_param != 0 && dYNAMIC_INSTANCE_CONFIG.eva_entry[1].eva_param != 0)
			{
				if (uEGSS2CInstanceGrade.is_first_3star == 1)
				{
					if (uEGSS2CInstanceGrade.inst_id == 1011 || uEGSS2CInstanceGrade.inst_id == 4147)
					{
						SDKMan.GetInstance().SendTuneSDKEvent("clear_dungeon1");
					}
					else if (uEGSS2CInstanceGrade.inst_id == 805 || uEGSS2CInstanceGrade.inst_id == 4138)
					{
						SDKMan.GetInstance().SendTuneSDKEvent("clear_dungeon2");
					}
					else if (uEGSS2CInstanceGrade.inst_id == 63 || uEGSS2CInstanceGrade.inst_id == 4141)
					{
						SDKMan.GetInstance().SendTuneSDKEvent("clear_dungeon3");
					}
				}
				UEGlobal.GetUIMan().OpenDialog<DlgDungeonVictory>();
				DlgInstanceResult dlgInstanceResult = UEGlobal.GetUIMan().OpenDialog<DlgInstanceResult>();
				if (dlgInstanceResult != null)
				{
					dlgInstanceResult.SetInfo(uEGSS2CInstanceGrade);
				}
				if (uEGSS2CInstanceGrade.grade < 3 && flag && UEGlobal.GetFightPowerMan() != null)
				{
					UEGlobal.GetFightPowerMan().setOpenType(UEFightPowerMan.OpenType.DUNGEON);
				}
			}
			if (dYNAMIC_INSTANCE_CONFIG.type == 12 && uEGSS2CInstanceGrade.grade > 0)
			{
				UEDungeon dungeon = UEGlobal.GetDungeon();
				if (dungeon != null)
				{
					dungeon.SaveTowerHostRecord(uEGSS2CInstanceGrade.used_time, uEGSS2CInstanceGrade);
					dungeon.SetShowTowerResult();
				}
			}
			if (dYNAMIC_INSTANCE_CONFIG.type == 14 && uEGSS2CInstanceGrade.grade > 0)
			{
				UEHostApocalypseMaze apocalypseMazeMan2 = UEGlobal.GetApocalypseMazeMan();
				if (apocalypseMazeMan2 != null)
				{
					apocalypseMazeMan2.ShowMazeResult(true, (int)uEGSS2CInstanceGrade.inst_id);
				}
			}
			if (UEGlobal.GetDungeon() != null)
			{
				UEGlobal.GetDungeon().SetCounterInfo(true, uEGSS2CInstanceGrade.inst_id);
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_INSTANCE_GRADES_DATA(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerInstanceGradesData instanceStarMap = gsCmd as UEGSS2CPlayerInstanceGradesData;
		if (UEGlobal.GetDungeon() != null)
		{
			UEGlobal.GetDungeon().SetInstanceStarMap(instanceStarMap);
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_INSTANCE_TIMES_DATA(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerInstanceTimesData data = gsCmd as UEGSS2CPlayerInstanceTimesData;
		if (UEGlobal.GetDungeon() != null)
		{
			UEGlobal.GetDungeon().OnDataReceived(data);
		}
		return 0;
	}

	public static int On_GSCmd_INSTANCE_WIPEOUT_RE(UEGSCmd gsCmd)
	{
		UEGSS2CInstanceWipeoutRe uEGSS2CInstanceWipeoutRe = gsCmd as UEGSS2CInstanceWipeoutRe;
		DlgDungeon dialog = UEGlobal.GetUIMan().GetDialog<DlgDungeon>();
		if (dialog != null && dialog.gameObject.activeSelf)
		{
			DlgDungeonCell currentSelectCell = dialog.GetCurrentSelectCell();
			if (currentSelectCell != null)
			{
				currentSelectCell.ResultOfWipeout(uEGSS2CInstanceWipeoutRe);
			}
		}
		UEGrowthyMan.SendGrowthyPlayEndEvent(new UEPlayEndParam
		{
			PID = uEGSS2CInstanceWipeoutRe.wipeout_tid.ToString(),
			EXPR = (int)uEGSS2CInstanceWipeoutRe.result.battle_exp + (int)uEGSS2CInstanceWipeoutRe.result.evaluate_exp,
			GOLD = (int)uEGSS2CInstanceWipeoutRe.result.battle_money + (int)uEGSS2CInstanceWipeoutRe.result.evaluate_money,
			ULV = UEGlobal.GetHostPlayerLevel().ToString(),
			LTG = GROWTHY_PLAYEND_TAG.PLAYEND.ToString(),
			Mod = GROWTHY_PLAYEND_GMOD.DUNGEUN,
			PlayedStage = UEDungeon.DUNGEON_TYPE.SINGLE.ToString(),
			WinDtl = GROWTHY_PLAYEND_PWIN_DTL.MOPUP1,
			Win = GROWTHY_PLAYEND_PWIN.WIN
		});
		return 0;
	}

	public static int On_GSCmd_PVP_INSTANCE_AWARD(UEGSCmd gsCmd)
	{
		UEGSS2CPvpladderChallengeAward uEGSS2CPvpladderChallengeAward = gsCmd as UEGSS2CPvpladderChallengeAward;
		if (uEGSS2CPvpladderChallengeAward.iswin == 0 && UEGlobal.GetFightPowerMan() != null)
		{
			UEGlobal.GetFightPowerMan().setOpenType(UEFightPowerMan.OpenType.PKLOSEPVP);
		}
		UERobot robot = UEGlobal.GetRobot();
		if (robot != null)
		{
			robot.SetRun(false);
		}
		DlgArenaResult dlgArenaResult = UEGlobal.GetUIMan().OpenDialog<DlgArenaResult>();
		if (dlgArenaResult != null)
		{
			dlgArenaResult.Init(uEGSS2CPvpladderChallengeAward.iswin != 0);
		}
		if (uEGSS2CPvpladderChallengeAward.iswin != 0 && uEGSS2CPvpladderChallengeAward.last_high_rank > uEGSS2CPvpladderChallengeAward.defender_rank)
		{
			DlgArenaBestRanking dlgArenaBestRanking = UEGlobal.GetUIMan().OpenDialog<DlgArenaBestRanking>();
			if (dlgArenaBestRanking != null)
			{
				dlgArenaBestRanking.Init(uEGSS2CPvpladderChallengeAward.defender_rank, uEGSS2CPvpladderChallengeAward.bind_cash);
			}
		}
		UEGrowthyMan.SendChaosBattleDungeonEvent((uEGSS2CPvpladderChallengeAward.iswin != 0) ? GROWTHY_PLAYEND_PWIN.WIN : GROWTHY_PLAYEND_PWIN.LOSE, UEDungeon.DUNGEON_TYPE.PVP);
		return 0;
	}

	public static int On_GSCmd_INSTANCE_BATTLE_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CInstanceBattleInfo battleResultDPSInfo = gsCmd as UEGSS2CInstanceBattleInfo;
		if (UEGlobal.GetDungeon() != null)
		{
			UEGlobal.GetDungeon().SetBattleResultDPSInfo(battleResultDPSInfo);
		}
		return 0;
	}

	public static int On_GSCmd_Arena_Info(UEGSCmd gsCmd)
	{
		UEGSS2CArenaInfo uEGSS2CArenaInfo = gsCmd as UEGSS2CArenaInfo;
		UEArenaMan arenaMan = UEGlobal.GetArenaMan();
		if (arenaMan != null)
		{
			arenaMan.SetArenaStatus(uEGSS2CArenaInfo.status);
			arenaMan.TodayWinNum = uEGSS2CArenaInfo.day_win_times;
			arenaMan.TodayFailNum = uEGSS2CArenaInfo.day_total_times - uEGSS2CArenaInfo.day_win_times;
			arenaMan.WeekWinNum = uEGSS2CArenaInfo.week_win_times;
			arenaMan.WeekFailNum = uEGSS2CArenaInfo.week_total_times - uEGSS2CArenaInfo.week_win_times;
			arenaMan.ResetTimes = uEGSS2CArenaInfo.reset_times;
			DlgArena3V3 dialog = UEGlobal.GetUIMan().GetDialog<DlgArena3V3>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.UpdateArenaInfo();
			}
			UEGlobal.GetUIMan().CloseDialog<DlgArena3V3Ticket>();
		}
		return 0;
	}

	public static int On_GSCmd_ARENA_BATTLE_START(UEGSCmd gsCmd)
	{
		UEGSS2CArenaStart uEGSS2CArenaStart = gsCmd as UEGSS2CArenaStart;
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null)
		{
			DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(4301u);
			if (dungeonConfig != null)
			{
				dungeon.CountDownTime = (uint)(dungeonConfig.last_seconds + uEGSS2CArenaStart.count_down);
				dungeon.UsedTime = 0f;
			}
		}
		DlgArena3V3Start dlgArena3V3Start = UEGlobal.GetUIMan().GetDialog<DlgArena3V3Start>();
		if (dlgArena3V3Start == null)
		{
			dlgArena3V3Start = UEGlobal.GetUIMan().OpenDialog<DlgArena3V3Start>();
		}
		if (dlgArena3V3Start != null)
		{
			dlgArena3V3Start.UpdataInfo(uEGSS2CArenaStart.info, uEGSS2CArenaStart.count_down);
		}
		return 0;
	}

	public static int On_GSCmd_ARENA_BATTLE_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CArenaResult uEGSS2CArenaResult = gsCmd as UEGSS2CArenaResult;
		if (uEGSS2CArenaResult.win_faction == 0 && UEGlobal.GetFightPowerMan() != null)
		{
			UEGlobal.GetFightPowerMan().setOpenType(UEFightPowerMan.OpenType.PKLOSE3V3);
		}
		DlgArena3V3Result dlgArena3V3Result = UEGlobal.GetUIMan().OpenDialog<DlgArena3V3Result>();
		if (dlgArena3V3Result != null)
		{
			dlgArena3V3Result.Init(uEGSS2CArenaResult);
		}
		UEGrowthyMan.Send3V3DungeonEvent(uEGSS2CArenaResult);
		return 0;
	}

	public static int On_GSCmd_BATTLE_START(UEGSCmd gsCmd)
	{
		UEGSS2CBattleStart uEGSS2CBattleStart = gsCmd as UEGSS2CBattleStart;
		UEDungeon dungeon = UEGlobal.GetDungeon();
		DATA_TYPE dt;
		DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = UEGlobal.GetDataMan().GetData(dungeon.CurTemplID, ID_SPACE.ID_SPACE_CONFIG, out dt) as DYNAMIC_INSTANCE_CONFIG;
		if (dungeon != null && dYNAMIC_INSTANCE_CONFIG != null)
		{
			dungeon.CountDownTime = (uint)(dYNAMIC_INSTANCE_CONFIG.last_seconds + uEGSS2CBattleStart.count_down);
			dungeon.UsedTime = 0f;
		}
		DlgBattleStart dlgBattleStart = UEGlobal.GetUIMan().OpenDialog<DlgBattleStart>();
		if (dlgBattleStart != null)
		{
			dlgBattleStart.SetCutDownTime(uEGSS2CBattleStart.count_down);
		}
		return 0;
	}

	public static int On_GSCmd_BATTLE_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CBattleResult uEGSS2CBattleResult = gsCmd as UEGSS2CBattleResult;
		if (uEGSS2CBattleResult.win_faction == -1)
		{
			DlgBattleRank dlgBattleRank = UEGlobal.GetUIMan().OpenDialog<DlgBattleRank>();
			if (dlgBattleRank != null)
			{
				dlgBattleRank.RefreshInfo(uEGSS2CBattleResult);
			}
		}
		else
		{
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null)
			{
				dungeon.SetCounterInfo(true, dungeon.CurTemplID);
			}
			DlgBattleResult dlgBattleResult = UEGlobal.GetUIMan().OpenDialog<DlgBattleResult>();
			if (dlgBattleResult != null)
			{
				dlgBattleResult.Init(uEGSS2CBattleResult);
			}
		}
		UEGrowthyMan.SendBattleDungeonEvent(uEGSS2CBattleResult);
		return 0;
	}

	public static int On_GSCmd_BATTLE_BRIEF_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CBattleBriefInfo uEGSS2CBattleBriefInfo = gsCmd as UEGSS2CBattleBriefInfo;
		UEBattleMan battleMan = UEGlobal.GetBattleMan();
		if (battleMan != null)
		{
			battleMan.MyFaction = uEGSS2CBattleBriefInfo.myFaction;
			battleMan.Score = uEGSS2CBattleBriefInfo.score;
			battleMan.Mine_num = uEGSS2CBattleBriefInfo.mine_num;
			battleMan.Kill_npc_num = uEGSS2CBattleBriefInfo.kill_npc_num;
			battleMan.Kill_player_num = uEGSS2CBattleBriefInfo.kill_player_num;
			battleMan.Death_num = uEGSS2CBattleBriefInfo.death_num;
			for (int i = 0; i < uEGSS2CBattleBriefInfo.info.Length; i++)
			{
				if (uEGSS2CBattleBriefInfo.info[i].battle_faction == 0)
				{
					battleMan.AttackerScore = uEGSS2CBattleBriefInfo.info[i].scores;
					battleMan.AttackerKillPlayerNum = uEGSS2CBattleBriefInfo.info[i].kill_player_num;
				}
				else if (uEGSS2CBattleBriefInfo.info[i].battle_faction == 1)
				{
					battleMan.DefencerScore = uEGSS2CBattleBriefInfo.info[i].scores;
					battleMan.DefencerKillPlayerNum = uEGSS2CBattleBriefInfo.info[i].kill_player_num;
				}
			}
		}
		DlgBattleRecord dialog = UEGlobal.GetUIMan().GetDialog<DlgBattleRecord>();
		if (dialog != null)
		{
			dialog.UpdateInfo();
		}
		return 0;
	}

	public static int On_GSCmd_CHAOS_WAR_START(UEGSCmd gsCmd)
	{
		UEGSS2CChaosWarStart uEGSS2CChaosWarStart = gsCmd as UEGSS2CChaosWarStart;
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null)
		{
			DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(dungeon.CurTemplID);
			if (dungeonConfig != null)
			{
				dungeon.CountDownTime = (uint)(dungeonConfig.last_seconds + uEGSS2CChaosWarStart.count_down);
				dungeon.UsedTime = 0f;
			}
		}
		DlgBattleStart dlgBattleStart = UEGlobal.GetUIMan().OpenDialog<DlgBattleStart>();
		if (dlgBattleStart != null)
		{
			dlgBattleStart.SetCutDownTime(uEGSS2CChaosWarStart.count_down);
		}
		return 0;
	}

	public static int On_GSCmd_CHAOS_WAR_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CChaosWarResult uEGSS2CChaosWarResult = gsCmd as UEGSS2CChaosWarResult;
		UEChaorsWarMan chaorsWarMan = UEGlobal.GetChaorsWarMan();
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (chaorsWarMan != null && dungeon != null)
		{
			chaorsWarMan.SetTodayCommonAward(dungeon.CurTemplID, uEGSS2CChaosWarResult.item_remain_num1);
			chaorsWarMan.startResultDelay = true;
			chaorsWarMan.gsChaosWar = uEGSS2CChaosWarResult;
		}
		UEGrowthyMan.SendChaosBattleDungeonEvent(GROWTHY_PLAYEND_PWIN.DRAW, UEDungeon.DUNGEON_TYPE.CHAOS_WAR);
		return 0;
	}

	public static int On_GSCmd_CHAOS_WAR_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CChaosWarInfo uEGSS2CChaosWarInfo = gsCmd as UEGSS2CChaosWarInfo;
		if (UEGlobal.GetChaorsWarMan() != null)
		{
			UEGlobal.GetChaorsWarMan().AddInfo(uEGSS2CChaosWarInfo, uEGSS2CChaosWarInfo.victimInfo.roleId != UEGlobal.GetHostPlayerID());
		}
		return 0;
	}

	public static int On_GSCmd_ARENA_KILL_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CArenaKillInfo warInfo = gsCmd as UEGSS2CArenaKillInfo;
		if (UEGlobal.GetArenaMan() != null)
		{
			UEGlobal.GetArenaMan().AddInfo(warInfo, true);
		}
		return 0;
	}

	public static int On_GSCmd_BATTLE_KILL_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CBattleKillInfo uEGSS2CBattleKillInfo = gsCmd as UEGSS2CBattleKillInfo;
		if (UEGlobal.GetBattleMan() != null)
		{
			UEGlobal.GetChaorsWarMan().AddInfo(uEGSS2CBattleKillInfo, uEGSS2CBattleKillInfo.victimInfo.roleId != UEGlobal.GetHostPlayerID());
		}
		return 0;
	}

	public static int On_GSCmd_Camp_Battle_Prepare(UEGSCmd gsCmd)
	{
		UEGSS2CCampWarPrepare uEGSS2CCampWarPrepare = gsCmd as UEGSS2CCampWarPrepare;
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (UEGlobal.GetGame() != null && campBattleMan != null && campBattleMan.IsInCampBattleMap())
		{
			int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
			if (uEGSS2CCampWarPrepare.prepare_end_tm > servGMTTime)
			{
				DlgBattleStart dlgBattleStart = UEGlobal.GetUIMan().OpenDialog<DlgBattleStart>();
				if (dlgBattleStart != null)
				{
					dlgBattleStart.SetCutDownTime((int)uEGSS2CCampWarPrepare.prepare_end_tm - servGMTTime);
				}
			}
			DlgCampSituation dlgCampSituation = UEGlobal.GetUIMan().OpenDialog<DlgCampSituation>();
			if (dlgCampSituation != null)
			{
				dlgCampSituation.SetEndTime((int)uEGSS2CCampWarPrepare.war_end_tm);
			}
		}
		return 0;
	}

	public static int On_GsCmd_Camp_Battle_Progress(UEGSCmd gsCmd)
	{
		UEGSS2CCampWarProgress uEGSS2CCampWarProgress = gsCmd as UEGSS2CCampWarProgress;
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		DlgMapChild dialog = UEGlobal.GetUIMan().GetDialog<DlgMapChild>();
		List<UIDataCampBattleMapPoint> lstCampBattleMapPoint = UIDataUtil.GetLstCampBattleMapPoint();
		if (dialog != null && campBattleConfig != null && campBattleMan != null)
		{
			string empty = string.Empty;
			UECampBattleMan.CAMP_ENUM cAMP_ENUM = UECampBattleMan.CAMP_ENUM.NONE_CAMP;
			for (int i = 0; i < uEGSS2CCampWarProgress.towers.Length; i++)
			{
				if (i == 0)
				{
					cAMP_ENUM = UECampBattleMan.CAMP_ENUM.CAMP_A;
				}
				if (i == 1)
				{
					cAMP_ENUM = UECampBattleMan.CAMP_ENUM.CAMP_B;
				}
				for (int j = 0; j < uEGSS2CCampWarProgress.towers[i].Length; j++)
				{
					empty = campBattleMan.GetTowerIcon(cAMP_ENUM, uEGSS2CCampWarProgress.towers[i][j] == 1);
					if (lstCampBattleMapPoint == null)
					{
						continue;
					}
					int num = 0;
					if (cAMP_ENUM == UECampBattleMan.CAMP_ENUM.CAMP_A)
					{
						num = 1;
					}
					if (cAMP_ENUM == UECampBattleMan.CAMP_ENUM.CAMP_B)
					{
						num = 2;
					}
					for (int k = 0; k < lstCampBattleMapPoint.Count; k++)
					{
						if (lstCampBattleMapPoint[k].PointType == num && lstCampBattleMapPoint[k].Index == j + 1)
						{
							dialog.ReSetSpecailPoint(lstCampBattleMapPoint[k].id, empty, string.Empty);
						}
					}
				}
			}
			int num2 = 2;
			if (uEGSS2CCampWarProgress.strongpoints.Length >= num2)
			{
				int num3 = uEGSS2CCampWarProgress.strongpoints[0].Length;
				for (int l = 0; l < num3; l++)
				{
					cAMP_ENUM = UECampBattleMan.CAMP_ENUM.NONE_CAMP;
					if (uEGSS2CCampWarProgress.strongpoints[0][l] == 1)
					{
						cAMP_ENUM = UECampBattleMan.CAMP_ENUM.CAMP_A;
					}
					else if (uEGSS2CCampWarProgress.strongpoints[1][l] == 1)
					{
						cAMP_ENUM = UECampBattleMan.CAMP_ENUM.CAMP_B;
					}
					empty = campBattleMan.GetStrongPointIcon(cAMP_ENUM);
					if (lstCampBattleMapPoint == null)
					{
						continue;
					}
					for (int m = 0; m < lstCampBattleMapPoint.Count; m++)
					{
						if (lstCampBattleMapPoint[m].PointType == 3 && lstCampBattleMapPoint[m].Index == l + 1)
						{
							dialog.ReSetSpecailPoint(lstCampBattleMapPoint[m].id, empty, string.Empty);
						}
					}
				}
			}
		}
		return 0;
	}

	public static int On_GsCmd_Camp_Battle_PVP_Point(UEGSCmd gsCmd)
	{
		UEGSS2CCampWarPVPPoint uEGSS2CCampWarPVPPoint = gsCmd as UEGSS2CCampWarPVPPoint;
		DlgCampSituation dlgCampSituation = UEGlobal.GetUIMan().OpenDialog<DlgCampSituation>();
		if (dlgCampSituation != null)
		{
			dlgCampSituation.SetPvpPoint(uEGSS2CCampWarPVPPoint.CampAPoint, uEGSS2CCampWarPVPPoint.CampBPoint);
		}
		if (uEGSS2CCampWarPVPPoint.WinCamp >= 0)
		{
			UEGlobal.GetUIMan().CloseDialog<DlgCampSituation>();
			DlgCampResult dlgCampResult = UEGlobal.GetUIMan().OpenDialog<DlgCampResult>();
			if (dlgCampResult != null)
			{
				if (uEGSS2CCampWarPVPPoint.WinCamp == 0)
				{
					dlgCampResult.SetWinCamp(UECampBattleMan.CAMP_ENUM.CAMP_A);
				}
				else if (uEGSS2CCampWarPVPPoint.WinCamp == 1)
				{
					dlgCampResult.SetWinCamp(UECampBattleMan.CAMP_ENUM.CAMP_B);
				}
			}
			UEC2SDlv.GetLeagueActivityConfig(2u);
		}
		return 0;
	}

	public static int On_GsCmd_Camp_War_Info_Re(UEGSCmd gsCmd)
	{
		UEGSS2CCampWarCampInfoRe uEGSS2CCampWarCampInfoRe = gsCmd as UEGSS2CCampWarCampInfoRe;
		DlgCampSituation dlgCampSituation = UEGlobal.GetUIMan().OpenDialog<DlgCampSituation>();
		if (dlgCampSituation != null)
		{
			dlgCampSituation.SetCampScore(uEGSS2CCampWarCampInfoRe.campAScore, uEGSS2CCampWarCampInfoRe.campBScore);
		}
		return 0;
	}

	public static int On_GsCmd_Gain_Camp_Reward_Item_Re(UEGSCmd gsCmd)
	{
		UEGSS2CGainCampRewardItemRe uEGSS2CGainCampRewardItemRe = gsCmd as UEGSS2CGainCampRewardItemRe;
		if (uEGSS2CGainCampRewardItemRe.result != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CGainCampRewardItemRe.result));
			return 0;
		}
		DlgTheCamp dialog = UEGlobal.GetUIMan().GetDialog<DlgTheCamp>();
		if (dialog != null)
		{
			dialog.SetAwardState(uEGSS2CGainCampRewardItemRe.reward_level, UECampBattleMan.CAMP_PVE_AWARD_STATE.GETTEN);
		}
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (campBattleMan != null && campBattleMan.Pve_Award_State != null)
		{
			campBattleMan.Pve_Award_State[uEGSS2CGainCampRewardItemRe.reward_level - 1] = UECampBattleMan.CAMP_PVE_AWARD_STATE.GETTEN;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("CAMP_GET_PVE_LV_AWAED"));
		return 0;
	}

	public static int On_GSCmd_BloodArena_BuffInfo(UEGSCmd gsCmd)
	{
		UEGSS2CBloodArenaBuffChoose uEGSS2CBloodArenaBuffChoose = gsCmd as UEGSS2CBloodArenaBuffChoose;
		DlgVision3V3Death dialog = UIManager.Instance.GetDialog<DlgVision3V3Death>();
		if (dialog != null)
		{
			dialog.Close();
		}
		DlgVision3V3Result dialog2 = UIManager.Instance.GetDialog<DlgVision3V3Result>();
		if (dialog2 != null)
		{
			dialog2.Close();
		}
		DlgVision3V3Start dialog3 = UIManager.Instance.GetDialog<DlgVision3V3Start>();
		if (dialog3 != null)
		{
			dialog3.Close();
		}
		UEBloodArenaMan bloodArenaMan = UEGlobal.GetBloodArenaMan();
		if (bloodArenaMan != null)
		{
			bloodArenaMan.ClearAllInfo();
		}
		if (uEGSS2CBloodArenaBuffChoose == null)
		{
			return 0;
		}
		if (uEGSS2CBloodArenaBuffChoose.time_out > 20)
		{
			uint time = uEGSS2CBloodArenaBuffChoose.time_out - 20;
			uEGSS2CBloodArenaBuffChoose.time_out = 20u;
			DlgVision3V3Win dlgVision3V3Win = UIManager.Instance.OpenDialog<DlgVision3V3Win>();
			if (dlgVision3V3Win != null)
			{
				dlgVision3V3Win.SetInfo(uEGSS2CBloodArenaBuffChoose, time);
			}
		}
		else
		{
			DlgVision3V3Buff dlgVision3V3Buff = UIManager.Instance.OpenDialog<DlgVision3V3Buff>();
			if (dlgVision3V3Buff != null)
			{
				dlgVision3V3Buff.UpdateBuff(uEGSS2CBloodArenaBuffChoose);
			}
		}
		return 0;
	}

	public static int On_GSCmd_BloodArena_Start(UEGSCmd gsCmd)
	{
		UEGSS2CBloodArenaStart uEGSS2CBloodArenaStart = gsCmd as UEGSS2CBloodArenaStart;
		if (uEGSS2CBloodArenaStart == null)
		{
			return 0;
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null)
		{
			DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(9681u);
			if (dungeonConfig != null)
			{
				dungeon.CountDownTime = (uint)(dungeonConfig.last_seconds + uEGSS2CBloodArenaStart.count_down);
				dungeon.UsedTime = 0f;
			}
		}
		DlgVision3V3Start dlgVision3V3Start = UEGlobal.GetUIMan().OpenDialog<DlgVision3V3Start>();
		if (dlgVision3V3Start != null)
		{
			dlgVision3V3Start.UpdataInfo(uEGSS2CBloodArenaStart, uEGSS2CBloodArenaStart.count_down);
		}
		DlgVision3V3Death dialog = UIManager.Instance.GetDialog<DlgVision3V3Death>();
		if (dialog != null)
		{
			dialog.Close();
		}
		DlgVision3V3Buff dialog2 = UIManager.Instance.GetDialog<DlgVision3V3Buff>();
		if (dialog2 != null)
		{
			dialog2.Close();
		}
		DlgVision3V3Result dialog3 = UIManager.Instance.GetDialog<DlgVision3V3Result>();
		if (dialog3 != null)
		{
			dialog3.Close();
		}
		DlgMsgBox dialog4 = UIManager.Instance.GetDialog<DlgMsgBox>();
		if (dialog4 != null)
		{
			dialog4.Close();
		}
		return 0;
	}

	public static int On_GSCmd_BloodArena_Result(UEGSCmd gsCmd)
	{
		UEGSS2CBloodArenaResult uEGSS2CBloodArenaResult = gsCmd as UEGSS2CBloodArenaResult;
		if (uEGSS2CBloodArenaResult == null)
		{
			return 0;
		}
		BLOOD_ARENA_CONFIG bloodArenaConfig = UEBloodArenaMan.GetBloodArenaConfig();
		if (bloodArenaConfig == null)
		{
			return 0;
		}
		bool flag = bloodArenaConfig.section_num == uEGSS2CBloodArenaResult.pass;
		DlgVision3V3Result dlgVision3V3Result = UIManager.Instance.OpenDialog<DlgVision3V3Result>();
		if (dlgVision3V3Result != null)
		{
			dlgVision3V3Result.ShowResult(flag, uEGSS2CBloodArenaResult.pass);
		}
		DlgVision3V3Buff dialog = UIManager.Instance.GetDialog<DlgVision3V3Buff>();
		if (dialog != null)
		{
			dialog.Close();
		}
		DlgVision3V3Start dialog2 = UIManager.Instance.GetDialog<DlgVision3V3Start>();
		if (dialog2 != null)
		{
			dialog2.Close();
		}
		DlgVision3V3Death dialog3 = UIManager.Instance.GetDialog<DlgVision3V3Death>();
		if (dialog3 != null)
		{
			dialog3.Close();
		}
		UEGrowthyMan.SendChaosBattleDungeonEvent(flag ? GROWTHY_PLAYEND_PWIN.WIN : GROWTHY_PLAYEND_PWIN.LOSE, UEDungeon.DUNGEON_TYPE.BLOODARENA);
		return 0;
	}

	public static int On_GSCmd_BloodArena_BriefInfo(UEGSCmd gsCmd)
	{
		UEGSS2CBloodArenaBrief_info uEGSS2CBloodArenaBrief_info = gsCmd as UEGSS2CBloodArenaBrief_info;
		if (uEGSS2CBloodArenaBrief_info == null)
		{
			return 0;
		}
		return 0;
	}

	public static int On_GSCmd_BloodArena_BuffBuy(UEGSCmd gsCmd)
	{
		UEGSS2CBloodBuffBuy uEGSS2CBloodBuffBuy = gsCmd as UEGSS2CBloodBuffBuy;
		if (uEGSS2CBloodBuffBuy == null)
		{
			return 0;
		}
		DlgVision3V3Buff dialog = UIManager.Instance.GetDialog<DlgVision3V3Buff>();
		if (dialog != null)
		{
			dialog.BuffBuyRe(uEGSS2CBloodBuffBuy);
		}
		return 0;
	}

	public static int On_GsCmd_BloodArena_PassData(UEGSCmd gsCmd)
	{
		UEGSS2CBloodArenaPASSDATA uEGSS2CBloodArenaPASSDATA = gsCmd as UEGSS2CBloodArenaPASSDATA;
		if (uEGSS2CBloodArenaPASSDATA == null)
		{
			return 0;
		}
		UEBloodArenaMan.UpdatePassData(uEGSS2CBloodArenaPASSDATA);
		DlgVision3V3 dialog = UIManager.Instance.GetDialog<DlgVision3V3>();
		if (dialog != null)
		{
			dialog.UpdateSectoinInformation();
		}
		return 0;
	}

	public static int On_GSCmd_BloodArena_KillInfo(UEGSCmd gsCmd)
	{
		UEGSS2CBloodArenaKillInfo uEGSS2CBloodArenaKillInfo = gsCmd as UEGSS2CBloodArenaKillInfo;
		if (UEGlobal.GetBloodArenaMan() != null)
		{
			UEGlobal.GetBloodArenaMan().AddInfo(uEGSS2CBloodArenaKillInfo, true);
		}
		if (uEGSS2CBloodArenaKillInfo != null && uEGSS2CBloodArenaKillInfo.victimplayer.roleid == UEGlobal.GetHostPlayerID())
		{
			UIManager.Instance.OpenDialog<DlgVision3V3Death>();
		}
		return 0;
	}

	public static int On_GsCmd_BloodArena_PlayerNotLogin(UEGSCmd gsCmd)
	{
		UEGSS2CBloodPlayerNotLogin uEGSS2CBloodPlayerNotLogin = gsCmd as UEGSS2CBloodPlayerNotLogin;
		if (uEGSS2CBloodPlayerNotLogin == null)
		{
			return 0;
		}
		if (uEGSS2CBloodPlayerNotLogin.player_count == 0)
		{
			return 0;
		}
		string text = null;
		for (int i = 0; i < uEGSS2CBloodPlayerNotLogin.player_count; i++)
		{
			if (i == uEGSS2CBloodPlayerNotLogin.player_count - 1)
			{
				if (uEGSS2CBloodPlayerNotLogin.infos[i].name != null)
				{
					text += uEGSS2CBloodPlayerNotLogin.infos[i].name;
				}
			}
			else if (uEGSS2CBloodPlayerNotLogin.infos[i].name != null)
			{
				text += uEGSS2CBloodPlayerNotLogin.infos[i].name;
				text += UEGlobal.GetString("BLOOD_PLAYER_NOT_LOGIN1");
			}
		}
		if (text != null)
		{
			text += UEGlobal.GetString("BLOOD_PLAYER_NOT_LOGIN2");
			UEGlobal.ShowNotify(text);
		}
		return 0;
	}

	public static int On_GsCmd_Tower_Re(UEGSCmd gsCmd)
	{
		UEGSS2CTowerRe uEGSS2CTowerRe = gsCmd as UEGSS2CTowerRe;
		if (uEGSS2CTowerRe != null)
		{
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null)
			{
				dungeon.OnTowerInfoRe(uEGSS2CTowerRe);
			}
			DlgHundredTower dialog = UEGlobal.GetUIMan().GetDialog<DlgHundredTower>();
			if (dialog != null)
			{
				dialog.OnCmdTowerReCallBack();
			}
			DlgMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMain>();
			if (dialog2 != null)
			{
				dialog2.UpdateTowerExpAddDisPlay(true);
			}
		}
		return 0;
	}

	public static int On_GsCmd_TowerLayer_Re(UEGSCmd gsCmd)
	{
		UEGSS2CTowerLayerRe uEGSS2CTowerLayerRe = gsCmd as UEGSS2CTowerLayerRe;
		if (uEGSS2CTowerLayerRe != null)
		{
			DlgHundredTower dialog = UIManager.Instance.GetDialog<DlgHundredTower>();
			if (dialog != null)
			{
				dialog.OnDataRecieve(uEGSS2CTowerLayerRe);
			}
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.TOWER && UEPlayerUtil.IsHostInInstance())
			{
				dungeon.ShowTowerResult(uEGSS2CTowerLayerRe);
			}
		}
		return 0;
	}

	public static int On_GsCmd_Tower_Buy_Challenge_Re(UEGSCmd gsCmd)
	{
		UEGSS2CBuyTowerChallengeTimeRe uEGSS2CBuyTowerChallengeTimeRe = gsCmd as UEGSS2CBuyTowerChallengeTimeRe;
		if (uEGSS2CBuyTowerChallengeTimeRe != null)
		{
			if (uEGSS2CBuyTowerChallengeTimeRe.retcode == 0)
			{
				UEDungeon dungeon = UEGlobal.GetDungeon();
				if (dungeon != null)
				{
					dungeon.OnBuyTowerTicketRe(uEGSS2CBuyTowerChallengeTimeRe);
				}
				DlgHundredTower dialog = UIManager.Instance.GetDialog<DlgHundredTower>();
				if (dialog != null)
				{
					dialog.OnBuyTowerTicketRe(uEGSS2CBuyTowerChallengeTimeRe);
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CBuyTowerChallengeTimeRe.retcode));
			}
		}
		return 0;
	}

	public static int On_GsCmd_Instance_Item_Drop(UEGSCmd gsCmd)
	{
		UEGSS2CInstanceItemDrop uEGSS2CInstanceItemDrop = gsCmd as UEGSS2CInstanceItemDrop;
		if (uEGSS2CInstanceItemDrop != null)
		{
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null)
			{
				dungeon.OnDropItemInfo(uEGSS2CInstanceItemDrop);
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_TRANSFORM_START(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerTransformInstStart uEGSS2CPlayerTransformInstStart = gsCmd as UEGSS2CPlayerTransformInstStart;
		if (uEGSS2CPlayerTransformInstStart != null)
		{
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null)
			{
				DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(dungeon.CurTemplID);
				if (dungeonConfig != null)
				{
					dungeon.CountDownTime = (uint)(dungeonConfig.last_seconds + uEGSS2CPlayerTransformInstStart.count_down);
					dungeon.UsedTime = 0f;
				}
			}
			DlgBattleStart dlgBattleStart = UEGlobal.GetUIMan().OpenDialog<DlgBattleStart>();
			if (dlgBattleStart != null)
			{
				dlgBattleStart.SetCutDownTime(uEGSS2CPlayerTransformInstStart.count_down);
			}
			UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
			if (playerTransformMan != null)
			{
				playerTransformMan.OnInstStartCmd(uEGSS2CPlayerTransformInstStart);
			}
			DlgPlayerTransformRecord dialog = UEGlobal.GetUIMan().GetDialog<DlgPlayerTransformRecord>();
			if (dialog != null)
			{
				dialog.UpdateInfo();
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_TRANSFORM_KILL_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerTransformKillInfo uEGSS2CPlayerTransformKillInfo = gsCmd as UEGSS2CPlayerTransformKillInfo;
		UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
		if (playerTransformMan != null)
		{
			playerTransformMan.OnKillInfoCmd(uEGSS2CPlayerTransformKillInfo);
			playerTransformMan.AddInfo(uEGSS2CPlayerTransformKillInfo, true);
		}
		DlgPlayerTransformRecord dialog = UEGlobal.GetUIMan().GetDialog<DlgPlayerTransformRecord>();
		if (dialog != null)
		{
			dialog.UpdateInfo();
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_TRANSFORM_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerTransformInstResult cmd = gsCmd as UEGSS2CPlayerTransformInstResult;
		UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
		if (playerTransformMan != null)
		{
			playerTransformMan.OnResultCmd(cmd);
		}
		DlgPlayerTransformRecord dialog = UEGlobal.GetUIMan().GetDialog<DlgPlayerTransformRecord>();
		if (dialog != null)
		{
			dialog.UpdateInfo();
		}
		DlgBattleResult dlgBattleResult = UEGlobal.GetUIMan().OpenDialog<DlgBattleResult>();
		if (dlgBattleResult != null)
		{
			dlgBattleResult.InitPlayerTransform();
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_TRANSFORM_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerTransformInstInfo cmd = gsCmd as UEGSS2CPlayerTransformInstInfo;
		UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
		if (playerTransformMan != null)
		{
			playerTransformMan.OnSyncScoreCmd(cmd);
		}
		DlgPlayerTransformRecord dialog = UEGlobal.GetUIMan().GetDialog<DlgPlayerTransformRecord>();
		if (dialog != null)
		{
			dialog.UpdateInfo();
		}
		return 0;
	}

	public static int On_GSCmd_APOCALYPSE_DROP(UEGSCmd gsCmd)
	{
		UEGSS2CApocalypseMazeDrop cmd = gsCmd as UEGSS2CApocalypseMazeDrop;
		UEHostApocalypseMaze apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
		if (apocalypseMazeMan != null)
		{
			apocalypseMazeMan.OnGsCmdApocalypseMazeDropItemRe(cmd);
		}
		return 0;
	}

	public static int On_GSCmd_APOCALYPSE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CApocalypseMazeRe cmd = gsCmd as UEGSS2CApocalypseMazeRe;
		UEHostApocalypseMaze apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
		if (apocalypseMazeMan != null)
		{
			apocalypseMazeMan.OnGsCmdApocalypseMazeOpRe(cmd);
		}
		return 0;
	}

	public static int On_GSCmd_APOCALYPSE_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CApocalypseMazeInfo cmd = gsCmd as UEGSS2CApocalypseMazeInfo;
		UEHostApocalypseMaze apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
		if (apocalypseMazeMan != null)
		{
			apocalypseMazeMan.OnGsCmdApocalypseMazeInfo(cmd);
		}
		return 0;
	}

	public static void RegistGSCmdDungeon(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(100, On_GSCmd_INSTANCE_CREATE_RESULT);
			handler.RegisterCmdHandler(101, On_GSCmd_INSTANCE_CREATE_ASK);
			handler.RegisterCmdHandler(102, On_GSCmd_INSTANCE_CREATE_NOTIFY);
			handler.RegisterCmdHandler(103, On_GSCmd_INSTANCE_ENTER_RESULT);
			handler.RegisterCmdHandler(104, On_GSCmd_INSTANCE_LEAVE_TIME_NOTIFY);
			handler.RegisterCmdHandler(105, On_GSCmd_INSTANCE_AWARD);
			handler.RegisterCmdHandler(106, On_GSCmd_INSTANCE_ENTER_FIRSTTIME);
			handler.RegisterCmdHandler(107, On_GSCmd_PLAYER_INSTANCE_INFO);
			handler.RegisterCmdHandler(108, On_GSCmd_INSTANCE_GRADE);
			handler.RegisterCmdHandler(109, On_GSCmd_PLAYER_INSTANCE_GRADES_DATA);
			handler.RegisterCmdHandler(110, On_GSCmd_PLAYER_INSTANCE_TIMES_DATA);
			handler.RegisterCmdHandler(111, On_GSCmd_INSTANCE_WIPEOUT_RE);
			handler.RegisterCmdHandler(241, On_GSCmd_PVP_INSTANCE_AWARD);
			handler.RegisterCmdHandler(166, On_GSCmd_INSTANCE_BATTLE_INFO);
			handler.RegisterCmdHandler(162, On_GSCmd_Arena_Info);
			handler.RegisterCmdHandler(155, On_GSCmd_ARENA_BATTLE_START);
			handler.RegisterCmdHandler(156, On_GSCmd_ARENA_BATTLE_RESULT);
			handler.RegisterCmdHandler(175, On_GSCmd_BATTLE_START);
			handler.RegisterCmdHandler(176, On_GSCmd_BATTLE_RESULT);
			handler.RegisterCmdHandler(174, On_GSCmd_BATTLE_BRIEF_INFO);
			handler.RegisterCmdHandler(180, On_GSCmd_CHAOS_WAR_START);
			handler.RegisterCmdHandler(181, On_GSCmd_CHAOS_WAR_RESULT);
			handler.RegisterCmdHandler(184, On_GSCmd_CHAOS_WAR_INFO);
			handler.RegisterCmdHandler(189, On_GSCmd_ARENA_KILL_INFO);
			handler.RegisterCmdHandler(190, On_GSCmd_BATTLE_KILL_INFO);
			handler.RegisterCmdHandler(271, On_GSCmd_Camp_Battle_Prepare);
			handler.RegisterCmdHandler(272, On_GsCmd_Camp_Battle_Progress);
			handler.RegisterCmdHandler(273, On_GsCmd_Camp_Battle_PVP_Point);
			handler.RegisterCmdHandler(331, On_GsCmd_Camp_War_Info_Re);
			handler.RegisterCmdHandler(285, On_GsCmd_Gain_Camp_Reward_Item_Re);
			handler.RegisterCmdHandler(290, On_GSCmd_BloodArena_BuffInfo);
			handler.RegisterCmdHandler(288, On_GSCmd_BloodArena_Start);
			handler.RegisterCmdHandler(289, On_GSCmd_BloodArena_Result);
			handler.RegisterCmdHandler(286, On_GSCmd_BloodArena_KillInfo);
			handler.RegisterCmdHandler(301, On_GsCmd_BloodArena_PassData);
			handler.RegisterCmdHandler(302, On_GsCmd_BloodArena_PlayerNotLogin);
			handler.RegisterCmdHandler(287, On_GSCmd_BloodArena_BriefInfo);
			handler.RegisterCmdHandler(293, On_GSCmd_BloodArena_BuffBuy);
			handler.RegisterCmdHandler(333, On_GsCmd_Tower_Re);
			handler.RegisterCmdHandler(334, On_GsCmd_TowerLayer_Re);
			handler.RegisterCmdHandler(349, On_GsCmd_Tower_Buy_Challenge_Re);
			handler.RegisterCmdHandler(350, On_GsCmd_Instance_Item_Drop);
			handler.RegisterCmdHandler(354, On_GSCmd_PLAYER_TRANSFORM_INFO);
			handler.RegisterCmdHandler(355, On_GSCmd_PLAYER_TRANSFORM_KILL_INFO);
			handler.RegisterCmdHandler(353, On_GSCmd_PLAYER_TRANSFORM_RESULT);
			handler.RegisterCmdHandler(352, On_GSCmd_PLAYER_TRANSFORM_START);
			handler.RegisterCmdHandler(379, On_GSCmd_APOCALYPSE_DROP);
			handler.RegisterCmdHandler(378, On_GSCmd_APOCALYPSE_RE);
			handler.RegisterCmdHandler(377, On_GSCmd_APOCALYPSE_INFO);
		}
	}
}
