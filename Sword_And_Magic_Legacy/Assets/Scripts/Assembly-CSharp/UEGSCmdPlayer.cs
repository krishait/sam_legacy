using System;
using System.Collections.Generic;
using UEEngine;
using UEPlayerDef;

public class UEGSCmdPlayer
{
	public static int On_GSCmd_PLAYER_DIED(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerDied uEGSS2CPlayerDied = gsCmd as UEGSS2CPlayerDied;
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(uEGSS2CPlayerDied.idPlayer);
		if (elsePlayer != null)
		{
			elsePlayer.Killed(uEGSS2CPlayerDied.idKiller);
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_REVIVE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerRevive uEGSS2CPlayerRevive = gsCmd as UEGSS2CPlayerRevive;
		if (uEGSS2CPlayerRevive.idPlayer == UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				EffectParam effectParam = new EffectParam();
				effectParam.Name = "Effect&Program&Prefabs&CHUANSONG00&CHUANSONG_LiKai00";
				effectParam.CanRelease = true;
				UEGlobal.AddEntityEffect(hostPlayer.GetActiveEntity(), effectParam);
				if ((!UEGlobal.IsServerCentral() || UEGlobal.GetDungeon() == null || (UEGlobal.GetDungeon().GetDungeonType() != UEDungeon.DUNGEON_TYPE.BATTLE && UEGlobal.GetDungeon().GetDungeonType() != UEDungeon.DUNGEON_TYPE.CHAOS_WAR)) && UEGlobal.GetFightPowerMan() != null)
				{
					UEGlobal.GetFightPowerMan().setOpenType(UEFightPowerMan.OpenType.REVIVE, uEGSS2CPlayerRevive.sReviveType);
				}
				hostPlayer.Revive(uEGSS2CPlayerRevive);
				DlgRevive dialog = UEGlobal.GetUIMan().GetDialog<DlgRevive>();
				if (dialog != null && dialog.IsShow())
				{
					dialog.Close();
				}
			}
		}
		else if (UENetDef.IsPlayerID(uEGSS2CPlayerRevive.idPlayer))
		{
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(uEGSS2CPlayerRevive.idPlayer);
			if (elsePlayer != null)
			{
				elsePlayer.Revive(uEGSS2CPlayerRevive);
			}
		}
		return 0;
	}

