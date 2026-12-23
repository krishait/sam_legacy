using UEEngine;

public class UEGSCmdSkill
{
	public static int On_GSCmd_OBJECT_PERFORM_SKILL(UEGSCmd gsCmd)
	{
		UEGSS2CObjPerformSkill uEGSS2CObjPerformSkill = gsCmd as UEGSS2CObjPerformSkill;
		long who = uEGSS2CObjPerformSkill.who;
		if (who == UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.skillHandeler.OnCmd_ObjectPerformSkill(uEGSS2CObjPerformSkill);
			}
		}
		else if (UENetDef.IsPlayerID(who))
		{
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(who);
			if (elsePlayer != null)
			{
				elsePlayer.OnCmd_ObjectPerformSkill(uEGSS2CObjPerformSkill);
			}
		}
		else if (UENetDef.IsNPCID(who))
		{
			UENPC nPC = UEGlobal.GetNPC(who);
			if (nPC != null)
			{
				nPC.OnCmd_ObjectPerformSkill(uEGSS2CObjPerformSkill);
			}
		}
		return 0;
	}

	public static int On_GSCmd_INTERRUPT_SKILL(UEGSCmd gsCmd)
	{
		UEGSS2CInterruptSkill uEGSS2CInterruptSkill = gsCmd as UEGSS2CInterruptSkill;
		long who = uEGSS2CInterruptSkill.who;
		if (who == UEGlobal.GetHostPlayerID())
		{
			UEGlobal.GetHostPlayer().skillHandeler.OnCmd_InterruptSkill(uEGSS2CInterruptSkill);
		}
		else if (UENetDef.IsPlayerID(who))
		{
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(who);
			if (elsePlayer != null)
			{
				elsePlayer.OnCmd_InterruptSkill(uEGSS2CInterruptSkill);
			}
		}
		else if (UENetDef.IsNPCID(who))
		{
			UENPC nPC = UEGlobal.GetNPC(who);
			if (nPC != null)
			{
				nPC.OnCmd_InterruptSkill(uEGSS2CInterruptSkill);
			}
		}
		return 0;
	}

	public static int On_GSCmd_SKILL_MOVE_NOTIFY(UEGSCmd gsCmd)
	{
		UEGSS2CSkillMoveNotify uEGSS2CSkillMoveNotify = gsCmd as UEGSS2CSkillMoveNotify;
		long who = uEGSS2CSkillMoveNotify.who;
		if (who == UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.OnCmdSkillMoveNotify(uEGSS2CSkillMoveNotify);
			}
		}
		else if (UENetDef.IsPlayerID(who))
		{
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(who);
			if (elsePlayer != null)
			{
				elsePlayer.OnCmdSkillMoveNotify(uEGSS2CSkillMoveNotify);
			}
		}
		else if (UENetDef.IsNPCID(who))
		{
			UENPC nPC = UEGlobal.GetNPC(who);
			if (nPC != null)
			{
				nPC.OnCmdSkillMoveNotify(uEGSS2CSkillMoveNotify);
			}
		}
		return 0;
	}

	public static int On_GSCmd_SKILL_CAST_ERROR(UEGSCmd gsCmd)
	{
		UEGSS2CSkillCastError uEGSS2CSkillCastError = gsCmd as UEGSS2CSkillCastError;
		ERROR_CAST_SKILL reason = (ERROR_CAST_SKILL)uEGSS2CSkillCastError.reason;
		UELogMan.LogError("Cast Skill Error: " + uEGSS2CSkillCastError.reason + " : " + reason);
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (reason == ERROR_CAST_SKILL.REASON_NOT_ON_GROUND)
			{
				UERobot robot = UEGlobal.GetRobot();
				if (robot != null && robot.IsRunning())
				{
					UEGameRun gameRun = UEGlobal.GetGameRun();
					if (gameRun != null)
					{
						gameRun.PostMessage(204, 0);
					}
				}
			}
			if (hostPlayer.FSM.GetCurStateAs_Enchant() != null && hostPlayer.FSM.CurCastSkill == 0)
			{
				hostPlayer.FSM.OnEvent(EVENT_ID.EVENT_INTERRUPT_SKILL);
			}
			if (hostPlayer.InQTEState && hostPlayer.QTEMan.lastSendQTESkillId == uEGSS2CSkillCastError.idSkill)
			{
				hostPlayer.QTEMan.ShowQTE();
			}
		}
		return 0;
	}

	public static int On_GSCmd_PLAYER_EXTRA_SKILL(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerExtraSkill uEGSS2CPlayerExtraSkill = gsCmd as UEGSS2CPlayerExtraSkill;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null)
		{
			hostUser.UserSkillMan.OnHostLearnSkill(uEGSS2CPlayerExtraSkill.skill_id, uEGSS2CPlayerExtraSkill.skill_lvl);
		}
		UESkillRuneMan skillRuneMan = UEGlobal.GetSkillRuneMan();
		if (skillRuneMan != null)
		{
			skillRuneMan.LearnSkill(uEGSS2CPlayerExtraSkill.skill_id, uEGSS2CPlayerExtraSkill.skill_lvl);
		}
		DlgSkillActive dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillActive>();
		if (dialog != null)
		{
			dialog.UpdateShow();
		}
		return 0;
	}

	public static int On_GSCmd_BLOOD_PERFUSION_RE(UEGSCmd gsCmd)
	{
		UEGSS2CBloodPerfusionInfo cmd = gsCmd as UEGSS2CBloodPerfusionInfo;
		DlgSkillPerfusion dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillPerfusion>();
		if (dialog != null)
		{
			dialog.OnBloodPerfusionCmd(cmd);
		}
		UESkillBloodMan skillBloodMan = UEGlobal.GetSkillBloodMan();
		if (skillBloodMan != null)
		{
			skillBloodMan.OnBloodPerfusionCmd(cmd);
		}
		UESkill.OnPerfusionData(cmd);
		return 0;
	}

	public static int On_GSCmd_BLOOD_PERFUSION_ALL_RE(UEGSCmd gsCmd)
	{
		UEGSS2CBloodPerfusionInfoAll cmd = gsCmd as UEGSS2CBloodPerfusionInfoAll;
		UESkillBloodMan skillBloodMan = UEGlobal.GetSkillBloodMan();
		if (skillBloodMan != null)
		{
			skillBloodMan.InitSkillPerfusion();
		}
		UESkill.OnPerfusionAllData(cmd);
		return 0;
	}

	public static void RegistGSCmdSkill(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(42, On_GSCmd_OBJECT_PERFORM_SKILL);
			handler.RegisterCmdHandler(43, On_GSCmd_INTERRUPT_SKILL);
			handler.RegisterCmdHandler(47, On_GSCmd_SKILL_MOVE_NOTIFY);
			handler.RegisterCmdHandler(48, On_GSCmd_SKILL_CAST_ERROR);
			handler.RegisterCmdHandler(52, On_GSCmd_PLAYER_EXTRA_SKILL);
			handler.RegisterCmdHandler(327, On_GSCmd_BLOOD_PERFUSION_RE);
			handler.RegisterCmdHandler(332, On_GSCmd_BLOOD_PERFUSION_ALL_RE);
		}
	}
}
