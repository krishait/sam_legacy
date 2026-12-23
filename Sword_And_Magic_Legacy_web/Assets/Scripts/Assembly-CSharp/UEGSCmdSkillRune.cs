using UEEngine;

public class UEGSCmdSkillRune
{
	public static int On_GSCmd_BATCH_LEARN_SKILL_RE(UEGSCmd gsCmd)
	{
		UEGSS2CBatchLearnSkillRe uEGSS2CBatchLearnSkillRe = gsCmd as UEGSS2CBatchLearnSkillRe;
		UESkillRuneMan skillRuneMan = UEGlobal.GetSkillRuneMan();
		if (skillRuneMan != null)
		{
			for (int i = 0; i < uEGSS2CBatchLearnSkillRe.learn_pair.Length; i++)
			{
				skillRuneMan.LearnSkill(uEGSS2CBatchLearnSkillRe.learn_pair[i].skill_id, uEGSS2CBatchLearnSkillRe.learn_pair[i].base_level);
			}
		}
		DlgSkillActive dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillActive>();
		if (dialog != null)
		{
			dialog.UpdateShow();
		}
		return 0;
	}

	public static int On_GSCmd_ACTIVATE_RUNE_SKILL_RE(UEGSCmd gsCmd)
	{
		UEGSS2CActivateRuneSkillRe uEGSS2CActivateRuneSkillRe = gsCmd as UEGSS2CActivateRuneSkillRe;
		UESkillRuneMan skillRuneMan = UEGlobal.GetSkillRuneMan();
		if (skillRuneMan != null)
		{
			skillRuneMan.ActivateRuneSkill(uEGSS2CActivateRuneSkillRe.skill_type, uEGSS2CActivateRuneSkillRe.skill_id);
		}
		DlgSkillActive dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillActive>();
		if (dialog != null)
		{
			dialog.PlayActiveRuneTween();
			dialog.UpdateShow();
		}
		UEShortcutMan.Get().CreateNormalSkillShortcut(uEGSS2CActivateRuneSkillRe.skill_type + 1);
		return 0;
	}

	public static int On_GSCmd_SWITCH_BRANCH_RE(UEGSCmd gsCmd)
	{
		UEGSS2CSwitchBranchRe uEGSS2CSwitchBranchRe = gsCmd as UEGSS2CSwitchBranchRe;
		if (uEGSS2CSwitchBranchRe.ret != 0)
		{
			return 1;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.Branch = uEGSS2CSwitchBranchRe.branch;
			if (UEEngineRoot.EffectMan != null)
			{
				UEEngineRoot.EffectMan.Release();
			}
			DlgElementPowerShow dialog = UEGlobal.GetUIMan().GetDialog<DlgElementPowerShow>();
			if (dialog != null)
			{
				dialog.InitResData(hostPlayer.Profession, hostPlayer.Branch);
			}
		}
		return 0;
	}

	public static int On_GSCmd_BRANCH_DATA(UEGSCmd gsCmd)
	{
		UEGSS2CBranchData branchData = gsCmd as UEGSS2CBranchData;
		if (UEGlobal.GetSkillRuneMan() != null)
		{
			UEGlobal.GetSkillRuneMan().OnCmdBranchData(branchData);
		}
		for (int i = 0; i < 6; i++)
		{
			UEShortcutMan.Get().CreateNormalSkillShortcut(i);
		}
		DlgSkillActive dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillActive>();
		if (dialog != null)
		{
			dialog.SelectCurBranch();
		}
		return 0;
	}

	public static void RegistGSCmdSkillRune(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(120, On_GSCmd_BATCH_LEARN_SKILL_RE);
			handler.RegisterCmdHandler(121, On_GSCmd_ACTIVATE_RUNE_SKILL_RE);
			handler.RegisterCmdHandler(122, On_GSCmd_SWITCH_BRANCH_RE);
			handler.RegisterCmdHandler(123, On_GSCmd_BRANCH_DATA);
		}
	}
}
