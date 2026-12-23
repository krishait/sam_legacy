using System.Collections.Generic;
using GNET;

public class UEGSCmdHost
{
	public static int On_GSCmd_NOTIFY_HOST_POS(UEGSCmd gsCmd)
	{
		UEGSS2CNotifyHostPos uEGSS2CNotifyHostPos = gsCmd as UEGSS2CNotifyHostPos;
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun != null)
		{
			gameRun.OnCmdHstGoto(uEGSS2CNotifyHostPos);
			if (uEGSS2CNotifyHostPos.reason.Equals(0))
			{
				UEGrowthyMan.SendGrowthyPlayEndEvent(new UEPlayEndParam
				{
					ULV = UEGlobal.GetHostPlayerLevel().ToString(),
					ULVS = UEGlobal.GetHostPlayerLevel().ToString(),
					PlayedStage = uEGSS2CNotifyHostPos.inst_id.ToString(),
					LTG = GROWTHY_PLAYEND_TAG.MAP_ENTER.ToString(),
					Mod = GROWTHY_PLAYEND_GMOD.FIELD_PLAY
				});
			}
		}
		return 0;
	}

	public static int On_GSCmd_NOTIFY_HOST_STOP_ATTACK(UEGSCmd gsCmd)
	{
		UEGSS2CHostStopAttack uEGSS2CHostStopAttack = gsCmd as UEGSS2CHostStopAttack;
		return 0;
	}

	public static int On_GSCmd_NOTIFY_HOST_DIED(UEGSCmd gsCmd)
	{
		UEGSS2CHostDied uEGSS2CHostDied = gsCmd as UEGSS2CHostDied;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.Killed(uEGSS2CHostDied.idKiller, uEGSS2CHostDied.autoRevive);
		}
		if (!uEGSS2CHostDied.autoRevive)
		{
			string name = string.Empty;
			if (UEGlobal.GetNPCMan().GetNPC(uEGSS2CHostDied.idKiller) != null)
			{
				name = UEGlobal.GetNPCMan().GetNPC(uEGSS2CHostDied.idKiller).Name;
			}
			else if (UEGlobal.GetPlayerMan().GetPlayer(uEGSS2CHostDied.idKiller) != null)
			{
				name = UEGlobal.GetPlayerMan().GetPlayer(uEGSS2CHostDied.idKiller).Name;
			}
			DlgRevive dlgRevive = UEGlobal.GetUIMan().OpenDialog<DlgRevive>();
			if (dlgRevive != null)
			{
				dlgRevive.SetName(name);
			}
		}
		return 0;
	}

	public static int On_GSCmd_RECEIVE_EXP(UEGSCmd gsCmd)
	{
		UEGSS2CReceiveExp uEGSS2CReceiveExp = gsCmd as UEGSS2CReceiveExp;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (uEGSS2CReceiveExp.reason == 4 && UEGlobal.GetLeagueActivityMan() != null)
		{
			UEGlobal.GetLeagueActivityMan().OnReceiveTaskExp(uEGSS2CReceiveExp.exp, uEGSS2CReceiveExp.param);
		}
		if (uEGSS2CReceiveExp.reason == 24)
		{
			UEExpCompensationMan expCompensation = UEGlobal.GetExpCompensation();
			if (expCompensation != null)
			{
				expCompensation.GetCompensation();
			}
		}
		DlgCommonExp dlgCommonExp = UEGlobal.GetUIMan().OpenDialog<DlgCommonExp>();
		if (dlgCommonExp != null && hostPlayer != null && hostPlayer.ExtProp != null)
		{
			dlgCommonExp.ReceiveExp(uEGSS2CReceiveExp, hostPlayer.ExtProp.exp, hostPlayer.Level);
		}
		DlgExpProgress dialog = UEGlobal.GetUIMan().GetDialog<DlgExpProgress>();
		if (dialog != null)
		{
			if (!dialog.IsShow() && dlgCommonExp != null && dlgCommonExp._largeExp != null && dlgCommonExp._largeExp.IsPlaying)
			{
				dialog.Show();
				dialog.Once = true;
			}
			DlgMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMain>();
			if (dialog2 == null || !dialog2.IsShow())
			{
				dialog.ShowLabelInMain(false);
			}
		}
		if (hostPlayer != null && hostPlayer.ExtProp != null)
		{
			switch (uEGSS2CReceiveExp.expType)
			{
			case 0:
				if (hostPlayer.Level >= UEGlobal.GetPlayerMaxLevelLimit())
				{
					long needExp = 0L;
					long curExp = 0L;
					UEPlayerUtil.GetExp(out curExp, out needExp);
					if (curExp < needExp && curExp + uEGSS2CReceiveExp.exp >= needExp)
					{
						UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.FullExpExchange, true);
					}
				}
				hostPlayer.ExtProp.exp += uEGSS2CReceiveExp.exp;
				break;
			case 1:
				hostPlayer.StoreExp += uEGSS2CReceiveExp.exp;
				break;
			}
		}
		return 0;
	}

	public static int On_GSCmd_UNSELECT(UEGSCmd gsCmd)
	{
		UEGSS2CUnselect uEGSS2CUnselect = gsCmd as UEGSS2CUnselect;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.SetSelTarget(0L);
		}
		return 0;
	}

	public static int On_GSCmd_SELECT_TARGET(UEGSCmd gsCmd)
	{
		UEGSS2CSelectTarget uEGSS2CSelectTarget = gsCmd as UEGSS2CSelectTarget;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.SetSelTarget(uEGSS2CSelectTarget.idTarget);
		}
		return 0;
	}

	public static int On_GSCmd_Own_Ext_Prop(UEGSCmd gsCmd)
	{
		UEGSS2COwnExtProp cmd = gsCmd as UEGSS2COwnExtProp;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			HandlePlayerPropInc(cmd);
			hostPlayer.OnMsgSetExtentProp(cmd);
			hostPlayer.ShowRevive();
			UEBloodArenaMan bloodArenaMan = UEGlobal.GetBloodArenaMan();
			if (bloodArenaMan != null && bloodArenaMan.IsInBloodArenaInstance() && hostPlayer.IsDead())
			{
				DlgVision3V3Death dialog = UIManager.Instance.GetDialog<DlgVision3V3Death>();
				if (dialog == null)
				{
					UIManager.Instance.OpenDialog<DlgVision3V3Death>();
				}
				else if (!dialog.IsShow())
				{
					dialog.Show();
				}
			}
		}
		return 0;
	}

	private static void HandlePlayerPropInc(UEGSS2COwnExtProp cmd)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && cmd != null && hostPlayer.ExtProp.IsInited && cmd.diffTip != 0)
		{
			List<DlgTipProp.PlayerPropInc> list = new List<DlgTipProp.PlayerPropInc>();
			AddProp(list, hostPlayer.MaxHP, cmd.maxHp, "HOST_PROP_MAX_HP", true);
			AddProp(list, hostPlayer.ExtProp.dmgHigh - hostPlayer.ExtProp.dmgLow, cmd.dmgHigh - cmd.dmgLow, "HOST_PROP_DMG_HIGH", true);
			AddProp(list, (float)(hostPlayer.ExtProp.dmgHigh + hostPlayer.ExtProp.dmgLow) * 0.5f, (float)(cmd.dmgHigh + cmd.dmgLow) * 0.5f, "HOST_PROP_DMG_LOW", true);
			AddProp(list, hostPlayer.ExtProp.propDmg[0], cmd.propDmg[0], "HOST_PROP_DMG_WATER", true);
			AddProp(list, hostPlayer.ExtProp.propDmg[1], cmd.propDmg[1], "HOST_PROP_DMG_FIRE", true);
			AddProp(list, hostPlayer.ExtProp.propDmg[2], cmd.propDmg[2], "HOST_PROP_DMG_WIND", true);
			AddProp(list, hostPlayer.ExtProp.propDmg[3], cmd.propDmg[3], "HOST_PROP_DMG_BRIGHT", true);
			AddProp(list, hostPlayer.ExtProp.propDmg[4], cmd.propDmg[4], "HOST_PROP_DMG_DARK", true);
			AddProp(list, hostPlayer.ExtProp.def, cmd.def, "HOST_PROP_DEF", true);
			AddProp(list, hostPlayer.ExtProp.attack, cmd.attack, "HOST_PROP_ATTACK", true);
			AddProp(list, hostPlayer.ExtProp.armor, cmd.armor, "HOST_PROP_ARMOR", true);
			AddProp(list, hostPlayer.ExtProp.luckDmgRate, cmd.luckDmgRate, "HOST_PROP_LUCK_DMG_RATE", true);
			AddProp(list, hostPlayer.ExtProp.critRate, cmd.critRate, "HOST_PROP_CRIT_RATE", true);
			AddProp(list, hostPlayer.ExtProp.impairCritRate, cmd.impairCritRate, "HOST_PROP_IMPAIR_CRIT_RATE", true);
			AddProp(list, hostPlayer.ExtProp.critDmgRatio, cmd.critDmgRatio, "HOST_PROP_CRIT_DMG_RATIO", true);
			AddProp(list, hostPlayer.ExtProp.impairCritDmgRatio, cmd.impairCritDmgRatio, "HOST_PROP_IMPAIR_CRIT_DMG_RATIO", true);
			AddProp(list, hostPlayer.ExtProp.hpGen[1], cmd.hpGen[1], "HOST_PROP_HP_GEN1", true, true);
			AddProp(list, hostPlayer.ExtProp.hpGen[0], cmd.hpGen[0], "HOST_PROP_HP_GEN0", true, true);
			AddProp(list, hostPlayer.ExtProp.master[0], cmd.master[0], "HOST_PROP_MATSTER_WATER", false);
			AddProp(list, hostPlayer.ExtProp.master[1], cmd.master[1], "HOST_PROP_MATSTER_FIRE", false);
			AddProp(list, hostPlayer.ExtProp.master[2], cmd.master[2], "HOST_PROP_MATSTER_WIND", false);
			AddProp(list, hostPlayer.ExtProp.master[3], cmd.master[3], "HOST_PROP_MATSTER_BRIGHT", false);
			AddProp(list, hostPlayer.ExtProp.master[4], cmd.master[4], "HOST_PROP_MATSTER_DARK", false);
			AddProp(list, hostPlayer.ExtProp.resist[0], cmd.resist[0], "HOST_PROP_RESIST_WATER", false);
			AddProp(list, hostPlayer.ExtProp.resist[1], cmd.resist[1], "HOST_PROP_RESIST_FIRE", false);
			AddProp(list, hostPlayer.ExtProp.resist[2], cmd.resist[2], "HOST_PROP_RESIST_WIND", false);
			AddProp(list, hostPlayer.ExtProp.resist[3], cmd.resist[3], "HOST_PROP_RESIST_BRIGHT", false);
			AddProp(list, hostPlayer.ExtProp.resist[4], cmd.resist[4], "HOST_PROP_RESIST_DARK", false);
			AddProp(list, hostPlayer.ExtProp.rout, cmd.rout, "HOST_PROP_ROUT", true);
			AddProp(list, hostPlayer.ExtProp.block, cmd.block, "HOST_PROP_BLOCK", true);
			AddProp(list, hostPlayer.ExtProp.impale, cmd.impale, "HOST_PROP_IMPALE", true);
			AddProp(list, hostPlayer.ExtProp.fortitude, cmd.fortitude, "HOST_PROP_FORTITUDE", true);
			AddProp(list, hostPlayer.ExtProp.strength, cmd.strength, "HOST_PROP_STRENGTH", true);
			AddProp(list, hostPlayer.ExtProp.agility, cmd.agility, "HOST_PROP_AGILITY", true);
			AddProp(list, hostPlayer.ExtProp.intelligence, cmd.intelligence, "HOST_PROP_INTELLIGENCE", true);
			AddProp(list, hostPlayer.ExtProp.belief, cmd.belief, "HOST_PROP_BELIEF", true);
			AddProp(list, hostPlayer.ExtProp.constitution, cmd.constitution, "HOST_PROP_CONSTITUTION", true);
			AddProp(list, hostPlayer.ExtProp.attack_master, cmd.attack_master, "HOST_PROP_ATTACK_MASTER", false);
			AddProp(list, hostPlayer.ExtProp.attack_resist, cmd.attack_resist, "HOST_PROP_ATTACK_RESISTER", false);
			if (list != null && list.Count > 0 && UEGlobal.GetTipTweenMan() != null)
			{
				UEGlobal.GetTipTweenMan().AddTween(UETipTweenMan.TipTweenType.Prop, list);
			}
		}
	}

	public static void AddProp(List<DlgTipProp.PlayerPropInc> incList, float oldValue, float newValue, string name, bool isInt, bool isSpeed = false)
	{
		float num = newValue - oldValue;
		if (!(num <= 0f))
		{
			DlgTipProp.PlayerPropInc playerPropInc = new DlgTipProp.PlayerPropInc();
			playerPropInc.num = num;
			playerPropInc.name = UEGlobal.GetString(name);
			playerPropInc.isPercent = !isInt;
			playerPropInc.isSpeed = isSpeed;
			incList.Add(playerPropInc);
		}
	}

	public static int On_GSCmd_Host_Skill_Data(UEGSCmd gsCmd)
	{
		UEGSS2CHostSkillData uEGSS2CHostSkillData = gsCmd as UEGSS2CHostSkillData;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null)
		{
			hostUser.UserSkillMan.InitSkillMap(uEGSS2CHostSkillData.skillData);
		}
		UEPassiveSkillMan passiveSkillMan = UEGlobal.GetPassiveSkillMan();
		if (passiveSkillMan != null)
		{
			passiveSkillMan.InitSkillMap(uEGSS2CHostSkillData.skillData);
		}
		UESkillBloodMan skillBloodMan = UEGlobal.GetSkillBloodMan();
		if (skillBloodMan != null)
		{
			skillBloodMan.InitSkillMap(uEGSS2CHostSkillData.skillData);
		}
		UESkillLeagueMan skillLeagueMan = UEGlobal.GetSkillLeagueMan();
		if (skillLeagueMan != null)
		{
			skillLeagueMan.InitSkillMap(uEGSS2CHostSkillData.skillData);
		}
		return 0;
	}

	public static int On_GSCmd_Host_Learn_Skill(UEGSCmd gsCmd)
	{
		UEGSS2CHostLearnSkill uEGSS2CHostLearnSkill = gsCmd as UEGSS2CHostLearnSkill;
		if (uEGSS2CHostLearnSkill.ret == 0)
		{
			UEHostUser hostUser = UEGlobal.GetHostUser();
			if (hostUser != null)
			{
				UEItemParam param = new UEItemParam
				{
					TAG = GROWTHY_ITEM_TAG.CHANGE,
					CAT = GROWTHY_ITEM_ICAT.SKILL,
					RSLT = GROWTHY_ITEM_RSLT.SUCCESS,
					RSN = GROWTHY_ITEM_RSN.G_UNLOCK_SKILL_TREE,
					ITEM_ID = uEGSS2CHostLearnSkill.skill_id.ToString(),
					ITEM_C = 1,
					ITEM_NM = "SKILL",
					ILV = uEGSS2CHostLearnSkill.real_level.ToString()
				};
				UESkill skill = hostUser.UserSkillMan.GetSkill(uEGSS2CHostLearnSkill.skill_id);
				if (skill != null)
				{
					param.ILV_S = skill.GetBaseLevel().ToString();
				}
				else
				{
					param.ILV_S = "0";
				}
				UEGrowthyMan.SendGrowthyItemEvent(param);
				hostUser.UserSkillMan.OnHostLearnSkill(uEGSS2CHostLearnSkill.skill_id, uEGSS2CHostLearnSkill.base_level);
			}
			SkillsMan skillMan = UEGlobal.GetSkillMan();
			if (skillMan != null)
			{
				if (skillMan.IsPassiveSkill(uEGSS2CHostLearnSkill.skill_id))
				{
					DlgSkillPassive dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillPassive>();
					if (dialog != null)
					{
						UEPassiveSkillMan passiveSkillMan = UEGlobal.GetPassiveSkillMan();
						if (passiveSkillMan != null)
						{
							passiveSkillMan.LearnSkillRe(uEGSS2CHostLearnSkill.skill_id, uEGSS2CHostLearnSkill.base_level);
						}
						dialog.PlayUpgradeEffect(uEGSS2CHostLearnSkill.skill_id);
						dialog.UpdateShow();
					}
					DlgSkillBlood dialog2 = UEGlobal.GetUIMan().GetDialog<DlgSkillBlood>();
					if (dialog2 != null)
					{
						UESkillBloodMan skillBloodMan = UEGlobal.GetSkillBloodMan();
						if (skillBloodMan != null)
						{
							skillBloodMan.LearnSkillRe(uEGSS2CHostLearnSkill.skill_id, uEGSS2CHostLearnSkill.base_level);
						}
						dialog2.PlayUpgradeEffect(uEGSS2CHostLearnSkill.skill_id);
						dialog2.UpdateShow();
					}
					DlgLeagueSkill dialog3 = UEGlobal.GetUIMan().GetDialog<DlgLeagueSkill>();
					if (dialog3 != null)
					{
						UESkillLeagueMan skillLeagueMan = UEGlobal.GetSkillLeagueMan();
						if (skillLeagueMan != null)
						{
							skillLeagueMan.LearnSkillRe(uEGSS2CHostLearnSkill.skill_id, uEGSS2CHostLearnSkill.base_level);
						}
						dialog3.PlayUpgradeEffect(uEGSS2CHostLearnSkill.skill_id);
						dialog3.UpdateShow(false);
					}
				}
				else
				{
					UESkillRuneMan skillRuneMan = UEGlobal.GetSkillRuneMan();
					if (skillRuneMan != null)
					{
						skillRuneMan.LearnSkill(uEGSS2CHostLearnSkill.skill_id, uEGSS2CHostLearnSkill.base_level);
					}
					if (uEGSS2CHostLearnSkill.base_level == 1 && UEGlobal.GetHelpHintMan() != null && UEGlobal.GetHelpHintMan().CanGuideSkill)
					{
						UEGlobal.GetHelpHintMan().SetGuideSkill(uEGSS2CHostLearnSkill.skill_id);
					}
				}
				DlgSkillActive dialog4 = UEGlobal.GetUIMan().GetDialog<DlgSkillActive>();
				if (dialog4 != null)
				{
					dialog4.PlayUpgradeEffect(uEGSS2CHostLearnSkill.skill_id);
					dialog4.UpdateShow();
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_Stop_Skill(UEGSCmd gsCmd)
	{
		UEGSS2CStopSkill uEGSS2CStopSkill = gsCmd as UEGSS2CStopSkill;
		if (uEGSS2CStopSkill.who == UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.OnGSCmdStopSkill(uEGSS2CStopSkill);
			}
		}
		else if (UENetDef.IsPlayerID(uEGSS2CStopSkill.who))
		{
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(uEGSS2CStopSkill.who);
			if (elsePlayer != null)
			{
				elsePlayer.OnGSCmdStopSkill(uEGSS2CStopSkill);
			}
		}
		else if (UENetDef.IsNPCID(uEGSS2CStopSkill.who))
		{
			UENPC nPC = UEGlobal.GetNPC(uEGSS2CStopSkill.who);
			if (nPC != null)
			{
				nPC.OnGSCmdStopSkill(uEGSS2CStopSkill);
			}
		}
		return 0;
	}

	public static int On_GSCmd_CoolDown_Data(UEGSCmd gsCmd)
	{
		UEGSS2CCoolDownData uEGSS2CCoolDownData = gsCmd as UEGSS2CCoolDownData;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		UEHostCoolTime uEHostCoolTime = ((hostUser == null) ? null : hostUser.CoolTimeMan);
		if (uEHostCoolTime == null)
		{
			return 1;
		}
		for (int i = 0; i < uEGSS2CCoolDownData.count; i++)
		{
			UEGSS2CCoolDownData.item item = uEGSS2CCoolDownData.itemList[i];
			uEHostCoolTime.SetCoolTime(item.idx, item.cdTime, item.maxCDTime);
		}
		return 0;
	}

	public static int On_GSCmd_Set_CoolDown(UEGSCmd gsCmd)
	{
		UEGSS2CSetCoolDown uEGSS2CSetCoolDown = gsCmd as UEGSS2CSetCoolDown;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		UEHostCoolTime uEHostCoolTime = ((hostUser == null) ? null : hostUser.CoolTimeMan);
		if (uEHostCoolTime == null)
		{
			return 1;
		}
		uEHostCoolTime.SetCoolTime(uEGSS2CSetCoolDown.idx, uEGSS2CSetCoolDown.cdTime, uEGSS2CSetCoolDown.cdTime);
		return 0;
	}

	public static int On_GSCmd_Notify_Seal(UEGSCmd gsCmd)
	{
		UEGSS2CHostNotifySeal uEGSS2CHostNotifySeal = gsCmd as UEGSS2CHostNotifySeal;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.States = uEGSS2CHostNotifySeal.hostStateFlag;
			if (hostPlayer.DoHaveState(2147483648uL) || hostPlayer.DoHaveState(268435456uL))
			{
				UEHostStateControlled curStateAs_Controlled = hostPlayer.FSM.GetCurStateAs_Controlled();
				if (curStateAs_Controlled == null)
				{
					hostPlayer.FSM.OnEvent(EVENT_ID.EVENT_CONTROLLED);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_Dispel_Seal(UEGSCmd gsCmd)
	{
		UEGSS2CHostDispelSeal uEGSS2CHostDispelSeal = gsCmd as UEGSS2CHostDispelSeal;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.States = uEGSS2CHostDispelSeal.hostStateFlag;
		}
		return 0;
	}

	public static int On_GSCmd_Update_Self_Speed(UEGSCmd gsCmd)
	{
		UEGSS2CUpdateSelfSpeed uEGSS2CUpdateSelfSpeed = gsCmd as UEGSS2CUpdateSelfSpeed;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.ExtProp != null)
		{
			hostPlayer.ExtProp.runSpeed = uEGSS2CUpdateSelfSpeed.speed;
			hostPlayer.ExtProp.mountSpeed = uEGSS2CUpdateSelfSpeed.mount_speed;
			hostPlayer.ExtProp.flySpeed = uEGSS2CUpdateSelfSpeed.fly_speed;
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_QTE_NOTIFY(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerQTENotify cmd = gsCmd as UEGSS2CPlayerQTENotify;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.OnCmdQteNotify(cmd);
		}
		return 0;
	}

	public static int On_GSCmd_Player_Skin_Data(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerSkinData skinData = (UEGSS2CPlayerSkinData)gsCmd;
		UEHostUserSkin userSkin = UEGlobal.GetUserSkin();
		if (userSkin != null)
		{
			userSkin.SetSkinData(skinData);
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.OnAllDataReady();
			UEGrowthyMan.SendUserInfo();
		}
		return 0;
	}

	public static int On_GSCmd_Player_Unlock_Skin(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerUnlockSkin uEGSS2CPlayerUnlockSkin = (UEGSS2CPlayerUnlockSkin)gsCmd;
		UEHostUserSkin userSkin = UEGlobal.GetUserSkin();
		if (userSkin != null)
		{
			userSkin.OnMsgUnlockSkin(uEGSS2CPlayerUnlockSkin.skin_id, uEGSS2CPlayerUnlockSkin.end_time);
		}
		DlgSkin dialog = UEGlobal.GetUIMan().GetDialog<DlgSkin>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		return 0;
	}

	public static int On_GSCmd_Mount_Info(UEGSCmd gsCmd)
	{
		UEGSS2CMountInfo uEGSS2CMountInfo = (UEGSS2CMountInfo)gsCmd;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			if (uEGSS2CMountInfo.switch_tid > 0)
			{
				hostMount.ActiveMount = (uint)uEGSS2CMountInfo.switch_tid;
			}
			hostMount.OnMsgMountInfo(uEGSS2CMountInfo);
		}
		return 0;
	}

	public static int On_GsCmd_Mount_Unlock(UEGSCmd gsCmd)
	{
		UEGSS2CMountUnlock uEGSS2CMountUnlock = (UEGSS2CMountUnlock)gsCmd;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			if (uEGSS2CMountUnlock.switch_tid > 0)
			{
				hostMount.ActiveMount = (uint)uEGSS2CMountUnlock.switch_tid;
			}
			hostMount.OnMsgMountUnlock(uEGSS2CMountUnlock);
			if (hostMount.GetUnlockMountInfo(uEGSS2CMountUnlock.tid) != null)
			{
				UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.RIDING, GROWTHY_USERITEM_STATETYPE.OWN, uEGSS2CMountUnlock.tid.ToString(), hostMount.GetUnlockMountInfo(uEGSS2CMountUnlock.tid).MountLevel.ToString());
			}
		}
		return 0;
	}

	public static int On_GsCmd_Mount_Equip(UEGSCmd gsCmd)
	{
		UEGSS2CMountEquipResult cmd = (UEGSS2CMountEquipResult)gsCmd;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			hostMount.OnMsgMountEquip(cmd);
		}
		return 0;
	}

	public static int On_GsCmd_Mount_Unload_Equip(UEGSCmd gsCmd)
	{
		UEGSS2CMountUnloadEquipResult cmd = (UEGSS2CMountUnloadEquipResult)gsCmd;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			hostMount.OnMsgMountUnloadEquip(cmd);
		}
		return 0;
	}

	public static int On_GsCmd_Mount_Equip_Info(UEGSCmd gsCmd)
	{
		UEGSS2CMountEquipAllInfo cmd = (UEGSS2CMountEquipAllInfo)gsCmd;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			hostMount.OnMsgMountEquipAllInfo(cmd);
		}
		return 0;
	}

	public static int On_GsCmd_Mount_Equip_Empower_Re(UEGSCmd gsCmd)
	{
		UEGSS2CMountEquipEmpowerResult cmd = (UEGSS2CMountEquipEmpowerResult)gsCmd;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			hostMount.OnMsgMountEquipEmpower(cmd);
		}
		return 0;
	}

	public static int On_GsCmd_Mount_Equip_Upgrade_Re(UEGSCmd gsCmd)
	{
		UEGSS2CMountEquipUpgradeResult cmd = (UEGSS2CMountEquipUpgradeResult)gsCmd;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			hostMount.OnMsgMountEquipUpgrade(cmd);
		}
		return 0;
	}

	public static int On_GSCmd_Mount_Time_Limit_Active(UEGSCmd gsCmd)
	{
		UEGSS2CMount_Time_Limit_Active cmd = (UEGSS2CMount_Time_Limit_Active)gsCmd;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostUser != null && hostPlayer != null)
		{
			hostUser.HostMount.OnMsgMountTimeLimitActiveInfo(cmd);
		}
		return 0;
	}

	public static int On_GSCmd_Mount_Upgrade(UEGSCmd gsCmd)
	{
		UEGSS2CMountUpgrade cmd = (UEGSS2CMountUpgrade)gsCmd;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null)
		{
			hostUser.HostMount.OnMsgMountUpgrade(cmd);
		}
		return 0;
	}

	public static int On_GSCmd_Mount_Break(UEGSCmd gsCmd)
	{
		UEGSS2CMountBreak cmd = (UEGSS2CMountBreak)gsCmd;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null)
		{
			hostUser.HostMount.OnMsgMountBreak(cmd);
		}
		return 0;
	}

	public static int On_GSCmd_Mount_Ride(UEGSCmd gsCmd)
	{
		UEGSS2CMountRide uEGSS2CMountRide = (UEGSS2CMountRide)gsCmd;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CMountRide.tid);
		if (player != null)
		{
			if (uEGSS2CMountRide.type == 0)
			{
				player.MountPet(0u);
				if (player.IsHostPlayer())
				{
					player.MultiMountLeader = 0L;
					player.MultiMountPos = 0;
					UEHostPlayer uEHostPlayer = player as UEHostPlayer;
					if (uEHostPlayer != null && uEHostPlayer.skillToCast > 0)
					{
						uEHostPlayer.skillHandeler.CastSkill(uEHostPlayer.skillToCast, false, 0, true);
						uEHostPlayer.skillToCast = 0;
					}
				}
				if (UEGlobal.GetHostMount() != null && UEGlobal.GetHostMount().GetUnlockMountInfo((int)uEGSS2CMountRide.tid) != null)
				{
					UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.RIDING, GROWTHY_USERITEM_STATETYPE.EQUIP, uEGSS2CMountRide.tid.ToString(), UEGlobal.GetHostMount().GetUnlockMountInfo((int)uEGSS2CMountRide.tid).MountLevel.ToString());
				}
			}
			else if (uEGSS2CMountRide.type == 1)
			{
				if (player.IsHostPlayer())
				{
					UEHostPlayer uEHostPlayer2 = player as UEHostPlayer;
					UEHostUser hostUser = UEGlobal.GetHostUser();
					if (uEHostPlayer2 != null && hostUser != null)
					{
						if (uEHostPlayer2.PrepareFighting)
						{
							hostUser.HostMount.RequestMount(0, uEGSS2CMountRide.mountID);
						}
						else
						{
							uEHostPlayer2.MountPet((uint)uEGSS2CMountRide.mountID, uEGSS2CMountRide.active > 0);
						}
					}
				}
				else
				{
					player.MountPet((uint)uEGSS2CMountRide.mountID, uEGSS2CMountRide.active > 0);
				}
				if (UEGlobal.GetHostMount() != null && UEGlobal.GetHostMount().GetUnlockMountInfo((int)uEGSS2CMountRide.tid) != null)
				{
					UEGrowthyMan.SendUserItemInfo(GROWTHY_USERITEM_CLASS.RIDING, GROWTHY_USERITEM_STATETYPE.DELETE, uEGSS2CMountRide.tid.ToString(), UEGlobal.GetHostMount().GetUnlockMountInfo((int)uEGSS2CMountRide.tid).MountLevel.ToString());
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_Mount_Ride_Invite(UEGSCmd gsCmd)
	{
		UEGSS2CPlyaerBindRideInvite uEGSS2CPlyaerBindRideInvite = (UEGSS2CPlyaerBindRideInvite)gsCmd;
		string playerName = UEGlobal.GetPlayerName(uEGSS2CPlyaerBindRideInvite.who, false);
		if (string.IsNullOrEmpty(playerName))
		{
			UEGlobal.GetSession().RequestPlayerBriefInfo(uEGSS2CPlyaerBindRideInvite.who);
			return 2;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (hostPlayer.Team != null && hostPlayer.Team.GetMemberById(uEGSS2CPlyaerBindRideInvite.who) != null && UEGlobal.GetConfig().GameSet.autoAgreeLeaderInvite)
			{
				UEC2SCmd.MountMultiInviteReply(uEGSS2CPlyaerBindRideInvite.who, 0);
			}
			else
			{
				UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
				if (messageCenter != null)
				{
					string text = string.Format(UEGlobal.GetString("MOUNT_MULTI_OTHER_INVITE_SEND"), playerName);
					UEMessageCenterMan.InviteInfo inviteInfo = new UEMessageCenterMan.InviteInfo();
					inviteInfo.Roleid = uEGSS2CPlyaerBindRideInvite.who;
					inviteInfo.Name = playerName;
					inviteInfo.Desc = text;
					inviteInfo.time = UETimeUtil.GetTime();
					inviteInfo.InvType = UEMessageCenterMan.InviteType.MultiInvite;
					UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlyaerBindRideInvite.who);
					if (player != null)
					{
						inviteInfo.Level = player.Level;
						inviteInfo.Profession = player.Profession;
					}
					messageCenter.AddMessage(text, UEMessageCenterMan.MessageType.Invite, MultiMountInviteCallback, inviteInfo);
				}
			}
		}
		return 0;
	}

	public static void MultiMountInviteCallback(bool b, object obj)
	{
		UEMessageCenterMan.InviteInfo inviteInfo = obj as UEMessageCenterMan.InviteInfo;
		if (inviteInfo != null)
		{
			int agree = ((!b) ? 1 : 0);
			UEC2SCmd.MountMultiInviteReply(inviteInfo.Roleid, agree);
		}
	}

	public static int On_GSCmd_Mount_Ride_Ride_InviteReply(UEGSCmd gsCmd)
	{
		UEGSS2CPlyaerBindRideInviteReply uEGSS2CPlyaerBindRideInviteReply = (UEGSS2CPlyaerBindRideInviteReply)gsCmd;
		if (uEGSS2CPlyaerBindRideInviteReply.param == 0)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_OTHER_INVITE_AGREE"), UEGlobal.GetPlayerName(uEGSS2CPlyaerBindRideInviteReply.who, true)));
		}
		else
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_OTHER_INVITE_REFUSED"), UEGlobal.GetPlayerName(uEGSS2CPlyaerBindRideInviteReply.who, true)));
		}
		return 0;
	}

	public static int On_GSCmd_Mount_Ride_Join(UEGSCmd gsCmd)
	{
		UEGSS2CPlyaerBindRideJoin uEGSS2CPlyaerBindRideJoin = (UEGSS2CPlyaerBindRideJoin)gsCmd;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			hostMount.OnMsgMultiMountJoinRecieve(uEGSS2CPlyaerBindRideJoin.leader, uEGSS2CPlyaerBindRideJoin.member_id, uEGSS2CPlyaerBindRideJoin.bind_pos);
		}
		return 0;
	}

	public static int On_GSCmd_Mount_Ride_Apply(UEGSCmd gsCmd)
	{
		UEGSS2CPlyaerBindRideApply uEGSS2CPlyaerBindRideApply = (UEGSS2CPlyaerBindRideApply)gsCmd;
		string playerName = UEGlobal.GetPlayerName(uEGSS2CPlyaerBindRideApply.who, false);
		if (string.IsNullOrEmpty(playerName))
		{
			UEGlobal.GetSession().RequestPlayerBriefInfo(uEGSS2CPlyaerBindRideApply.who);
			return 2;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (hostPlayer.Team != null && hostPlayer.Team.GetMemberById(uEGSS2CPlyaerBindRideApply.who) != null)
			{
				UEC2SCmd.MountMultiApplyReply(uEGSS2CPlyaerBindRideApply.who, 0);
			}
			else
			{
				UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
				if (messageCenter != null)
				{
					string text = string.Format(UEGlobal.GetString("MOUNT_MULTI_OTHER_REQUEST_SEND"), playerName);
					UEMessageCenterMan.InviteInfo inviteInfo = new UEMessageCenterMan.InviteInfo();
					inviteInfo.Roleid = uEGSS2CPlyaerBindRideApply.who;
					inviteInfo.Name = playerName;
					inviteInfo.Desc = text;
					inviteInfo.time = UETimeUtil.GetTime();
					inviteInfo.InvType = UEMessageCenterMan.InviteType.MultiReQuest;
					UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlyaerBindRideApply.who);
					if (player != null)
					{
						inviteInfo.Level = player.Level;
						inviteInfo.Profession = player.Profession;
					}
					messageCenter.AddMessage(text, UEMessageCenterMan.MessageType.Invite, MultiMountApplyCallback, inviteInfo);
				}
			}
		}
		return 0;
	}

	public static void MultiMountApplyCallback(bool b, object obj)
	{
		UEMessageCenterMan.InviteInfo inviteInfo = obj as UEMessageCenterMan.InviteInfo;
		if (inviteInfo != null)
		{
			int agree = ((!b) ? 1 : 0);
			UEC2SCmd.MountMultiApplyReply(inviteInfo.Roleid, agree);
		}
	}

	public static int On_GSCmd_Mount_Ride_Ride_ApplyReply(UEGSCmd gsCmd)
	{
		UEGSS2CPlyaerBindRideApplyReply uEGSS2CPlyaerBindRideApplyReply = (UEGSS2CPlyaerBindRideApplyReply)gsCmd;
		if (uEGSS2CPlyaerBindRideApplyReply.param == 0)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_OTHER_REQUEST_AGREE"), UEGlobal.GetPlayerName(uEGSS2CPlyaerBindRideApplyReply.who, true)));
		}
		else
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_MULTI_OTHER_REQUEST_REFUSED"), UEGlobal.GetPlayerName(uEGSS2CPlyaerBindRideApplyReply.who, true)));
		}
		return 0;
	}

	public static int On_GSCmd_Mount_Ride_Cancle(UEGSCmd gsCmd)
	{
		UEGSS2CPlyaerBindRideLeave uEGSS2CPlyaerBindRideLeave = (UEGSS2CPlyaerBindRideLeave)gsCmd;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			hostMount.OnMsgMultiMountCancle(uEGSS2CPlyaerBindRideLeave.leader, uEGSS2CPlyaerBindRideLeave.member_id, uEGSS2CPlyaerBindRideLeave.bind_pos);
		}
		return 0;
	}

	public static int On_GSCmd_Player_Reputation(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerReputation uEGSS2CPlayerReputation = (UEGSS2CPlayerReputation)gsCmd;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.Reputation = uEGSS2CPlayerReputation.reputation;
			hostPlayer.ReputationFlag = uEGSS2CPlayerReputation.flag;
		}
		return 0;
	}

	public static int On_GSCmd_Player_Reputation_Change(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerReputationChange uEGSS2CPlayerReputationChange = (UEGSS2CPlayerReputationChange)gsCmd;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (uEGSS2CPlayerReputationChange.new_reputation - hostPlayer.Reputation[uEGSS2CPlayerReputationChange.index] > 0)
			{
				REPUTATION_CONFIG reputationConfig = UEDataUtil.GetReputationConfig();
				if (reputationConfig != null)
				{
					REPUTATION_CONFIG.ReputaionData reputaionData = reputationConfig.reputation_data[uEGSS2CPlayerReputationChange.index];
					if (reputaionData.repu_isopen_tip)
					{
						string iconName = UIUtility.GetIconName(reputaionData.repu_icon);
						if (!string.IsNullOrEmpty(iconName))
						{
							DlgTipMan dlgTipMan = UEGlobal.GetUIMan().OpenDialog<DlgTipMan>();
							if (dlgTipMan != null)
							{
								dlgTipMan.ShowReputationTip(uEGSS2CPlayerReputationChange.new_reputation - hostPlayer.Reputation[uEGSS2CPlayerReputationChange.index], iconName);
							}
						}
					}
				}
			}
			hostPlayer.Reputation[uEGSS2CPlayerReputationChange.index] = uEGSS2CPlayerReputationChange.new_reputation;
		}
		if (uEGSS2CPlayerReputationChange.index == 62 && uEGSS2CPlayerReputationChange.new_reputation == 3)
		{
			DlgSwitchProf dlgSwitchProf = UEGlobal.GetUIMan().OpenDialog<DlgSwitchProf>();
			if (dlgSwitchProf != null)
			{
				dlgSwitchProf.ShowTip();
			}
		}
		return 0;
	}

	public static int On_GSCmd_HOST_ENTER_SANCTUARY(UEGSCmd gsCmd)
	{
		UEGSS2CHostEnterSanctuary uEGSS2CHostEnterSanctuary = (UEGSS2CHostEnterSanctuary)gsCmd;
		if (UEGlobal.GetCurWorld() != null && uEGSS2CHostEnterSanctuary.instancesId != UEGlobal.GetCurWorld().InstanceID)
		{
			return 2;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.InSanctuary = true;
			DlgLoading dialog = UEGlobal.GetUIMan().GetDialog<DlgLoading>();
			if (dialog != null && dialog.IsShow())
			{
				return 2;
			}
			DlgSceneOpen dialog2 = UEGlobal.GetUIMan().GetDialog<DlgSceneOpen>();
			if (dialog2 != null && dialog2.IsShow())
			{
				return 2;
			}
			if (hostPlayer.Level >= 30)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOST_IN_SANCTUARY"));
			}
		}
		return 0;
	}

	public static int On_GSCmd_HOST_LEAVE_SANCTUARY(UEGSCmd gsCmd)
	{
		UEGSS2CHostLeaveSanctuary uEGSS2CHostLeaveSanctuary = (UEGSS2CHostLeaveSanctuary)gsCmd;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.InSanctuary = false;
			DlgLoading dialog = UEGlobal.GetUIMan().GetDialog<DlgLoading>();
			if (dialog != null && dialog.IsShow())
			{
				return 2;
			}
			DlgSceneOpen dialog2 = UEGlobal.GetUIMan().GetDialog<DlgSceneOpen>();
			if (dialog2 != null && dialog2.IsShow())
			{
				return 2;
			}
			if (hostPlayer.Level >= 30)
			{
				if (hostPlayer.InFreePVP)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("IN_PVP_MODEL_FREE"));
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HOST_OUT_SANCTUARY"));
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_VITAL_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CVitalInfo uEGSS2CVitalInfo = gsCmd as UEGSS2CVitalInfo;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return 1;
		}
		if (uEGSS2CVitalInfo.reason == 6)
		{
			string msg = string.Format(UEGlobal.GetString("CLEAR_FATIGUE_SUCCESS"), hostTreasure.CurVital - uEGSS2CVitalInfo.vital);
			UEGlobal.ShowNotify(msg);
			UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.SYSTEM, -1L, null, 0, 0, null, -1L);
		}
		if (uEGSS2CVitalInfo.reason == 7)
		{
			string msg2 = string.Format(UEGlobal.GetString("HOME_INTERACTION_GET_VITAL"), uEGSS2CVitalInfo.vital - hostTreasure.CurVital);
			UEGlobal.ShowNotify(msg2);
			UEGlobal.AddChatMessage(msg2, UENetDef.ChatChannel.SYSTEM, -1L, null, 0, 0, null, -1L);
			DlgFurnitureExit dlgFurnitureExit = UEGlobal.GetUIMan().OpenDialog<DlgFurnitureExit>();
			if (dlgFurnitureExit != null)
			{
				dlgFurnitureExit.PlayAddVitalAction();
			}
		}
		hostTreasure.CurVital = uEGSS2CVitalInfo.vital;
		hostTreasure.VitalBuyTimes = uEGSS2CVitalInfo.times_today;
		DlgStrengthPoint dialog = UEGlobal.GetUIMan().GetDialog<DlgStrengthPoint>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.SetVital(uEGSS2CVitalInfo.vital, uEGSS2CVitalInfo.times_today, uEGSS2CVitalInfo.delta, uEGSS2CVitalInfo.reason);
		}
		DlgDungeon dialog2 = UEGlobal.GetUIMan().GetDialog<DlgDungeon>();
		if (dialog2 != null)
		{
			dialog2._vitalLabel.text = UEGlobal.GetHostTreasure().GetVitalStr();
		}
		DlgMidas dialog3 = UEGlobal.GetUIMan().GetDialog<DlgMidas>();
		if (dialog3 != null)
		{
			dialog3.DisplayVital();
		}
		return 0;
	}

	public static int On_GSCmd_HOST_BIND_CASH(UEGSCmd gsCmd)
	{
		UEGSS2CHostBindCash uEGSS2CHostBindCash = gsCmd as UEGSS2CHostBindCash;
		return _HOST_BIND_CASH(uEGSS2CHostBindCash.amount);
	}

	public static int On_GSCmd_GET_OWN_BIND_CASH(UEGSCmd gsCmd)
	{
		UEGSS2CGetOwnbindCash uEGSS2CGetOwnbindCash = gsCmd as UEGSS2CGetOwnbindCash;
		return _HOST_BIND_CASH(uEGSS2CGetOwnbindCash.bind_cash);
	}

	private static int _HOST_BIND_CASH(int bindCash)
	{
		long num = 0L;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return 2;
		}
		if (hostTreasure.BindCash >= 0)
		{
			num = bindCash - hostTreasure.BindCash;
		}
		hostTreasure.BindCash = bindCash;
		if (num > 0)
		{
			DlgTipMan dlgTipMan = UEGlobal.GetUIMan().OpenDialog<DlgTipMan>();
			if (dlgTipMan != null)
			{
				dlgTipMan.ShowBindCashTip(num);
			}
		}
		return 0;
	}

	public static int On_GSCmd_HOST_CASH(UEGSCmd gsCmd)
	{
		UEGSS2CHostCash uEGSS2CHostCash = gsCmd as UEGSS2CHostCash;
		long num = 0L;
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return 2;
		}
		if (hostTreasure.Cash >= 0)
		{
			num = uEGSS2CHostCash.amount - hostTreasure.Cash;
		}
		hostTreasure.Cash = uEGSS2CHostCash.amount;
		if (num > 0)
		{
			DlgTipMan dlgTipMan = UEGlobal.GetUIMan().OpenDialog<DlgTipMan>();
			if (dlgTipMan != null)
			{
				dlgTipMan.ShowCashTip(num);
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_ACCOUNT_REPUTATION(UEGSCmd gsCmd)
	{
		UEGSS2CAccountReputation uEGSS2CAccountReputation = gsCmd as UEGSS2CAccountReputation;
		return 0;
	}

	public static int On_GSCmd_PLAYER_CHANGE_ACCOUNT_REPUTATION(UEGSCmd gsCmd)
	{
		UEGSS2CAccountReputationChange uEGSS2CAccountReputationChange = gsCmd as UEGSS2CAccountReputationChange;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.Reputation[uEGSS2CAccountReputationChange.index] = uEGSS2CAccountReputationChange.new_reputation;
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_SET_FORCE_ATTACK_RE(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerSetForceAttackRe uEGSS2CPlayerSetForceAttackRe = gsCmd as UEGSS2CPlayerSetForceAttackRe;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.SetPkMask(uEGSS2CPlayerSetForceAttackRe.froce_attack);
		}
		DlgHostInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgHostInfo>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshPVPModel();
		}
		return 0;
	}

	public static int On_GSCmd_Host_Resurrect_Info(UEGSCmd gsCmd)
	{
		UEGSS2CHostResurrectInfo uEGSS2CHostResurrectInfo = gsCmd as UEGSS2CHostResurrectInfo;
		DlgRevive dlgRevive = UEGlobal.GetUIMan().OpenDialog<DlgRevive>();
		if (dlgRevive != null)
		{
			dlgRevive.SetTimes(uEGSS2CHostResurrectInfo.dead_count, uEGSS2CHostResurrectInfo.resurrect_delay, uEGSS2CHostResurrectInfo.instance_reborn_times);
		}
		return 0;
	}

	public static int On_GSCmd_HOST_OFFLINE_ARENA_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CPvpLadderChallengeData uEGSS2CPvpLadderChallengeData = gsCmd as UEGSS2CPvpLadderChallengeData;
		DlgArenaOffLine dialog = UEGlobal.GetUIMan().GetDialog<DlgArenaOffLine>();
		if (dialog != null)
		{
			dialog.RefreshChallengeTimes(uEGSS2CPvpLadderChallengeData.challenge_avaible, uEGSS2CPvpLadderChallengeData.charge_count, uEGSS2CPvpLadderChallengeData.challenge_count);
		}
		return 0;
	}

	public static int On_GSCmd_HOST_OFFLINE_ARENA_OPEN(UEGSCmd gsCmd)
	{
		UEGSS2CPvpladderCombatOpen uEGSS2CPvpladderCombatOpen = gsCmd as UEGSS2CPvpladderCombatOpen;
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null)
		{
			dungeon.CountDownTime = (uint)uEGSS2CPvpladderCombatOpen.open_duration;
		}
		DlgArenaStart dialog = UEGlobal.GetUIMan().GetDialog<DlgArenaStart>();
		if (dialog != null)
		{
			dialog.Close();
		}
		return 0;
	}

	public static int On_GSCmd_Enable_Free_Pvp_Model(UEGSCmd gsCmd)
	{
		UEGSS2CENABLE_FREE_PVP_MODE uEGSS2CENABLE_FREE_PVP_MODE = gsCmd as UEGSS2CENABLE_FREE_PVP_MODE;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.InFreePVP = uEGSS2CENABLE_FREE_PVP_MODE.isFreePvp;
		}
		return 0;
	}

	public static int On_GSCmd_INSTANCE_EVA_TIMEOUT(UEGSCmd gsCmd)
	{
		DlgInstanceTime dialog = UEGlobal.GetUIMan().GetDialog<DlgInstanceTime>();
		if (dialog != null)
		{
			dialog.FastTimeout();
		}
		return 0;
	}

	public static int On_GSCmd_FAST_SHOPPING_RE(UEGSCmd gsCmd)
	{
		DlgGeneralItemBuy dialog = UEGlobal.GetUIMan().GetDialog<DlgGeneralItemBuy>();
		if (dialog != null)
		{
			dialog.BuySucceed();
		}
		return 0;
	}

	public static int On_GSCmd_ITEM_TO_MONEY(UEGSCmd gsCmd)
	{
		UEGSS2CItemToMoney uEGSS2CItemToMoney = gsCmd as UEGSS2CItemToMoney;
		if (uEGSS2CItemToMoney != null)
		{
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null)
			{
				hostTreasure.MoneyDeal(uEGSS2CItemToMoney.money);
			}
			string msg = string.Format(UEGlobal.GetString("ITEM_HOVER_SELL_RESULT"), UEDataUtil.GetItemName(uEGSS2CItemToMoney.tid), uEGSS2CItemToMoney.count, uEGSS2CItemToMoney.money);
			UEGlobal.ShowNotify(msg, DlgTipMan.MessageType.SUCCES);
		}
		return 0;
	}

	public static int On_GSCmd_WING_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CWingInfo uEGSS2CWingInfo = (UEGSS2CWingInfo)gsCmd;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostUser != null && hostPlayer != null)
		{
			hostPlayer.SetWing((uint)uEGSS2CWingInfo.wingID, hostPlayer.ChangedShapeConf);
			hostUser.HostWing.SetWingInfo(uEGSS2CWingInfo);
		}
		return 0;
	}

	public static int On_GSCmd_WING_TRAIN_RE(UEGSCmd gsCmd)
	{
		UEGSS2CWingTrain_Re upgradeInfo = (UEGSS2CWingTrain_Re)gsCmd;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null)
		{
			hostUser.HostWing.SetUpgradeInfo(upgradeInfo);
		}
		return 0;
	}

	public static int On_GSCmd_WING_UPGRADE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CWingUpgrade_Re breakInfo = (UEGSS2CWingUpgrade_Re)gsCmd;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null)
		{
			hostUser.HostWing.SetBreakInfo(breakInfo);
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_WING(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerWing uEGSS2CPlayerWing = (UEGSS2CPlayerWing)gsCmd;
		UEPlayer player = UEGlobal.GetPlayer(uEGSS2CPlayerWing.tid);
		if (player != null)
		{
			player.SetWing((uint)uEGSS2CPlayerWing.wingID, player.ChangedShapeConf);
			DlgWing dialog = UEGlobal.GetUIMan().GetDialog<DlgWing>();
			if (dialog != null)
			{
				dialog.UpdateLeftScroll();
			}
			DlgWingRefinement dialog2 = UEGlobal.GetUIMan().GetDialog<DlgWingRefinement>();
			if (dialog2 != null)
			{
				dialog2.UpdateLeftScroll();
			}
		}
		return 0;
	}

	public static int On_GSCmd_WING_TIME_LIMIT_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CWing_Time_Limit_Active wingTimeLimitActiveInfo = (UEGSS2CWing_Time_Limit_Active)gsCmd;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostUser != null && hostPlayer != null)
		{
			hostUser.HostWing.SetWingTimeLimitActiveInfo(wingTimeLimitActiveInfo);
		}
		return 0;
	}

	public static int On_GsCmd_WINGQUENCH_RE(UEGSCmd gsCmd)
	{
		UEGSS2CWingQuenchRe uEGSS2CWingQuenchRe = gsCmd as UEGSS2CWingQuenchRe;
		if (uEGSS2CWingQuenchRe != null)
		{
			if (uEGSS2CWingQuenchRe.success == 2)
			{
				UEHostWing hostWing = UEGlobal.GetHostUser().HostWing;
				if (hostWing != null)
				{
					hostWing.SetUnSavedQuenchingResult(uEGSS2CWingQuenchRe);
				}
			}
			else
			{
				DlgWingRefinement dialog = UIManager.Instance.GetDialog<DlgWingRefinement>();
				if (dialog != null)
				{
					dialog.OnWingQuenchReCmd(uEGSS2CWingQuenchRe);
				}
			}
		}
		return 0;
	}

	public static int On_GsCmd_WINGQUENCH_RESULT_CONFIRM_RE(UEGSCmd gsCmd)
	{
		UEGSS2CWingQuenchResultConfirmRe uEGSS2CWingQuenchResultConfirmRe = gsCmd as UEGSS2CWingQuenchResultConfirmRe;
		if (uEGSS2CWingQuenchResultConfirmRe != null)
		{
			UEHostWing hostWing = UEGlobal.GetHostUser().HostWing;
			if (hostWing != null)
			{
				hostWing.OnConfirmResult(uEGSS2CWingQuenchResultConfirmRe);
			}
			DlgWingRefinement dialog = UIManager.Instance.GetDialog<DlgWingRefinement>();
			if (dialog != null)
			{
				dialog.OnWingQuenchResultConfirmCmd(uEGSS2CWingQuenchResultConfirmRe);
			}
		}
		return 0;
	}

	private static int On_GSCmd_LONG_COOLDONW_DATA(UEGSCmd gsCmd)
	{
		UEGSS2CLongCoolDown cmd = gsCmd as UEGSS2CLongCoolDown;
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan != null)
		{
			coolTimeMan.MsgLongCoolDownData(cmd);
		}
		DlgExchangeRandom dialog = UEGlobal.GetUIMan().GetDialog<DlgExchangeRandom>();
		if (dialog != null)
		{
			dialog.Refresh(true);
		}
		return 0;
	}

	private static int On_GSCmd_SET_LONG_COOLDOWN(UEGSCmd gsCmd)
	{
		UEGSS2CSetLongCoolDown longCoolDown = gsCmd as UEGSS2CSetLongCoolDown;
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan != null)
		{
			coolTimeMan.SetLongCoolDown(longCoolDown);
		}
		DlgExchange dialog = UEGlobal.GetUIMan().GetDialog<DlgExchange>();
		if (dialog != null)
		{
			dialog.Refresh();
		}
		DlgExchangeRandom dialog2 = UEGlobal.GetUIMan().GetDialog<DlgExchangeRandom>();
		if (dialog2 != null)
		{
			dialog2.Refresh(true);
		}
		return 0;
	}

	private static int On_GSCmd_FATIGUE_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CFatigueInfo uEGSS2CFatigueInfo = gsCmd as UEGSS2CFatigueInfo;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return 2;
		}
		hostPlayer.Fatigue = uEGSS2CFatigueInfo.fatigue;
		hostPlayer.FatigueClearTimes = uEGSS2CFatigueInfo.clear_times;
		UERobot robot = UEGlobal.GetRobot();
		if (robot != null && UEGlobal.GetConfig().GameSet.autoFatigueClear && robot.IsRunning() && UEPlayerUtil.GetFatigueLevel(hostPlayer.Fatigue) >= 2)
		{
			VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
			FATIGUE_CONFIG fatigueConfig = UEDataUtil.GetFatigueConfig();
			if (vipConfig == null || fatigueConfig == null)
			{
				return 0;
			}
			int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
			if (num >= 6 && hostPlayer.FatigueClearTimes < vipConfig.level_conf[num].max_fatigue_clear_times)
			{
				int num2 = fatigueConfig.clear_times_cost_vital[hostPlayer.FatigueClearTimes];
				UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
				if (hostTreasure == null)
				{
					return 0;
				}
				if (hostTreasure.CurVital > num2)
				{
					UEC2SCmd.CmdClearFatigue();
				}
			}
		}
		return 0;
	}

	private static int On_GSCmd_INLAY_GEM_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CGemInlayResult uEGSS2CGemInlayResult = gsCmd as UEGSS2CGemInlayResult;
		if (uEGSS2CGemInlayResult.result != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CGemInlayResult.result));
			return 0;
		}
		DlgGemInlay dialog = UEGlobal.GetUIMan().GetDialog<DlgGemInlay>();
		if (dialog != null)
		{
			dialog.InlayResult((int)uEGSS2CGemInlayResult.index, (int)uEGSS2CGemInlayResult.gem_Index, uEGSS2CGemInlayResult.slot);
		}
		return 0;
	}

	private static int On_GSCmd_REMOVE_GEM_REUSLT(UEGSCmd gsCmd)
	{
		UEGSS2CGemRemoveResult uEGSS2CGemRemoveResult = gsCmd as UEGSS2CGemRemoveResult;
		if (uEGSS2CGemRemoveResult.result != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CGemRemoveResult.result));
			return 0;
		}
		DlgGemInlay dialog = UEGlobal.GetUIMan().GetDialog<DlgGemInlay>();
		if (dialog != null)
		{
			dialog.UnlayResult((int)uEGSS2CGemRemoveResult.index, uEGSS2CGemRemoveResult.slot, uEGSS2CGemRemoveResult.packSlot);
		}
		return 0;
	}

	private static int On_GSCmd_COMPOSE_GEM_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CGemComposeResult uEGSS2CGemComposeResult = gsCmd as UEGSS2CGemComposeResult;
		if (uEGSS2CGemComposeResult.result != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CGemComposeResult.result));
			return 0;
		}
		DlgGemCompose dialog = UEGlobal.GetUIMan().GetDialog<DlgGemCompose>();
		if (dialog != null)
		{
			dialog.ComposeResult();
		}
		return 0;
	}

	private static int On_GSCmd_REFINE_RESULT(UEGSCmd gsCmd)
	{
		UEGSS2CRefineResult uEGSS2CRefineResult = gsCmd as UEGSS2CRefineResult;
		if (uEGSS2CRefineResult.result != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CRefineResult.result));
			return 0;
		}
		DlgGemSlotRefine dialog = UEGlobal.GetUIMan().GetDialog<DlgGemSlotRefine>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefineResult(uEGSS2CRefineResult);
		}
		DlgEquipPolish dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquipPolish>();
		if (dialog2 != null && dialog2.IsShow())
		{
			dialog2.RefineResult(uEGSS2CRefineResult);
		}
		return 0;
	}

	private static int On_GSCmd_Player_Be_Healed(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerBeHealed uEGSS2CPlayerBeHealed = gsCmd as UEGSS2CPlayerBeHealed;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.Healed(uEGSS2CPlayerBeHealed.healer, uEGSS2CPlayerBeHealed.heal_life);
		}
		return 0;
	}

	private static int On_GSCmd_Notify_Healer(UEGSCmd gsCmd)
	{
		UEGSS2CNotifyHealer uEGSS2CNotifyHealer = gsCmd as UEGSS2CNotifyHealer;
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(uEGSS2CNotifyHealer.who);
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		if (elsePlayer != null)
		{
			elsePlayer.Healed(hostPlayerID, uEGSS2CNotifyHealer.heal_life);
		}
		return 0;
	}

	private static int On_GSCmd_Object_Is_Invalid(UEGSCmd gsCmd)
	{
		UEGSS2CObjectIsInvalid uEGSS2CObjectIsInvalid = gsCmd as UEGSS2CObjectIsInvalid;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.GetSelTarget() == uEGSS2CObjectIsInvalid.target)
		{
			hostPlayer.UNSelectTarget();
		}
		return 0;
	}

	private static int On_GSCmd_Scene_Var_Update(UEGSCmd gsCmd)
	{
		UEGSS2CSceneVarUpdate uEGSS2CSceneVarUpdate = gsCmd as UEGSS2CSceneVarUpdate;
		if (uEGSS2CSceneVarUpdate != null)
		{
			UEWorld curWorld = UEGlobal.GetCurWorld();
			if (curWorld != null)
			{
				bool flag = false;
				Dictionary<int, int>.Enumerator enumerator = uEGSS2CSceneVarUpdate.data.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (curWorld.sceneVarInfo.ContainsKey(enumerator.Current.Key))
					{
						if (curWorld.sceneVarInfo[enumerator.Current.Key] != enumerator.Current.Value)
						{
							flag = true;
							curWorld.sceneVarInfo[enumerator.Current.Key] = enumerator.Current.Value;
						}
					}
					else
					{
						flag = true;
						curWorld.sceneVarInfo.Add(enumerator.Current.Key, enumerator.Current.Value);
					}
				}
				if (flag)
				{
					DlgMainTask dialog = UEGlobal.GetUIMan().GetDialog<DlgMainTask>();
					if (dialog != null)
					{
						dialog.RefreshSceneVarData();
					}
					if (UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR && UEGlobal.GetChaorsWarMan() != null)
					{
						UEGlobal.GetChaorsWarMan().SetSaveArean(enumerator.Current.Value);
					}
					DlgCampSituation dialog2 = UEGlobal.GetUIMan().GetDialog<DlgCampSituation>();
					if (dialog2 != null)
					{
						dialog2.RefreshSceneVarData();
					}
				}
			}
		}
		return 0;
	}

	private static int On_GSCmd_Receive_Flowers(UEGSCmd gsCmd)
	{
		UEGSS2CReceiveFlowers uEGSS2CReceiveFlowers = gsCmd as UEGSS2CReceiveFlowers;
		if (uEGSS2CReceiveFlowers != null)
		{
			if (UEGlobal.GetHostPlayer() != null)
			{
				UEGlobal.GetHostPlayer().Flowers = (uint)uEGSS2CReceiveFlowers.total_flowers;
			}
			DlgFlowerReceive dlgFlowerReceive = SamClientSettings.DisableRoseEffect ? null : UEGlobal.GetUIMan().OpenDialog<DlgFlowerReceive>();
			if (dlgFlowerReceive != null)
			{
				dlgFlowerReceive.SetData(uEGSS2CReceiveFlowers.recv_flowers, uEGSS2CReceiveFlowers.sender_name);
				dlgFlowerReceive.ShowTip(true);
				dlgFlowerReceive.PlayEffect(uEGSS2CReceiveFlowers.recv_flowers);
			}
			DlgTipMan dlgTipMan = UEGlobal.GetUIMan().OpenDialog<DlgTipMan>();
			if (dlgTipMan != null)
			{
				dlgTipMan.ShowFlowerTip(string.Format(UEGlobal.GetString("SEND_FLOWER_RECEIVE_SUCCESS"), uEGSS2CReceiveFlowers.sender_name, uEGSS2CReceiveFlowers.recv_flowers));
			}
		}
		return 0;
	}

	private static int On_GSCmd_Compensate_Exp_Info(UEGSCmd gsCmd)
	{
		UEGSS2CCompensateExpInfo uEGSS2CCompensateExpInfo = gsCmd as UEGSS2CCompensateExpInfo;
		if (uEGSS2CCompensateExpInfo != null)
		{
			UEExpCompensationMan expCompensation = UEGlobal.GetExpCompensation();
			if (expCompensation != null)
			{
				expCompensation.ExpCompensationComming(uEGSS2CCompensateExpInfo);
			}
		}
		return 0;
	}

	private static int On_GSCmd_Spare_Blood_Skills(UEGSCmd gsCmd)
	{
		UEGSS2CSpareBloodSkills uEGSS2CSpareBloodSkills = gsCmd as UEGSS2CSpareBloodSkills;
		if (uEGSS2CSpareBloodSkills != null)
		{
			UESkillBloodMan skillBloodMan = UEGlobal.GetSkillBloodMan();
			if (skillBloodMan != null)
			{
				skillBloodMan.InitSpareSkill(uEGSS2CSpareBloodSkills.data);
			}
			DlgSkillBlood dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillBlood>();
			if (dialog != null)
			{
				dialog.UpdateShow();
			}
		}
		return 0;
	}

	private static int On_GsCmd_GAIN_LEAGUE_SKILL_ITEM_RE(UEGSCmd gsCmd)
	{
		UEGSS2CGainLeagueSkillItemRe uEGSS2CGainLeagueSkillItemRe = gsCmd as UEGSS2CGainLeagueSkillItemRe;
		if (uEGSS2CGainLeagueSkillItemRe != null)
		{
			GS_ERROR res = (GS_ERROR)uEGSS2CGainLeagueSkillItemRe.res;
			if (res != GS_ERROR.ERR_SUCCESS)
			{
				UEGlobal.NotifyGSError(res);
				return 0;
			}
		}
		return 0;
	}

	private static int On_GsCmd_GET_LEAGUE_SKILL_ITEM_INFO_RE(UEGSCmd gsCmd)
	{
		UEGSS2CGetLeagueSkillItemInfoRe uEGSS2CGetLeagueSkillItemInfoRe = gsCmd as UEGSS2CGetLeagueSkillItemInfoRe;
		if (uEGSS2CGetLeagueSkillItemInfoRe != null && UEGlobal.GetSkillLeagueMan() != null)
		{
			UEGlobal.GetSkillLeagueMan().HasGetLeagueAward = uEGSS2CGetLeagueSkillItemInfoRe.res != 0;
			UEGlobal.GetSkillLeagueMan().GetAwardLeagueCaste = (LEAGUE_CASTES)uEGSS2CGetLeagueSkillItemInfoRe.caste;
			UEGlobal.GetSkillLeagueMan().GetCurDayLeagueCaste = (LEAGUE_CASTES)uEGSS2CGetLeagueSkillItemInfoRe.caste_cur_day;
			UEGlobal.GetSkillLeagueMan().GetCurDayLeagueId = uEGSS2CGetLeagueSkillItemInfoRe.league_cur_day;
			DlgLeagueWelfare dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueWelfare>();
			if (dialog != null)
			{
				dialog.Refresh();
			}
		}
		return 0;
	}

	private static int On_GsCmd_OFFLINE_ROBOT_RE(UEGSCmd gsCmd)
	{
		UEGSS2COfflineRobot uEGSS2COfflineRobot = gsCmd as UEGSS2COfflineRobot;
		if (uEGSS2COfflineRobot != null)
		{
			if (uEGSS2COfflineRobot.retcode != 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2COfflineRobot.retcode));
				return 0;
			}
			UEGlobal.LogOut(UENetDef.LOGOUT_TYPE.LOGOUT_FULL, true);
		}
		return 0;
	}

	private static int On_GsCmd_EXCHANGE_LIMIT_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CExchangeLimitItemInfo uEGSS2CExchangeLimitItemInfo = gsCmd as UEGSS2CExchangeLimitItemInfo;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (uEGSS2CExchangeLimitItemInfo != null && hostUser != null && hostUser.ExchangeLimitMan != null)
		{
			hostUser.ExchangeLimitMan.On_GSCmd_Daily_Exchange_Limit_DATA(uEGSS2CExchangeLimitItemInfo);
		}
		return 0;
	}

	private static int On_GsCmd_MountEquipSlotCultivate_RE(UEGSCmd gsCmd)
	{
		UEGSS2CMountEquipSlotCultivateRe uEGSS2CMountEquipSlotCultivateRe = gsCmd as UEGSS2CMountEquipSlotCultivateRe;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (uEGSS2CMountEquipSlotCultivateRe != null && hostMount != null)
		{
			DlgMountSealUpgrade.SlotUpgradeResult result = hostMount.OnMsgMountSlotUpgrade(uEGSS2CMountEquipSlotCultivateRe);
			DlgMountSealUpgrade dialog = UIManager.Instance.GetDialog<DlgMountSealUpgrade>();
			if (dialog != null)
			{
				dialog.OnSlotUpgradeMsg(result, uEGSS2CMountEquipSlotCultivateRe);
			}
		}
		return 0;
	}

	private static int On_GsCmd_AwakeInfo_RE(UEGSCmd gscmd)
	{
		UEGSS2CAwakeInfo_Re uEGSS2CAwakeInfo_Re = gscmd as UEGSS2CAwakeInfo_Re;
		UEHostLuckyAwake luckyAwakeMan = UEGlobal.GetHostUser().LuckyAwakeMan;
		if (luckyAwakeMan != null)
		{
			luckyAwakeMan.AwakeInfoList().Clear();
			for (int i = 0; i < uEGSS2CAwakeInfo_Re.size; i++)
			{
				luckyAwakeMan.AddAwakeInfo(uEGSS2CAwakeInfo_Re.infos[i].lucky_id, uEGSS2CAwakeInfo_Re.infos[i].star, uEGSS2CAwakeInfo_Re.infos[i].advance);
			}
		}
		return 0;
	}

	private static int On_GsCmd_AwakeLucky_RE(UEGSCmd gscmd)
	{
		UEGSS2CAwakeLucky_Re uEGSS2CAwakeLucky_Re = gscmd as UEGSS2CAwakeLucky_Re;
		GS_ERROR retCode = (GS_ERROR)uEGSS2CAwakeLucky_Re.retCode;
		if (retCode != GS_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyGSError(retCode);
			return 0;
		}
		UEHostLuckyAwake luckyAwakeMan = UEGlobal.GetHostUser().LuckyAwakeMan;
		if (luckyAwakeMan != null)
		{
			luckyAwakeMan.AddAwakeInfo(uEGSS2CAwakeLucky_Re.luckyID, 0, 1);
		}
		DlgAwakeInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgAwakeInfo>();
		if (dialog != null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LUCKY_AWAKE_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
			dialog.UpdateView();
		}
		return 0;
	}

	private static int On_GsCmd_AwakeStar_RE(UEGSCmd gscmd)
	{
		UEGSS2CAwakeStar_Re uEGSS2CAwakeStar_Re = gscmd as UEGSS2CAwakeStar_Re;
		GS_ERROR retCode = (GS_ERROR)uEGSS2CAwakeStar_Re.retCode;
		if (retCode != GS_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyGSError(retCode);
			return 0;
		}
		UEHostLuckyAwake luckyAwakeMan = UEGlobal.GetHostUser().LuckyAwakeMan;
		if (luckyAwakeMan != null)
		{
			luckyAwakeMan.StarUp(uEGSS2CAwakeStar_Re.luckyID, uEGSS2CAwakeStar_Re.star);
		}
		DlgAwakeStar dialog = UEGlobal.GetUIMan().GetDialog<DlgAwakeStar>();
		if (dialog != null)
		{
			dialog.UpdateView();
			UEGlobal.ShowNotify(UEGlobal.GetString("AWAKE_STAR_SUCCESS"), DlgTipMan.MessageType.SUCCES);
		}
		return 0;
	}

	private static int On_GsCmd_AwakeAdvance_RE(UEGSCmd gscmd)
	{
		UEGSS2CAwakeAdvance_Re uEGSS2CAwakeAdvance_Re = gscmd as UEGSS2CAwakeAdvance_Re;
		GS_ERROR retCode = (GS_ERROR)uEGSS2CAwakeAdvance_Re.retCode;
		if (retCode != GS_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyGSError(retCode);
			return 0;
		}
		UEHostLuckyAwake luckyAwakeMan = UEGlobal.GetHostUser().LuckyAwakeMan;
		if (luckyAwakeMan != null)
		{
			luckyAwakeMan.Advance(uEGSS2CAwakeAdvance_Re.luckyID, uEGSS2CAwakeAdvance_Re.advance);
		}
		DlgAwakeAdvance dialog = UEGlobal.GetUIMan().GetDialog<DlgAwakeAdvance>();
		if (dialog != null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LUCKY_ADVANCE_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
			dialog.Close();
		}
		return 0;
	}

	private static int On_GsCmd_HostSwitchProf_RE(UEGSCmd gsCmd)
	{
		UEGSS2CSwitchProf_Re uEGSS2CSwitchProf_Re = gsCmd as UEGSS2CSwitchProf_Re;
		if (uEGSS2CSwitchProf_Re != null)
		{
			DlgChangeProfession dialog = UEGlobal.GetUIMan().GetDialog<DlgChangeProfession>();
			if (dialog != null)
			{
				dialog.OnChangeProfCmdRe(uEGSS2CSwitchProf_Re);
			}
		}
		return 0;
	}

	private static int On_GsCmd_GemConvert_RE(UEGSCmd gsCmd)
	{
		UEGSS2CGemConvert_Re uEGSS2CGemConvert_Re = gsCmd as UEGSS2CGemConvert_Re;
		if (uEGSS2CGemConvert_Re != null)
		{
			DlgGemChange dialog = UEGlobal.GetUIMan().GetDialog<DlgGemChange>();
			if (dialog != null)
			{
				dialog.OnGemChangeCmdRe(uEGSS2CGemConvert_Re);
			}
		}
		return 0;
	}

	private static int On_GsCmd_HorcruxLatticeInfo_RE(UEGSCmd gsCmd)
	{
		UEGSS2CHorcruxLatticeInfo uEGSS2CHorcruxLatticeInfo = gsCmd as UEGSS2CHorcruxLatticeInfo;
		if (uEGSS2CHorcruxLatticeInfo != null)
		{
			UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
			if (hostHorcruxLatticeMan != null)
			{
				hostHorcruxLatticeMan.HorcruxLatticeInfoRe(uEGSS2CHorcruxLatticeInfo);
			}
		}
		return 0;
	}

	private static int On_GsCmd_HorcruxLattice_RE(UEGSCmd gsCmd)
	{
		UEGSS2CHorcruxLattice_Re uEGSS2CHorcruxLattice_Re = gsCmd as UEGSS2CHorcruxLattice_Re;
		GS_ERROR retcode = (GS_ERROR)uEGSS2CHorcruxLattice_Re.retcode;
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan != null)
		{
			if (uEGSS2CHorcruxLattice_Re.op_type == 1)
			{
				hostHorcruxLatticeMan.HorcruxLatticeRe_unlock(uEGSS2CHorcruxLattice_Re);
				UIManager uIMan = UEGlobal.GetUIMan();
				if (uIMan != null)
				{
					DlgHorcruxLattice dialog = uIMan.GetDialog<DlgHorcruxLattice>();
					if (dialog != null)
					{
						dialog.play_node_unlock_tween(uEGSS2CHorcruxLattice_Re.node_id);
					}
				}
				UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_LATTICE_NODE_UNLOCK_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
			}
			else if (uEGSS2CHorcruxLattice_Re.op_type == 2)
			{
				if (uEGSS2CHorcruxLattice_Re.retcode == 0)
				{
					hostHorcruxLatticeMan.HorcruxLatticeRe_powerup(uEGSS2CHorcruxLattice_Re);
					UIManager uIMan2 = UEGlobal.GetUIMan();
					if (uIMan2 != null)
					{
						DlgHorcruxLattice dialog2 = uIMan2.GetDialog<DlgHorcruxLattice>();
						if (dialog2 != null)
						{
							dialog2.play_node_upgrade_tween(uEGSS2CHorcruxLattice_Re.node_id);
						}
					}
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_LATTICE_NODE_UPGRADE_FAILED"));
					hostHorcruxLatticeMan.HorcruxLatticeRe_powerup(uEGSS2CHorcruxLattice_Re);
				}
			}
			else if (uEGSS2CHorcruxLattice_Re.op_type == 3)
			{
				hostHorcruxLatticeMan.HorcruxLatticeRe_washedge(uEGSS2CHorcruxLattice_Re);
				UIManager uIMan3 = UEGlobal.GetUIMan();
				if (uIMan3 != null)
				{
					DlgHorcruxLattice dialog3 = uIMan3.GetDialog<DlgHorcruxLattice>();
					if (dialog3 != null)
					{
						dialog3.play_wash_edge_tween(uEGSS2CHorcruxLattice_Re.node_id);
					}
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_HOST_MEDAL_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CGetHostMedalInfo uEGSS2CGetHostMedalInfo = gsCmd as UEGSS2CGetHostMedalInfo;
		UEMilitaryTitleMan militaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (militaryTitleMan != null)
		{
			militaryTitleMan.OnMsgHostMedalInfo(uEGSS2CGetHostMedalInfo.title_big_level, uEGSS2CGetHostMedalInfo.title_small_level, uEGSS2CGetHostMedalInfo.hostMedalInfo);
		}
		return 0;
	}

	public static int On_GSCmd_MILITARY_TITLE_UPGRADE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CMilitaryTitleUpgradeRe uEGSS2CMilitaryTitleUpgradeRe = gsCmd as UEGSS2CMilitaryTitleUpgradeRe;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && uEGSS2CMilitaryTitleUpgradeRe != null)
		{
			hostPlayer.MilitaryTitleBigLevel = uEGSS2CMilitaryTitleUpgradeRe.title_big_level;
			hostPlayer.MilitaryTitleSmallLevel = uEGSS2CMilitaryTitleUpgradeRe.title_small_level;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("MILITARY_UPGRADE_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
		DlgMilitaryUpgrade dialog = UEGlobal.GetUIMan().GetDialog<DlgMilitaryUpgrade>();
		if (dialog != null && dialog.IsUpgrade())
		{
			dialog.Close();
		}
		DlgMilitaryTitleLevel dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMilitaryTitleLevel>();
		if (dialog2 != null)
		{
			dialog2.RefreshAllView();
		}
		return 0;
	}

	public static int On_GSCmd_MILITARY_TITLE_ADVANCE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CMilitaryTitleAdvanceRe uEGSS2CMilitaryTitleAdvanceRe = gsCmd as UEGSS2CMilitaryTitleAdvanceRe;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && uEGSS2CMilitaryTitleAdvanceRe != null)
		{
			hostPlayer.MilitaryTitleBigLevel = uEGSS2CMilitaryTitleAdvanceRe.title_big_level;
			hostPlayer.MilitaryTitleSmallLevel = uEGSS2CMilitaryTitleAdvanceRe.title_small_level;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("MILITARY_ADVANCE_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
		DlgMilitaryUpgrade dialog = UEGlobal.GetUIMan().GetDialog<DlgMilitaryUpgrade>();
		if (dialog != null && dialog.IsAdvance())
		{
			dialog.Close();
		}
		DlgMilitaryTitleLevel dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMilitaryTitleLevel>();
		if (dialog2 != null)
		{
			dialog2.RefreshAllView(hostPlayer.MilitaryTitleBigLevel);
		}
		return 0;
	}

	public static int On_GSCmd_MILITARY_TITLE_UNLOCK_MEDAL_RE(UEGSCmd gsCmd)
	{
		UEGSS2CMilitaryTitleUnlockMedalRe uEGSS2CMilitaryTitleUnlockMedalRe = gsCmd as UEGSS2CMilitaryTitleUnlockMedalRe;
		UEMilitaryTitleMan militaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (militaryTitleMan != null && uEGSS2CMilitaryTitleUnlockMedalRe != null)
		{
			militaryTitleMan.OnMsgUnlockMedal(uEGSS2CMilitaryTitleUnlockMedalRe.title_big_level, uEGSS2CMilitaryTitleUnlockMedalRe.medal_slot);
			DlgMilitaryTitleLevel dialog = UEGlobal.GetUIMan().GetDialog<DlgMilitaryTitleLevel>();
			if (dialog != null)
			{
				dialog.RefreshMedalSlot(uEGSS2CMilitaryTitleUnlockMedalRe.title_big_level, uEGSS2CMilitaryTitleUnlockMedalRe.medal_slot);
			}
		}
		return 0;
	}

	public static int On_GSCmd_MILITARY_TITLE_INLAY_MEDAL_RE(UEGSCmd gsCmd)
	{
		UEGSS2CMilitaryTitleInlayMedalRe uEGSS2CMilitaryTitleInlayMedalRe = gsCmd as UEGSS2CMilitaryTitleInlayMedalRe;
		UEMilitaryTitleMan militaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (militaryTitleMan != null && uEGSS2CMilitaryTitleInlayMedalRe != null)
		{
			UEIvtrMedal medal = UEIvtrItem.CreateItem((uint)uEGSS2CMilitaryTitleInlayMedalRe.medal_id, 0u, 1, uEGSS2CMilitaryTitleInlayMedalRe.content) as UEIvtrMedal;
			militaryTitleMan.OnMsgMedalSlotInfo(uEGSS2CMilitaryTitleInlayMedalRe.military_big_level, uEGSS2CMilitaryTitleInlayMedalRe.medal_slot, medal);
			militaryTitleMan.InlayMedalRe(uEGSS2CMilitaryTitleInlayMedalRe.military_big_level, uEGSS2CMilitaryTitleInlayMedalRe.medal_slot, uEGSS2CMilitaryTitleInlayMedalRe.item_index);
		}
		return 0;
	}

	public static int On_GSCmd_MILITARY_TITLE_UNLAY_MEDAL_RE(UEGSCmd gsCmd)
	{
		UEGSS2CMilitaryTitleUnlayMedalRe uEGSS2CMilitaryTitleUnlayMedalRe = gsCmd as UEGSS2CMilitaryTitleUnlayMedalRe;
		UEMilitaryTitleMan militaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (militaryTitleMan != null && uEGSS2CMilitaryTitleUnlayMedalRe != null)
		{
			militaryTitleMan.OnMsgMedalSlotInfo(uEGSS2CMilitaryTitleUnlayMedalRe.military_big_level, uEGSS2CMilitaryTitleUnlayMedalRe.medal_slot, null);
			militaryTitleMan.UnlayMedalRe(uEGSS2CMilitaryTitleUnlayMedalRe.military_big_level, uEGSS2CMilitaryTitleUnlayMedalRe.medal_slot);
		}
		return 0;
	}

	public static int On_GSCmd_MILITARY_MEDAL_UPGRADE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CMilitaryMedalUpgradeRe uEGSS2CMilitaryMedalUpgradeRe = gsCmd as UEGSS2CMilitaryMedalUpgradeRe;
		UEMilitaryTitleMan militaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (militaryTitleMan != null && uEGSS2CMilitaryMedalUpgradeRe != null)
		{
			militaryTitleMan.UpgradeMedalRe(uEGSS2CMilitaryMedalUpgradeRe.big_level, uEGSS2CMilitaryMedalUpgradeRe.index, uEGSS2CMilitaryMedalUpgradeRe.medal_tid, uEGSS2CMilitaryMedalUpgradeRe.medal_level);
		}
		return 0;
	}

	public static int On_GSCmd_MILITARY_MEDAL_DECOMPOSE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CMilitaryMedalDecomposeRe uEGSS2CMilitaryMedalDecomposeRe = gsCmd as UEGSS2CMilitaryMedalDecomposeRe;
		UEMilitaryTitleMan militaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (militaryTitleMan != null && uEGSS2CMilitaryMedalDecomposeRe != null)
		{
			militaryTitleMan.DecomposeMedalRe();
		}
		return 0;
	}

	public static int On_GSCmd_GENERAL_GROWTH_OP_RE(UEGSCmd gsCmd)
	{
		UEGSS2CGeneralGrowthOpRe uEGSS2CGeneralGrowthOpRe = gsCmd as UEGSS2CGeneralGrowthOpRe;
		UECommonCultivateMan commonCultivateMan = UEGlobal.GetCommonCultivateMan();
		if (commonCultivateMan != null)
		{
			commonCultivateMan.OnReceiveServerInfo(uEGSS2CGeneralGrowthOpRe.lib_id, uEGSS2CGeneralGrowthOpRe.pack_id, uEGSS2CGeneralGrowthOpRe.level, uEGSS2CGeneralGrowthOpRe.blessing, uEGSS2CGeneralGrowthOpRe.train);
		}
		DlgCommonCultivate dialog = UEGlobal.GetUIMan().GetDialog<DlgCommonCultivate>();
		if (dialog != null)
		{
			if (uEGSS2CGeneralGrowthOpRe.op_type == 1)
			{
				dialog.UnlockRe(uEGSS2CGeneralGrowthOpRe.lib_id, uEGSS2CGeneralGrowthOpRe.pack_id);
			}
			if (uEGSS2CGeneralGrowthOpRe.op_type == 2)
			{
				dialog.UpgradeRe(uEGSS2CGeneralGrowthOpRe.lib_id, uEGSS2CGeneralGrowthOpRe.pack_id, uEGSS2CGeneralGrowthOpRe.train_index);
			}
			if (uEGSS2CGeneralGrowthOpRe.op_type == 3)
			{
				dialog.BreakRe(uEGSS2CGeneralGrowthOpRe.upgrade_suc == 0, uEGSS2CGeneralGrowthOpRe.lib_id, uEGSS2CGeneralGrowthOpRe.pack_id);
			}
		}
		return 0;
	}

	public static int On_GSCmd_GENERAL_GROWTH_INFO(UEGSCmd gsCmd)
	{
		UEGSS2CGeneralGrowthInfo info = gsCmd as UEGSS2CGeneralGrowthInfo;
		UECommonCultivateMan commonCultivateMan = UEGlobal.GetCommonCultivateMan();
		if (commonCultivateMan != null)
		{
			commonCultivateMan.OnReceiveServerInfo(info);
		}
		// Claude: ask the server which Animus is active (also announces it to players around)
		UEC2SCmd.ActiveGeneralGrowth(2, 0, 0);
		return 0;
	}

	// Claude: S2C 382 ACTIVE_GENERAL_GROWTH_RE (Animus activation state of a player)
	public static int On_GSCmd_ACTIVE_GENERAL_GROWTH_RE(UEGSCmd gsCmd)
	{
		UEGSS2CActiveGeneralGrowthRe re = gsCmd as UEGSS2CActiveGeneralGrowthRe;
		if (re == null)
		{
			return 0;
		}
		bool isHost = re.roleid == UEGlobal.GetHostPlayerID();
		if (re.result != 0)
		{
			if (isHost && re.type == 1)
			{
				string notifyMsg = UEGlobal.GetString("ANIMUS_NOT_ACTIVATED_TIP");
				if (string.IsNullOrEmpty(notifyMsg) || notifyMsg == "ANIMUS_NOT_ACTIVATED_TIP")
				{
					notifyMsg = "Анимус ещё не активирован: повысьте уровень";
				}
				UEGlobal.ShowNotify(notifyMsg);
			}
			if (re.result == 2)
			{
				return 0;
			}
		}
		uint animusWeapon = UECommonCultivateMan.GetAnimusWeaponId((uint)re.pack_id);
		UEPlayer player = UEGlobal.GetPlayer(re.roleid);
		if (player != null)
		{
			player.AnimusId = animusWeapon;
		}
		if (isHost)
		{
			UECommonCultivateMan commonCultivateMan = UEGlobal.GetCommonCultivateMan();
			if (commonCultivateMan != null)
			{
				commonCultivateMan.SetHostActive((uint)re.lib_id, (uint)re.pack_id);
			}
			DlgCommonCultivateInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgCommonCultivateInfo>();
			if (dialog != null)
			{
				dialog.RefreshActiveBtnState();
			}
		}
		return 0;
	}

	public static void RegistGSCmdHost(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(9, On_GSCmd_NOTIFY_HOST_POS);
			handler.RegisterCmdHandler(18, On_GSCmd_NOTIFY_HOST_STOP_ATTACK);
			handler.RegisterCmdHandler(23, On_GSCmd_NOTIFY_HOST_DIED);
			handler.RegisterCmdHandler(31, On_GSCmd_RECEIVE_EXP);
			handler.RegisterCmdHandler(35, On_GSCmd_UNSELECT);
			handler.RegisterCmdHandler(36, On_GSCmd_SELECT_TARGET);
			handler.RegisterCmdHandler(37, On_GSCmd_Own_Ext_Prop);
			handler.RegisterCmdHandler(40, On_GSCmd_Host_Skill_Data);
			handler.RegisterCmdHandler(41, On_GSCmd_Host_Learn_Skill);
			handler.RegisterCmdHandler(44, On_GSCmd_Stop_Skill);
			handler.RegisterCmdHandler(53, On_GSCmd_CoolDown_Data);
			handler.RegisterCmdHandler(54, On_GSCmd_Set_CoolDown);
			handler.RegisterCmdHandler(58, On_GSCmd_Notify_Seal);
			handler.RegisterCmdHandler(59, On_GSCmd_Dispel_Seal);
			handler.RegisterCmdHandler(67, On_GSCmd_Update_Self_Speed);
			handler.RegisterCmdHandler(204, On_GSCmd_PLAYER_QTE_NOTIFY);
			handler.RegisterCmdHandler(207, On_GSCmd_Player_Skin_Data);
			handler.RegisterCmdHandler(208, On_GSCmd_Player_Unlock_Skin);
			handler.RegisterCmdHandler(225, On_GSCmd_Mount_Info);
			handler.RegisterCmdHandler(226, On_GSCmd_Mount_Upgrade);
			handler.RegisterCmdHandler(227, On_GSCmd_Mount_Break);
			handler.RegisterCmdHandler(228, On_GSCmd_Mount_Ride);
			handler.RegisterCmdHandler(275, On_GSCmd_Mount_Ride_Invite);
			handler.RegisterCmdHandler(276, On_GSCmd_Mount_Ride_Ride_InviteReply);
			handler.RegisterCmdHandler(277, On_GSCmd_Mount_Ride_Join);
			handler.RegisterCmdHandler(278, On_GSCmd_Mount_Ride_Apply);
			handler.RegisterCmdHandler(279, On_GSCmd_Mount_Ride_Ride_ApplyReply);
			handler.RegisterCmdHandler(281, On_GSCmd_Mount_Ride_Cancle);
			handler.RegisterCmdHandler(244, On_GSCmd_Mount_Time_Limit_Active);
			handler.RegisterCmdHandler(258, On_GsCmd_Mount_Unlock);
			handler.RegisterCmdHandler(263, On_GsCmd_Mount_Equip);
			handler.RegisterCmdHandler(264, On_GsCmd_Mount_Unload_Equip);
			handler.RegisterCmdHandler(265, On_GsCmd_Mount_Equip_Info);
			handler.RegisterCmdHandler(268, On_GsCmd_Mount_Equip_Empower_Re);
			handler.RegisterCmdHandler(269, On_GsCmd_Mount_Equip_Upgrade_Re);
			handler.RegisterCmdHandler(138, On_GSCmd_Player_Reputation);
			handler.RegisterCmdHandler(139, On_GSCmd_Player_Reputation_Change);
			handler.RegisterCmdHandler(143, On_GSCmd_HOST_ENTER_SANCTUARY);
			handler.RegisterCmdHandler(144, On_GSCmd_HOST_LEAVE_SANCTUARY);
			handler.RegisterCmdHandler(222, On_GSCmd_VITAL_INFO);
			handler.RegisterCmdHandler(124, On_GSCmd_HOST_BIND_CASH);
			handler.RegisterCmdHandler(220, On_GSCmd_GET_OWN_BIND_CASH);
			handler.RegisterCmdHandler(125, On_GSCmd_HOST_CASH);
			handler.RegisterCmdHandler(141, On_GSCmd_PLAYER_ACCOUNT_REPUTATION);
			handler.RegisterCmdHandler(142, On_GSCmd_PLAYER_CHANGE_ACCOUNT_REPUTATION);
			handler.RegisterCmdHandler(236, On_GSCmd_PLAYER_SET_FORCE_ATTACK_RE);
			handler.RegisterCmdHandler(149, On_GSCmd_Host_Resurrect_Info);
			handler.RegisterCmdHandler(238, On_GSCmd_HOST_OFFLINE_ARENA_INFO);
			handler.RegisterCmdHandler(240, On_GSCmd_HOST_OFFLINE_ARENA_OPEN);
			handler.RegisterCmdHandler(152, On_GSCmd_Enable_Free_Pvp_Model);
			handler.RegisterCmdHandler(153, On_GSCmd_INSTANCE_EVA_TIMEOUT);
			handler.RegisterCmdHandler(154, On_GSCmd_FAST_SHOPPING_RE);
			handler.RegisterCmdHandler(157, On_GSCmd_ITEM_TO_MONEY);
			handler.RegisterCmdHandler(245, On_GSCmd_WING_INFO);
			handler.RegisterCmdHandler(246, On_GSCmd_WING_TRAIN_RE);
			handler.RegisterCmdHandler(247, On_GSCmd_WING_UPGRADE_RE);
			handler.RegisterCmdHandler(248, On_GSCmd_PLAYER_WING);
			handler.RegisterCmdHandler(249, On_GSCmd_WING_TIME_LIMIT_INFO);
			handler.RegisterCmdHandler(329, On_GsCmd_WINGQUENCH_RE);
			handler.RegisterCmdHandler(330, On_GsCmd_WINGQUENCH_RESULT_CONFIRM_RE);
			handler.RegisterCmdHandler(250, On_GSCmd_LONG_COOLDONW_DATA);
			handler.RegisterCmdHandler(253, On_GSCmd_SET_LONG_COOLDOWN);
			handler.RegisterCmdHandler(161, On_GSCmd_FATIGUE_INFO);
			handler.RegisterCmdHandler(255, On_GSCmd_INLAY_GEM_RESULT);
			handler.RegisterCmdHandler(256, On_GSCmd_REMOVE_GEM_REUSLT);
			handler.RegisterCmdHandler(257, On_GSCmd_COMPOSE_GEM_RESULT);
			handler.RegisterCmdHandler(259, On_GSCmd_REFINE_RESULT);
			handler.RegisterCmdHandler(169, On_GSCmd_Player_Be_Healed);
			handler.RegisterCmdHandler(170, On_GSCmd_Notify_Healer);
			handler.RegisterCmdHandler(171, On_GSCmd_Object_Is_Invalid);
			handler.RegisterCmdHandler(221, On_GSCmd_Scene_Var_Update);
			handler.RegisterCmdHandler(260, On_GSCmd_Receive_Flowers);
			handler.RegisterCmdHandler(261, On_GSCmd_Compensate_Exp_Info);
			handler.RegisterCmdHandler(262, On_GSCmd_Spare_Blood_Skills);
			handler.RegisterCmdHandler(266, On_GsCmd_GAIN_LEAGUE_SKILL_ITEM_RE);
			handler.RegisterCmdHandler(267, On_GsCmd_GET_LEAGUE_SKILL_ITEM_INFO_RE);
			handler.RegisterCmdHandler(282, On_GsCmd_OFFLINE_ROBOT_RE);
			handler.RegisterCmdHandler(284, On_GsCmd_EXCHANGE_LIMIT_INFO);
			handler.RegisterCmdHandler(324, On_GsCmd_MountEquipSlotCultivate_RE);
			handler.RegisterCmdHandler(341, On_GsCmd_AwakeInfo_RE);
			handler.RegisterCmdHandler(342, On_GsCmd_AwakeLucky_RE);
			handler.RegisterCmdHandler(343, On_GsCmd_AwakeStar_RE);
			handler.RegisterCmdHandler(344, On_GsCmd_AwakeAdvance_RE);
			handler.RegisterCmdHandler(335, On_GsCmd_HostSwitchProf_RE);
			handler.RegisterCmdHandler(339, On_GsCmd_GemConvert_RE);
			handler.RegisterCmdHandler(359, On_GsCmd_HorcruxLatticeInfo_RE);
			handler.RegisterCmdHandler(358, On_GsCmd_HorcruxLattice_RE);
			handler.RegisterCmdHandler(363, On_GSCmd_HOST_MEDAL_INFO);
			handler.RegisterCmdHandler(364, On_GSCmd_MILITARY_TITLE_UPGRADE_RE);
			handler.RegisterCmdHandler(365, On_GSCmd_MILITARY_TITLE_ADVANCE_RE);
			handler.RegisterCmdHandler(366, On_GSCmd_MILITARY_TITLE_UNLOCK_MEDAL_RE);
			handler.RegisterCmdHandler(368, On_GSCmd_MILITARY_TITLE_INLAY_MEDAL_RE);
			handler.RegisterCmdHandler(369, On_GSCmd_MILITARY_TITLE_UNLAY_MEDAL_RE);
			handler.RegisterCmdHandler(371, On_GSCmd_MILITARY_MEDAL_DECOMPOSE_RE);
			handler.RegisterCmdHandler(370, On_GSCmd_MILITARY_MEDAL_UPGRADE_RE);
			handler.RegisterCmdHandler(375, On_GSCmd_GENERAL_GROWTH_OP_RE);
			handler.RegisterCmdHandler(376, On_GSCmd_GENERAL_GROWTH_INFO);
			handler.RegisterCmdHandler(382, On_GSCmd_ACTIVE_GENERAL_GROWTH_RE);
		}
	}
}