	public static int On_GSCmd_LEVEL_UP(UEGSCmd gsCmd)
	{
		UEGSS2CLevelUp uEGSS2CLevelUp = gsCmd as UEGSS2CLevelUp;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (uEGSS2CLevelUp.idPlayer == hostPlayer.CID)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan != null && !hostTaskMan.canRefreshTaskUI)
			{
				return 2;
			}
			EffectParam effectParam = new EffectParam();
			effectParam.Name = "Effect&CommonEffect&BUFF&Prefabs&PLAY_ShengJi";
			effectParam.CanRelease = true;
			UEGlobal.AddEntityEffect(hostPlayer.GetActiveEntity(), effectParam);
			if (UEGlobal.GetRedPointMan() != null && UEGlobal.GetActivityMan() != null)
			{
				UEGlobal.GetActivityMan().SetNewActivityRedPoint(UEGlobal.GetActivityMan().GetNewOpen(hostPlayer.Level, uEGSS2CLevelUp.LV, ACTIVITY_PARENT_TYPE.NORMAL));
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Activity, (UEGlobal.GetActivityMan().RedPointActivity.Count > 0) ? true : false);
				UEGlobal.GetActivityMan().SetNewPVPActivityRedPoint(UEGlobal.GetActivityMan().GetNewOpen(hostPlayer.Level, uEGSS2CLevelUp.LV, ACTIVITY_PARENT_TYPE.PVP));
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.PVPActivity, (UEGlobal.GetActivityMan().RedPointPVPActivity.Count > 0) ? true : false);
			}
			bool flag = true;
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].battle_limit))
			{
				flag = false;
			}
			bool flag2 = true;
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].ChaosWar_limit))
			{
				flag2 = false;
			}
			bool flag3 = true;
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].horcrux_limit))
			{
				flag3 = false;
			}
			hostPlayer.Level = uEGSS2CLevelUp.LV;
			if (UEGlobal.GetTipTweenMan() != null)
			{
				UEGlobal.GetTipTweenMan().AddTween(UETipTweenMan.TipTweenType.LvlUp);
			}
			if (UEGlobal.GetRedPointMan() != null && !flag && lstRedPointLevel != null && lstRedPointLevel.Count > 0 && !UEGlobal.IsLimited(lstRedPointLevel[0].battle_limit))
			{
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Battle, true);
			}
			if (UEGlobal.GetRedPointMan() != null && !flag2 && lstRedPointLevel != null && lstRedPointLevel.Count > 0 && !UEGlobal.IsLimited(lstRedPointLevel[0].ChaosWar_limit))
			{
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.ChaosWar, true);
			}
			if (UEGlobal.GetRedPointMan() != null && !flag3 && lstRedPointLevel != null && lstRedPointLevel.Count > 0 && !UEGlobal.IsLimited(lstRedPointLevel[0].horcrux_limit))
			{
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Horcrux, true);
			}
			UESkillRuneMan skillRuneMan = UEGlobal.GetSkillRuneMan();
			if (skillRuneMan != null)
			{
				skillRuneMan.UnlockSkills();
			}
			UIUnlockMan.GetInstance().CheckLock();
			if (UEGlobal.GetHelpMan() != null)
			{
				UEGlobal.GetHelpMan().OnHelpEvent(0, uEGSS2CLevelUp.LV);
			}
			UEFightPowerMan fightPowerMan = UEGlobal.GetFightPowerMan();
			if (fightPowerMan != null)
			{
				fightPowerMan.SetCoolDownFightPower();
			}
			UEGameRun gameRun = UEGlobal.GetGameRun();
			if (UEGlobal.IsUseChannelSDK() && gameRun != null)
			{
				SDKMan.GetInstance().LoginRoleInfo(RoleInfoSendType.INFO_CHANGE, gameRun.SelRoleInfo.id, UEDataUtil.UnmarshalString(gameRun.SelRoleInfo.name), Convert.ToByte(hostPlayer.Level), gameRun.SelRoleInfo.league_id, string.Empty, UETimeUtil.GetServerTimeStr());
			}
			UEGrowthyMan.SendGrowthyItemEvent(new UEItemParam
			{
				TAG = GROWTHY_ITEM_TAG.CHANGE,
				CAT = GROWTHY_ITEM_ICAT.CHARACTER,
				RSLT = GROWTHY_ITEM_RSLT.SUCCESS,
				RSN = GROWTHY_ITEM_RSN.G_MISSION_QUEST_REWARD,
				ITEM_ID = string.Empty,
				ITEM_NM = "UPGRADE",
				ILV = string.Empty,
				ILV_S = string.Empty,
				ITEM_C = 1,
				STR2 = hostPlayer.Level.ToString()
			});
			UEGrowthyMan.SendUserCharInfo(GROWTHY_USERCHAR_STAT.OWN);
			switch (uEGSS2CLevelUp.LV)
			{
			case 10:
				SDKMan.GetInstance().SendTuneSDKEvent("user_level10");
				break;
			case 25:
				SDKMan.GetInstance().SendTuneSDKEvent("user_level25");
				break;
			case 30:
				SDKMan.GetInstance().SendTuneSDKEvent("user_level30");
				break;
			case 40:
				SDKMan.GetInstance().SendTuneSDKEvent("user_level40");
				break;
			case 45:
				SDKMan.GetInstance().SendTuneSDKEvent("user_level45");
				break;
			case 50:
				SDKMan.GetInstance().SendTuneSDKEvent("user_level50");
				break;
			}
			if (UEDistrictConf.IsIntegerGrade(hostPlayer.Level))
			{
				string text = "LevelUp" + hostPlayer.Level;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(text, hostPlayer.Level.ToString());
				string value = UEGlobal.GetSession().curSever.ServerClusterId.ToString();
				string value2 = UEGlobal.GetSession().CharacterID.ToString();
				string uid = SDKMan.GetInstance().uid;
				dictionary.Add("af_server", value);
				dictionary.Add("af_account", uid);
				dictionary.Add("af_char", value2);
				SDKMan.GetInstance().AnalyticsTask(text, dictionary);
			}
			UEPreviewPush previewPush = UEGlobal.GetPreviewPush();
			if (previewPush != null)
			{
				previewPush.TriggerPush(UEPreviewPush.TRIGGER_TYPE.TRIGGER_UPGRADE);
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_CURE_START(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerCureStart uEGSS2CPlayerCureStart = gsCmd as UEGSS2CPlayerCureStart;
		long idDoctor = uEGSS2CPlayerCureStart.idDoctor;
		long idDyingPlayer = uEGSS2CPlayerCureStart.idDyingPlayer;
		uint time = (uint)(uEGSS2CPlayerCureStart.use_time_in_sec * 1000);
		UEPlayer uEPlayer = null;
		UEPlayer uEPlayer2 = null;
		uEPlayer = UEGlobal.GetPlayer(idDyingPlayer);
		if (uEPlayer != null)
		{
			uEPlayer.SetBeingCured(idDoctor, time);
		}
		uEPlayer2 = UEGlobal.GetPlayer(idDoctor);
		if (uEPlayer2 != null)
		{
			uEPlayer2.SetCuringDying(idDyingPlayer, time);
		}
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		if (hostPlayerID == uEGSS2CPlayerCureStart.idDoctor || hostPlayerID == uEGSS2CPlayerCureStart.idDyingPlayer)
		{
			UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
			if (progerssMan != null)
			{
				progerssMan.Show(UEProgressMan.DlgProgressType.Operateing, 0f, uEGSS2CPlayerCureStart.use_time_in_sec, UEGlobal.GetString("PROGRESS_CURE"));
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_CURE_STOP(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerCureStop uEGSS2CPlayerCureStop = gsCmd as UEGSS2CPlayerCureStop;
		long idDoctor = uEGSS2CPlayerCureStop.idDoctor;
		long idDyingPlayer = uEGSS2CPlayerCureStop.idDyingPlayer;
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		if (hostPlayerID == uEGSS2CPlayerCureStop.idDoctor || hostPlayerID == uEGSS2CPlayerCureStop.idDyingPlayer)
		{
			UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
			if (progerssMan != null)
			{
				progerssMan.Hide(UEProgressMan.DlgProgressType.Operateing);
			}
		}
		UENetDef.CURE_STOP_REASON reason = (UENetDef.CURE_STOP_REASON)uEGSS2CPlayerCureStop.reason;
		UEPlayer uEPlayer = null;
		UEPlayer uEPlayer2 = null;
		uEPlayer = UEGlobal.GetPlayer(idDyingPlayer);
		if (idDoctor > 0)
		{
			uEPlayer2 = UEGlobal.GetPlayer(idDoctor);
		}
		else if (uEPlayer != null)
		{
			uEPlayer2 = UEGlobal.GetPlayer(uEPlayer.CureParam.idDoctorPlayer);
		}
		if (uEPlayer2 != null)
		{
			uEPlayer2.StopCuringDying();
		}
		if (reason == UENetDef.CURE_STOP_REASON.NORMAL)
		{
			if (uEPlayer != null)
			{
				uEPlayer.StopBeingCured();
				if (uEPlayer.IsHostPlayer())
				{
					UEHostPlayer uEHostPlayer = uEPlayer as UEHostPlayer;
					if (uEHostPlayer != null && uEHostPlayer.FSM != null)
					{
						uEHostPlayer.FSM.OnDyingStateChanged();
					}
				}
				else
				{
					UEElsePlayer uEElsePlayer = uEPlayer as UEElsePlayer;
					if (uEElsePlayer != null && uEElsePlayer.FSM != null)
					{
						uEElsePlayer.FSM.OnDyingStateChanged();
					}
				}
			}
		}
		else if (uEPlayer != null && idDoctor == uEPlayer.CureParam.idDoctorPlayer)
		{
			uEPlayer.CureParam.isBeingCured = false;
			uEPlayer.CureParam.idDoctorPlayer = -1L;
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_ENTER_SPEC_STATE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerEnterSpecState uEGSS2CPlayerEnterSpecState = gsCmd as UEGSS2CPlayerEnterSpecState;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerEnterSpecState.playerId);
		if (player != null)
		{
			switch ((UENetDef.SPEC_STATE)uEGSS2CPlayerEnterSpecState.state)
			{
			case UENetDef.SPEC_STATE.DYING:
				player.States |= 4294967296uL;
				if (player.IsHostPlayer())
				{
					UEHostPlayer uEHostPlayer = player as UEHostPlayer;
					if (uEHostPlayer != null && uEHostPlayer.FSM != null)
					{
						uEHostPlayer.FSM.OnDyingStateChanged();
					}
					DlgInstanceTime dialog = UEGlobal.GetUIMan().GetDialog<DlgInstanceTime>();
					if (dialog != null)
					{
						dialog.DyingTimeInc();
					}
				}
				else
				{
					UEElsePlayer uEElsePlayer2 = player as UEElsePlayer;
					if (uEElsePlayer2 != null && uEElsePlayer2.FSM != null)
					{
						uEElsePlayer2.FSM.OnDyingStateChanged();
					}
				}
				break;
			case UENetDef.SPEC_STATE.FLOATING:
				player.States |= 8589934592uL;
				if (player.IsHostPlayer())
				{
					UEHostPlayer uEHostPlayer2 = player as UEHostPlayer;
					if (uEHostPlayer2 != null && uEHostPlayer2.FSM != null)
					{
						uEHostPlayer2.FSM.OnFloatingStateChanged();
					}
				}
				else
				{
					UEElsePlayer uEElsePlayer3 = player as UEElsePlayer;
					if (uEElsePlayer3 != null && uEElsePlayer3.FSM != null)
					{
						uEElsePlayer3.FSM.OnFloatingStateChanged();
					}
				}
				break;
			case UENetDef.SPEC_STATE.LEAGUE_WAR:
				player.States |= 8388608uL;
				break;
			case UENetDef.SPEC_STATE.DART:
				player.States |= 16384uL;
				player.SetFollowing((uint)uEGSS2CPlayerEnterSpecState.param);
				break;
			case UENetDef.SPEC_STATE.COMBAT:
			{
				if (!player.IsElsePlayer() || player.CntOutOfFighting == null)
				{
					break;
				}
				UEElsePlayer uEElsePlayer = player as UEElsePlayer;
				if (uEElsePlayer == null)
				{
					break;
				}
				uEElsePlayer.CntOutOfFighting.Reset();
				uEElsePlayer.CntOutOfFighting.pause = true;
				if (!uEElsePlayer.Fighting)
				{
					uEElsePlayer.Fighting = true;
					if (uEElsePlayer.FSM != null)
					{
						uEElsePlayer.FSM.OnFighingStateChanged();
					}
				}
				break;
			}
			case UENetDef.SPEC_STATE.LEAGUE_WAR_SCORE:
				player.States |= 1152921504606846976uL;
				break;
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_LEAVE_SPEC_STATE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerLeaveSpecState uEGSS2CPlayerLeaveSpecState = gsCmd as UEGSS2CPlayerLeaveSpecState;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerLeaveSpecState.playerId);
		if (player != null)
		{
			switch ((UENetDef.SPEC_STATE)uEGSS2CPlayerLeaveSpecState.state)
			{
			case UENetDef.SPEC_STATE.DYING:
				player.StopBeingCured();
				player.States &= 18446744069414584319uL;
				if (player.IsHostPlayer())
				{
					UEHostPlayer uEHostPlayer2 = player as UEHostPlayer;
					if (uEHostPlayer2 != null && uEHostPlayer2.FSM != null)
					{
						uEHostPlayer2.FSM.OnDyingStateChanged();
					}
				}
				else
				{
					UEElsePlayer uEElsePlayer2 = player as UEElsePlayer;
					if (uEElsePlayer2 != null && uEElsePlayer2.FSM != null)
					{
						uEElsePlayer2.FSM.OnDyingStateChanged();
					}
				}
				break;
			case UENetDef.SPEC_STATE.FLOATING:
				player.States &= 18446744065119617023uL;
				if (player.IsHostPlayer())
				{
					UEHostPlayer uEHostPlayer = player as UEHostPlayer;
					if (uEHostPlayer != null && uEHostPlayer.FSM != null)
					{
						uEHostPlayer.FSM.OnFloatingStateChanged();
					}
				}
				else
				{
					UEElsePlayer uEElsePlayer = player as UEElsePlayer;
					if (uEElsePlayer != null && uEElsePlayer.FSM != null)
					{
						uEElsePlayer.FSM.OnFloatingStateChanged();
					}
				}
				break;
			case UENetDef.SPEC_STATE.LEAGUE_WAR:
				player.States &= 18446744073701163007uL;
				break;
			case UENetDef.SPEC_STATE.DART:
				player.States &= 18446744073709535231uL;
				player.SetFollowing(0u);
				break;
			case UENetDef.SPEC_STATE.COMBAT:
				if (player.IsElsePlayer() && player.CntOutOfFighting != null)
				{
					player.CntOutOfFighting.Reset();
					player.CntOutOfFighting.pause = false;
				}
				break;
			case UENetDef.SPEC_STATE.LEAGUE_WAR_SCORE:
				player.States &= 17293822569102704639uL;
				break;
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_GATHER_OP_START(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerGatherOpStart uEGSS2CPlayerGatherOpStart = gsCmd as UEGSS2CPlayerGatherOpStart;
		UEMatter matter = UEGlobal.GetMatter(uEGSS2CPlayerGatherOpStart.mid);
		if (matter != null)
		{
			UEMatterMine uEMatterMine = (UEMatterMine)matter;
			if (uEMatterMine != null)
			{
				MINE_CONFIG mineConf = uEMatterMine.MineConf;
				UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerGatherOpStart.pid);
				if (player != null)
				{
					player.StartGatherOperation(uEGSS2CPlayerGatherOpStart.mid, 2000u, mineConf.player_action);
					if (player.CID == UEGlobal.GetHostPlayerID())
					{
						string textByID = UEGlobal.GetDataMan().GetTextByID(mineConf.progress_text_id);
						UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
						if (progerssMan != null)
						{
							if (string.IsNullOrEmpty(textByID))
							{
								progerssMan.Show(UEProgressMan.DlgProgressType.Gather, 0f, (int)uEGSS2CPlayerGatherOpStart.use_time_in_sec);
							}
							else
							{
								progerssMan.Show(UEProgressMan.DlgProgressType.Gather, 0f, (int)uEGSS2CPlayerGatherOpStart.use_time_in_sec, textByID);
							}
						}
					}
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_GATHER_OP_STOP(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerGatherOpStop uEGSS2CPlayerGatherOpStop = gsCmd as UEGSS2CPlayerGatherOpStop;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerGatherOpStop.pid);
		if (player != null)
		{
			player.StopGatherOperation();
			if (player.CID == UEGlobal.GetHostPlayerID())
			{
				UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
				if (progerssMan != null)
				{
					progerssMan.Hide(UEProgressMan.DlgProgressType.Gather);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_GATHER_END(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerGatherEnd uEGSS2CPlayerGatherEnd = gsCmd as UEGSS2CPlayerGatherEnd;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerGatherEnd.pid);
		if (player != null)
		{
			player.EndGatherOperation();
			if (player.CID == UEGlobal.GetHostPlayerID())
			{
				UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
				if (progerssMan != null)
				{
					progerssMan.Hide(UEProgressMan.DlgProgressType.Gather);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_SWITCH_SKIN_RE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerSwitchSkinRe uEGSS2CPlayerSwitchSkinRe = gsCmd as UEGSS2CPlayerSwitchSkinRe;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerSwitchSkinRe.player_id);
		if (player != null)
		{
			player.SetNewSkin(uEGSS2CPlayerSwitchSkinRe.skin_id);
			UEDemoPlayer uEDemoPlayer = ((UEGlobal.GetDemoPlayerMan() == null) ? null : UEGlobal.GetDemoPlayerMan().GetDemoPlayer(29L));
			if (uEDemoPlayer != null)
			{
				uEDemoPlayer.SetNewSkin(player.SkinID);
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_PATHMOVE_START(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerPathmoveStart uEGSS2CPlayerPathmoveStart = gsCmd as UEGSS2CPlayerPathmoveStart;
		if (uEGSS2CPlayerPathmoveStart.pid == UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.StartPathMove(uEGSS2CPlayerPathmoveStart.path_tid, uEGSS2CPlayerPathmoveStart.path_segment);
				hostPlayer.States |= 549755813888uL;
			}
		}
		else
		{
			UEElsePlayer uEElsePlayer = UEGlobal.SeekOutElsePlayer(uEGSS2CPlayerPathmoveStart.pid);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.SetPathMoveNextSeg(uEGSS2CPlayerPathmoveStart.path_tid, uEGSS2CPlayerPathmoveStart.path_segment);
				uEElsePlayer.States |= 549755813888uL;
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_PATHMOVE_SEGMENT_END(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerPathmoveSegmentEnd uEGSS2CPlayerPathmoveSegmentEnd = gsCmd as UEGSS2CPlayerPathmoveSegmentEnd;
		if (uEGSS2CPlayerPathmoveSegmentEnd.pid == UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			UEHostFSM uEHostFSM = ((hostPlayer == null) ? null : hostPlayer.FSM);
			if (uEHostFSM != null)
			{
				UEHostStatePathMove curStateAs_PathMove = uEHostFSM.GetCurStateAs_PathMove();
				if (curStateAs_PathMove != null)
				{
					curStateAs_PathMove.ForceEndPathMove();
				}
				hostPlayer.States &= 18446743523953737727uL;
			}
		}
		else
		{
			UEElsePlayer uEElsePlayer = UEGlobal.SeekOutElsePlayer(uEGSS2CPlayerPathmoveSegmentEnd.pid);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.SetPathMoveNextSeg(uEGSS2CPlayerPathmoveSegmentEnd.path_tid, uEGSS2CPlayerPathmoveSegmentEnd.path_segment + 1);
				uEElsePlayer.States &= 18446743523953737727uL;
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_PATHMOVE_CORRECT(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerPathmoveCorrect uEGSS2CPlayerPathmoveCorrect = gsCmd as UEGSS2CPlayerPathmoveCorrect;
		if (uEGSS2CPlayerPathmoveCorrect.pid == UEGlobal.GetHostPlayerID())
		{
			UEGlobal.GetHostPlayer().CorrectPathMove(uEGSS2CPlayerPathmoveCorrect.path_tid, uEGSS2CPlayerPathmoveCorrect.path_segment, uEGSS2CPlayerPathmoveCorrect.time_acc);
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_RENAME(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerRename uEGSS2CPlayerRename = gsCmd as UEGSS2CPlayerRename;
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(uEGSS2CPlayerRename.playerID);
		if (elsePlayer != null)
		{
			elsePlayer.Name = uEGSS2CPlayerRename.newName;
			elsePlayer.RenameTime++;
			if (UEGlobal.GetPlayerInfoCache() != null)
			{
				UEGlobal.GetPlayerInfoCache().CachePlayerName(uEGSS2CPlayerRename.playerID, uEGSS2CPlayerRename.newName, true);
			}
			if (elsePlayer.HeadDlgMan != null)
			{
				elsePlayer.HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.Name, uEGSS2CPlayerRename.newName);
			}
			SDKMan.GetInstance().LineSequentialEvent("NICKNAME_E", "INFLOW_SEQUENTIAL");
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_ACHIEVEMENTPOINT(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerAchievementPoint uEGSS2CPlayerAchievementPoint = gsCmd as UEGSS2CPlayerAchievementPoint;
		int num = 0;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerAchievementPoint.playerID);
		if (player != null)
		{
			num = uEGSS2CPlayerAchievementPoint.achievementPoint - player.Achievement;
			if (player.IsHostPlayer() && num > 0 && !player.isFirstAchievementSyn)
			{
				DlgTipMan dlgTipMan = UEGlobal.GetUIMan().OpenDialog<DlgTipMan>();
				if (dlgTipMan != null)
				{
					dlgTipMan.ShowAchievePointTip(num);
				}
			}
			player.Achievement = uEGSS2CPlayerAchievementPoint.achievementPoint;
			player.isFirstAchievementSyn = false;
		}
		DlgAdventureMain dialog = UEGlobal.GetUIMan().GetDialog<DlgAdventureMain>();
		if (dialog != null)
		{
			dialog.RefreshAchievementPoint();
		}
		return 0;
	}

	public static int On_GSCmd_SELF_POWER(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerFightValue uEGSS2CPlayerFightValue = gsCmd as UEGSS2CPlayerFightValue;
		UEFightPowerMan fightPowerMan = UEGlobal.GetFightPowerMan();
		if (fightPowerMan != null)
		{
			fightPowerMan.mFightPower[UEFightPowerMan.FPType.EQUIP] = uEGSS2CPlayerFightValue.equip_power;
			fightPowerMan.mFightPower[UEFightPowerMan.FPType.SERVANT] = uEGSS2CPlayerFightValue.servant_power;
			fightPowerMan.mFightPower[UEFightPowerMan.FPType.GEM] = uEGSS2CPlayerFightValue.gem_power;
			fightPowerMan.mFightPower[UEFightPowerMan.FPType.SKILL] = uEGSS2CPlayerFightValue.skill_power_for_helper;
			fightPowerMan.mFightPower[UEFightPowerMan.FPType.WING] = uEGSS2CPlayerFightValue.wing_power;
			fightPowerMan.mFightPower[UEFightPowerMan.FPType.MOUNT] = uEGSS2CPlayerFightValue.mount_power;
			fightPowerMan.setFPDifferList();
		}
		UEPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && fightPowerMan != null)
		{
			int num = uEGSS2CPlayerFightValue.self_power + uEGSS2CPlayerFightValue.equip_power + uEGSS2CPlayerFightValue.servant_power + uEGSS2CPlayerFightValue.gem_power + uEGSS2CPlayerFightValue.skill_power + uEGSS2CPlayerFightValue.mount_power + uEGSS2CPlayerFightValue.wing_power + uEGSS2CPlayerFightValue.horcrux_power + uEGSS2CPlayerFightValue.military_power + uEGSS2CPlayerFightValue.common_cultivate_power;
			if (hostPlayer.FightPower != 0 && hostPlayer.FightPower != num)
			{
				UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
				if (homelandMan != null && !homelandMan.IsInHomeInstance() && UEGlobal.GetTipTweenMan() != null)
				{
					if (hostPlayer.FightPower > num)
					{
						UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
						if (clientSpecialConf != null)
						{
							int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
							int fightPowerDecShowLvLimit = clientSpecialConf.FightPowerDecShowLvLimit;
							if (hostPlayerLevel >= fightPowerDecShowLvLimit && fightPowerDecShowLvLimit > 0)
							{
								UEGlobal.GetTipTweenMan().AddTween(UETipTweenMan.TipTweenType.FightPoint, hostPlayer.FightPower, num);
							}
						}
					}
					else
					{
						UEGlobal.GetTipTweenMan().AddTween(UETipTweenMan.TipTweenType.FightPoint, hostPlayer.FightPower, num);
					}
				}
			}
			hostPlayer.FightPower = num;
		}
		return 0;
	}

	public static int On_GSCmd_BROAD_FIGHT_VALUE(UEGSCmd gsCmd)
	{
		return 0;
	}

	public static int On_GSCmd_PLAYER_INVADER_STATE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerInvaderState uEGSS2CPlayerInvaderState = gsCmd as UEGSS2CPlayerInvaderState;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerInvaderState.who);
		if (player != null)
		{
			if (uEGSS2CPlayerInvaderState.bState)
			{
				player.States |= 64uL;
			}
			else
			{
				player.States &= 18446744073709551551uL;
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_UNLOCK_EFFECT_LV(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerUnlockEffectLVLRe uEGSS2CPlayerUnlockEffectLVLRe = gsCmd as UEGSS2CPlayerUnlockEffectLVLRe;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.SetMaxActiveEffectLv(uEGSS2CPlayerUnlockEffectLVLRe.maxActiveEffectLV);
		}
		DlgFlash dialog = UEGlobal.GetUIMan().GetDialog<DlgFlash>();
		if (dialog != null)
		{
			for (int i = 0; i < dialog._scrollView.GetCellCount(); i++)
			{
				dialog.UpdateScrollViewCell(dialog._scrollView.GetCell(i), i);
			}
			dialog.RefreshUI();
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("SKIN_EQUIP_GET"), DlgTipMan.MessageType.SPECIAL);
		return 0;
	}

	public static int On_GSCmd_PLAYER_SWITCH_EFFECT_LV(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerSwitchEffectLVLRe uEGSS2CPlayerSwitchEffectLVLRe = gsCmd as UEGSS2CPlayerSwitchEffectLVLRe;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerSwitchEffectLVLRe.playerID);
		if (player != null)
		{
			player.SetServerEffectLv(uEGSS2CPlayerSwitchEffectLVLRe.curEffectLV);
		}
		return 0;
	}

	public static int On_GSCmd_PK_Level_Notify(UEGSCmd gsCmd)
	{
		UEGSS2CPK_LEVEL_NOTIFY uEGSS2CPK_LEVEL_NOTIFY = gsCmd as UEGSS2CPK_LEVEL_NOTIFY;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPK_LEVEL_NOTIFY.roleId);
		if (player != null)
		{
			player.PKLevel = uEGSS2CPK_LEVEL_NOTIFY.pkLevel;
		}
		return 0;
	}

	public static int On_GSCmd_PK_Value_Notify(UEGSCmd gsCmd)
	{
		UEGSS2CPK_VALUE_NOTIFY uEGSS2CPK_VALUE_NOTIFY = gsCmd as UEGSS2CPK_VALUE_NOTIFY;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPK_VALUE_NOTIFY.roleId);
		if (player != null)
		{
			player.PKValue = uEGSS2CPK_VALUE_NOTIFY.pkValue;
			if (player.IsHostPlayer())
			{
				DlgHostInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgHostInfo>();
				if (dialog != null)
				{
					dialog.RefreshPkValue();
				}
			}
		}
		return 0;
	}

	private static int On_GSCmd_League_info_Notify(UEGSCmd gsCmd)
	{
		UEGSS2CLeagueInfoNotify uEGSS2CLeagueInfoNotify = gsCmd as UEGSS2CLeagueInfoNotify;
		if (UEGlobal.GetLeagueMan() == null)
		{
			return 0;
		}
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CLeagueInfoNotify.pid);
		if (player != null)
		{
			if (UEGlobal.GetPlayerInfoCache() != null)
			{
				UEPlayerInfo playerInfo = UEGlobal.GetPlayerInfoCache().GetPlayerInfo(uEGSS2CLeagueInfoNotify.pid);
				if (playerInfo != null)
				{
					playerInfo.leagueID = uEGSS2CLeagueInfoNotify.league_id;
				}
			}
			if (uEGSS2CLeagueInfoNotify.league_id != 0)
			{
				UELeague league = UEGlobal.GetLeagueMan().GetLeague(uEGSS2CLeagueInfoNotify.league_id);
				if (league != null)
				{
					player.SetLeague(league);
					player.LeagueCaste = (LEAGUE_CASTES)uEGSS2CLeagueInfoNotify.league_rank;
					if (!league.IsBriefReady())
					{
						UEGlobal.GetLeagueMan().RequestElsePlayerLeague(uEGSS2CLeagueInfoNotify.league_id);
					}
				}
			}
			else
			{
				player.SetLeague(null);
			}
			if (player.IsHostPlayer())
			{
				UEPlayerUtil.CheckCanReceiveLeagueWarTask();
			}
		}
		return 0;
	}

	private static int On_GSCmd_Player_Prop(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerExtProp extPropInfo = gsCmd as UEGSS2CPlayerExtProp;
		UEObserveMan.Get().setExtPropInfo(extPropInfo);
		if (UEObserveMan.Get().is_getAllInfo())
		{
			DlgObserveMain dlgObserveMain = UEGlobal.GetUIMan().OpenDialog<DlgObserveMain>();
		}
		return 0;
	}

	private static int On_GSCmd_Player_ObserveInfo(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerInfoForObserve demoPlayerInfo = gsCmd as UEGSS2CPlayerInfoForObserve;
		UEObserveMan.Get().setDemoPlayerInfo(demoPlayerInfo);
		if (UEObserveMan.Get().is_getAllInfo())
		{
			DlgObserveMain dlgObserveMain = UEGlobal.GetUIMan().OpenDialog<DlgObserveMain>();
		}
		return 0;
	}

	private static int On_GSCmd_PLAYER_TITLE_LIST(UEGSCmd gsCmd)
	{
		UEGSS2CTitleList cmd = gsCmd as UEGSS2CTitleList;
		UETitleMan.Get().getList(cmd);
		DlgAdventureName dialog = UEGlobal.GetUIMan().GetDialog<DlgAdventureName>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		return 0;
	}

	private static int On_GSCmd_PLAYER_ADD_TITLE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerAddTitle cmd = gsCmd as UEGSS2CPlayerAddTitle;
		UETitleMan.Get().AddTitle(cmd);
		DlgAdventureName dialog = UEGlobal.GetUIMan().GetDialog<DlgAdventureName>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		return 0;
	}

	private static int On_GSCmd_PLAYER_DEL_TITLE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerDelTitle cmd = gsCmd as UEGSS2CPlayerDelTitle;
		UETitleMan.Get().DeleteTitle(cmd);
		DlgAdventureName dialog = UEGlobal.GetUIMan().GetDialog<DlgAdventureName>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		return 0;
	}

	private static int On_GSCmd_PLAYER_CHANGE_TITLE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerChangeTitle uEGSS2CPlayerChangeTitle = gsCmd as UEGSS2CPlayerChangeTitle;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerChangeTitle.who);
		if (player != null)
		{
			UETitleInfo titleInfo = UETitleMan.Get().getTitleInfo(uEGSS2CPlayerChangeTitle.title);
			player.mTitleInfo = titleInfo;
			if (uEGSS2CPlayerChangeTitle.who == UEGlobal.GetHostPlayerID())
			{
				UETitleMan.Get().setCurTitle(uEGSS2CPlayerChangeTitle.title);
				DlgAdventureName dialog = UEGlobal.GetUIMan().GetDialog<DlgAdventureName>();
				if (dialog != null)
				{
					dialog.UpdateView();
				}
			}
		}
		return 0;
	}

	private static int On_GSCmd_Player_Cruise_Start(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerCruiseStart uEGSS2CPlayerCruiseStart = gsCmd as UEGSS2CPlayerCruiseStart;
		UEWeddingCarMan weddingCarMan = UEGlobal.GetWeddingCarMan();
		if (weddingCarMan != null)
		{
			weddingCarMan.Parade(uEGSS2CPlayerCruiseStart.BrideId, uEGSS2CPlayerCruiseStart.GroomId, uEGSS2CPlayerCruiseStart.StartTime, uEGSS2CPlayerCruiseStart.WeddingIndex);
		}
		return 0;
	}

	private static int On_GSCmd_Player_Cruise_Pos(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerCruisePos uEGSS2CPlayerCruisePos = gsCmd as UEGSS2CPlayerCruisePos;
		UEWeddingCarMan weddingCarMan = UEGlobal.GetWeddingCarMan();
		if (weddingCarMan != null)
		{
			weddingCarMan.Parade(uEGSS2CPlayerCruisePos.BrideId, uEGSS2CPlayerCruisePos.GroomId, uEGSS2CPlayerCruisePos.StartTime, uEGSS2CPlayerCruisePos.WeddingIndex);
		}
		return 0;
	}

	private static int On_GSCmd_Player_Cruise_End(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerCruiseEnd uEGSS2CPlayerCruiseEnd = gsCmd as UEGSS2CPlayerCruiseEnd;
		return 0;
	}

	private static int On_GSCmd_RANDOM_STORE_DATA(UEGSCmd gsCmd)
	{
		UEGSS2CRandomStoreData cmd = gsCmd as UEGSS2CRandomStoreData;
		if (UEGlobal.GetExchangeRandomMan() != null)
		{
			UEGlobal.GetExchangeRandomMan().On_GSCmd_RANDOM_STORE_DATA(cmd);
		}
		return 0;
	}

	private static int On_GSCmd_BROAD_BECOME_COUPLE(UEGSCmd gsCmd)
	{
		UEGSS2CBROADBECOMECOUPLE uEGSS2CBROADBECOMECOUPLE = gsCmd as UEGSS2CBROADBECOMECOUPLE;
		UELogMan.LogError("On_GSCmd_BROAD_BECOME_COUPLE husband=" + uEGSS2CBROADBECOMECOUPLE.husband + " wife=" + uEGSS2CBROADBECOMECOUPLE.wife + " state=" + uEGSS2CBROADBECOMECOUPLE.status);
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CBROADBECOMECOUPLE.husband);
		UEPlayer player2 = UEGlobal.GetPlayer(uEGSS2CBROADBECOMECOUPLE.wife);
		if (player != null)
		{
			player.MarriageState = (MARRIAGE_STATE)uEGSS2CBROADBECOMECOUPLE.status;
			if (player.MarriageState == MARRIAGE_STATE.SINGLE)
			{
				player.SpouseId = 0L;
			}
			else
			{
				player.SpouseId = uEGSS2CBROADBECOMECOUPLE.wife;
			}
		}
		if (player2 != null)
		{
			player2.MarriageState = (MARRIAGE_STATE)uEGSS2CBROADBECOMECOUPLE.status;
			if (player2.MarriageState == MARRIAGE_STATE.SINGLE)
			{
				player2.SpouseId = 0L;
			}
			else
			{
				player2.SpouseId = uEGSS2CBROADBECOMECOUPLE.husband;
			}
		}
		return 0;
	}

	private static int On_GSCmd_PLAYER_INFO_CHANGE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerInfoChange uEGSS2CPlayerInfoChange = gsCmd as UEGSS2CPlayerInfoChange;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerInfoChange.roleId);
		if (player != null)
		{
			player.CampMask = (uint)uEGSS2CPlayerInfoChange.faction;
		}
		return 0;
	}

	private static int On_GSCmd_CAMP_WAR_SELF_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CCampWarSelfInfo uEGSS2CCampWarSelfInfo = gsCmd as UEGSS2CCampWarSelfInfo;
		UECampBattleMan.CAMP_ENUM cAMP_ENUM = UECampBattleMan.CAMP_ENUM.NONE_CAMP;
		if (uEGSS2CCampWarSelfInfo.camp_index == 0)
		{
			cAMP_ENUM = UECampBattleMan.CAMP_ENUM.CAMP_A;
		}
		if (uEGSS2CCampWarSelfInfo.camp_index == 1)
		{
			cAMP_ENUM = UECampBattleMan.CAMP_ENUM.CAMP_B;
		}
		UECampBattleMan.SetHostCamp(UEGlobal.GetHostPlayer(), cAMP_ENUM);
		if (cAMP_ENUM == UECampBattleMan.CAMP_ENUM.NONE_CAMP)
		{
			DlgTheCamp dialog = UEGlobal.GetUIMan().GetDialog<DlgTheCamp>();
			if (dialog != null)
			{
				UEGlobal.GetUIMan().CloseDialog<DlgTheCamp>();
				UEGlobal.GetUIMan().OpenDialog<DlgJoinTheCamp>();
			}
		}
		else
		{
			DlgJoinTheCamp dialog2 = UEGlobal.GetUIMan().GetDialog<DlgJoinTheCamp>();
			if (dialog2 != null)
			{
				UEGlobal.GetUIMan().CloseDialog<DlgJoinTheCamp>();
				UEGlobal.GetUIMan().OpenDialog<DlgTheCamp>();
			}
		}
		return 0;
	}

	private static int On_GSCmd_SWITCH_PROF_RE(UEGSCmd gsCmd)
	{
		return 0;
	}

	private static int On_GSCmd_GEM_CONVERT_RE(UEGSCmd gsCmd)
	{
		return 0;
	}

	public static int On_GSCmd_MILITARY_TITLE_CHANGE(UEGSCmd gsCmd)
	{
		UEGSS2CMilitaryTitleChange uEGSS2CMilitaryTitleChange = gsCmd as UEGSS2CMilitaryTitleChange;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CMilitaryTitleChange.playerID);
		if (player != null)
		{
			player.MilitaryTitleBigLevel = uEGSS2CMilitaryTitleChange.military_big_level;
			player.MilitaryTitleSmallLevel = uEGSS2CMilitaryTitleChange.military_small_level;
		}
		return 0;
	}

	private static int On_GSCmd_Send_Detail_FightValue(UEGSCmd gsCmd)
	{
		UEGSS2CSendDetailFightValue fightValue = gsCmd as UEGSS2CSendDetailFightValue;
		UEObserveMan.Get().setFightValue(fightValue);
		if (UEObserveMan.Get().is_getAllInfo())
		{
			DlgObserveMain dlgObserveMain = UEGlobal.GetUIMan().OpenDialog<DlgObserveMain>();
		}
		return 0;
	}

	private static int On_GSCmd_Self_Base_Prop(UEGSCmd gsCmd)
	{
		UEGSS2CSelfBaseProp baseProp = gsCmd as UEGSS2CSelfBaseProp;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.SetBaseProp(baseProp);
		}
		return 0;
	}

	public static void RegistGSCmdPlayer(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(22, On_GSCmd_PLAYER_DIED);
			handler.RegisterCmdHandler(24, On_GSCmd_PLAYER_REVIVE);
			handler.RegisterCmdHandler(33, On_GSCmd_LEVEL_UP);
			handler.RegisterCmdHandler(200, On_GSCmd_PLAYER_CURE_START);
			handler.RegisterCmdHandler(201, On_GSCmd_PLAYER_CURE_STOP);
			handler.RegisterCmdHandler(205, On_GSCmd_PLAYER_ENTER_SPEC_STATE);
			handler.RegisterCmdHandler(206, On_GSCmd_PLAYER_LEAVE_SPEC_STATE);
			handler.RegisterCmdHandler(91, On_GSCmd_PLAYER_GATHER_OP_START);
			handler.RegisterCmdHandler(92, On_GSCmd_PLAYER_GATHER_OP_STOP);
			handler.RegisterCmdHandler(93, On_GSCmd_PLAYER_GATHER_END);
			handler.RegisterCmdHandler(209, On_GSCmd_PLAYER_SWITCH_SKIN_RE);
			handler.RegisterCmdHandler(97, On_GSCmd_PLAYER_PATHMOVE_START);
			handler.RegisterCmdHandler(98, On_GSCmd_PLAYER_PATHMOVE_SEGMENT_END);
			handler.RegisterCmdHandler(99, On_GSCmd_PLAYER_PATHMOVE_CORRECT);
			handler.RegisterCmdHandler(128, On_GSCmd_PLAYER_RENAME);
			handler.RegisterCmdHandler(137, On_GSCmd_PLAYER_ACHIEVEMENTPOINT);
			handler.RegisterCmdHandler(129, On_GSCmd_SELF_POWER);
			handler.RegisterCmdHandler(130, On_GSCmd_BROAD_FIGHT_VALUE);
			handler.RegisterCmdHandler(237, On_GSCmd_PLAYER_INVADER_STATE);
			handler.RegisterCmdHandler(150, On_GSCmd_PLAYER_UNLOCK_EFFECT_LV);
			handler.RegisterCmdHandler(151, On_GSCmd_PLAYER_SWITCH_EFFECT_LV);
			handler.RegisterCmdHandler(131, On_GSCmd_PK_Level_Notify);
			handler.RegisterCmdHandler(132, On_GSCmd_PK_Value_Notify);
			handler.RegisterCmdHandler(242, On_GSCmd_League_info_Notify);
			handler.RegisterCmdHandler(251, On_GSCmd_Player_Prop);
			handler.RegisterCmdHandler(252, On_GSCmd_Player_ObserveInfo);
			handler.RegisterCmdHandler(133, On_GSCmd_PLAYER_TITLE_LIST);
			handler.RegisterCmdHandler(134, On_GSCmd_PLAYER_ADD_TITLE);
			handler.RegisterCmdHandler(135, On_GSCmd_PLAYER_DEL_TITLE);
			handler.RegisterCmdHandler(136, On_GSCmd_PLAYER_CHANGE_TITLE);
			handler.RegisterCmdHandler(185, On_GSCmd_Player_Cruise_Start);
			handler.RegisterCmdHandler(186, On_GSCmd_Player_Cruise_Pos);
			handler.RegisterCmdHandler(187, On_GSCmd_Player_Cruise_End);
			handler.RegisterCmdHandler(188, On_GSCmd_RANDOM_STORE_DATA);
			handler.RegisterCmdHandler(270, On_GSCmd_BROAD_BECOME_COUPLE);
			handler.RegisterCmdHandler(280, On_GSCmd_PLAYER_INFO_CHANGE);
			handler.RegisterCmdHandler(283, On_GSCmd_CAMP_WAR_SELF_INFO);
			handler.RegisterCmdHandler(335, On_GSCmd_SWITCH_PROF_RE);
			handler.RegisterCmdHandler(339, On_GSCmd_GEM_CONVERT_RE);
			handler.RegisterCmdHandler(367, On_GSCmd_MILITARY_TITLE_CHANGE);
			handler.RegisterCmdHandler(380, On_GSCmd_Send_Detail_FightValue);
			handler.RegisterCmdHandler(381, On_GSCmd_Self_Base_Prop);
		}
	}
}
