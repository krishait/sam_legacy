using UnityEngine;

internal class DlgGameSettingDetail : DlgPanel
{
	public DlgButton autoRebornBtn;

	public DlgButton autoFatigueClearBtn;

	public DlgButton autoMatchOKBtn;

	public DlgCheckBox AOESkillBtn;

	public DlgCheckBox breakSkillBtn;

	public DlgCheckBox defenseSkillBtn;

	public DlgCheckBox bigSkillBtn;

	public DlgCheckBox servantSkillBtn;

	public DlgButton teamInvitedBtn;

	public DlgButton teamVoiceBtn;

	public DlgButton friendInvitedBtn;

	public DlgButton autoPlayLeagueBtn;

	public DlgButton autoPlayWorldBtn;

	public DlgButton autoAgreeLeaderInviteBtn;

	public DlgButton autoGuickGotoWithItemBtn;

	public DlgButton hangUpHelpBtn;

	public int animGroup = 4;

	private DlgButton Set3DtouchBtn;

	private bool mChangeGameSetting;

	public override void OnInit()
	{
		base.OnInit();
		if (autoRebornBtn != null)
		{
			autoRebornBtn.SetOnClickCallback(autoRebornBtnOnclick);
		}
		if (autoFatigueClearBtn != null)
		{
			autoFatigueClearBtn.SetOnClickCallback(autoFatigueClearBtnOnclick);
		}
		if (autoMatchOKBtn != null)
		{
			autoMatchOKBtn.SetOnClickCallback(autoMatchOKBtnOnclick);
		}
		if (AOESkillBtn != null)
		{
			AOESkillBtn.SetOnClickCallback(AOESkillBtnOnclick);
		}
		if (breakSkillBtn != null)
		{
			breakSkillBtn.SetOnClickCallback(breakSkillBtnOnclick);
		}
		if (defenseSkillBtn != null)
		{
			defenseSkillBtn.SetOnClickCallback(defenseSkillBtnOnclick);
		}
		if (bigSkillBtn != null)
		{
			bigSkillBtn.SetOnClickCallback(bigSkillBtnOnclick);
		}
		if (servantSkillBtn != null)
		{
			servantSkillBtn.SetOnClickCallback(servantSkillBtnOnclick);
		}
		if (teamInvitedBtn != null)
		{
			teamInvitedBtn.SetOnClickCallback(teamInvitedBtnOnclick);
		}
		if (teamVoiceBtn != null)
		{
			teamVoiceBtn.SetOnClickCallback(teamVoiceBtnOnclick);
		}
		if (autoPlayLeagueBtn != null)
		{
			autoPlayLeagueBtn.SetOnClickCallback(leagueVoiceBtnOnclick);
		}
		if (autoPlayWorldBtn != null)
		{
			autoPlayWorldBtn.SetOnClickCallback(worldVoiceBtnOnclick);
		}
		if (autoAgreeLeaderInviteBtn != null)
		{
			autoAgreeLeaderInviteBtn.SetOnClickCallback(autoAgreeLeaderInviteBtnOnclick);
		}
		if (autoGuickGotoWithItemBtn != null)
		{
			autoGuickGotoWithItemBtn.SetOnClickCallback(autoGuickGotoWithItemBtnOnclick);
		}
		if (friendInvitedBtn != null)
		{
			friendInvitedBtn.SetOnClickCallback(friendInvitedBtnOnclick);
		}
		if (hangUpHelpBtn != null)
		{
			hangUpHelpBtn.SetOnClickCallback(hangUpHelpBtnOnclick);
		}
		if (Set3DtouchBtn == null)
		{
			Transform transform = base.transform.Find("AnchorCenter/setting/Interaction/3DtouchSwitch/SelectChange/Button");
			Set3DtouchBtn = transform.GetComponent<DlgButton>();
			if (Set3DtouchBtn != null)
			{
				Set3DtouchBtn.SetOnClickCallback(Set3DtouchBtnOnclick);
			}
		}
		ResetView();
	}

	public void ResetView()
	{
		if (autoRebornBtn != null)
		{
			UEUITools.ResetTween(autoRebornBtn.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.autoReborn);
		}
		if (autoFatigueClearBtn != null)
		{
			UEUITools.ResetTween(autoFatigueClearBtn.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.autoFatigueClear);
		}
		if (autoMatchOKBtn != null)
		{
			UEUITools.ResetTween(autoMatchOKBtn.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.autoMatchOk);
		}
		if (teamInvitedBtn != null)
		{
			UEUITools.ResetTween(teamInvitedBtn.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.teamInvited);
		}
		if (autoAgreeLeaderInviteBtn != null)
		{
			UEUITools.ResetTween(autoAgreeLeaderInviteBtn.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.autoAgreeLeaderInvite);
		}
		if (autoGuickGotoWithItemBtn != null)
		{
			UEUITools.ResetTween(autoGuickGotoWithItemBtn.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.autoQuickGotoWithItem);
		}
		if (teamVoiceBtn != null)
		{
			UEUITools.ResetTween(teamVoiceBtn.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.autoPlayTeamVoice);
		}
		if (autoPlayLeagueBtn != null)
		{
			UEUITools.ResetTween(autoPlayLeagueBtn.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.autoPlayLeagueVoice);
		}
		if (autoPlayWorldBtn != null)
		{
			UEUITools.ResetTween(autoPlayWorldBtn.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.autoPlayWorldVoice);
		}
		if (friendInvitedBtn != null)
		{
			UEUITools.ResetTween(friendInvitedBtn.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.friendInvited);
		}
		if (Set3DtouchBtn != null && UEGlobal.GetConfig() != null)
		{
			UEUITools.ResetTween(Set3DtouchBtn.gameObject, animGroup, !UEGlobal.GetConfig().SysSet.Set3DTouch);
		}
		if (AOESkillBtn != null)
		{
			AOESkillBtn.SetChecked(UEGlobal.GetConfig().GameSet.useAOESkill);
		}
		if (breakSkillBtn != null)
		{
			breakSkillBtn.SetChecked(UEGlobal.GetConfig().GameSet.useBreakSkill);
		}
		if (defenseSkillBtn != null)
		{
			defenseSkillBtn.SetChecked(UEGlobal.GetConfig().GameSet.useDefenseSkill);
		}
		if (bigSkillBtn != null)
		{
			bigSkillBtn.SetChecked(UEGlobal.GetConfig().GameSet.useBurstSkill);
		}
		if (servantSkillBtn != null)
		{
			servantSkillBtn.SetChecked(UEGlobal.GetConfig().GameSet.useServantSkill);
		}
	}

	public void hangUpHelpBtnOnclick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgGameSettingDetailHelp>();
	}

	public void autoFatigueClearBtnOnclick()
	{
		int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
		if (num < 6)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("VIP_LEVEL_SIX_LIMIT"));
		}
		else if (UEGlobal.GetConfig().GameSet.autoFatigueClear)
		{
			UEUITools.ResetTween(autoFatigueClearBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(autoFatigueClearBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.autoFatigueClear = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(autoFatigueClearBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(autoFatigueClearBtn.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.autoFatigueClear = true;
			mChangeGameSetting = true;
		}
	}

	public void autoMatchOKBtnOnclick()
	{
		if (UEGlobal.GetConfig().GameSet.autoMatchOk)
		{
			UEUITools.ResetTween(autoMatchOKBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(autoMatchOKBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.autoMatchOk = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(autoMatchOKBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(autoMatchOKBtn.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.autoMatchOk = true;
			mChangeGameSetting = true;
		}
	}

	public void autoRebornBtnOnclick()
	{
		if (UEGlobal.GetConfig().GameSet.autoReborn)
		{
			UEUITools.ResetTween(autoRebornBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(autoRebornBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.autoReborn = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(autoRebornBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(autoRebornBtn.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.autoReborn = true;
			mChangeGameSetting = true;
		}
	}

	public void AOESkillBtnOnclick()
	{
		if (AOESkillBtn != null)
		{
			UEGlobal.GetConfig().GameSet.useAOESkill = !UEGlobal.GetConfig().GameSet.useAOESkill;
			AOESkillBtn.SetChecked(!UEGlobal.GetConfig().GameSet.useAOESkill);
			mChangeGameSetting = true;
		}
	}

	public void breakSkillBtnOnclick()
	{
		if (breakSkillBtn != null)
		{
			UEGlobal.GetConfig().GameSet.useBreakSkill = !UEGlobal.GetConfig().GameSet.useBreakSkill;
			breakSkillBtn.SetChecked(!UEGlobal.GetConfig().GameSet.useBreakSkill);
			mChangeGameSetting = true;
		}
	}

	public void defenseSkillBtnOnclick()
	{
		if (defenseSkillBtn != null)
		{
			UEGlobal.GetConfig().GameSet.useDefenseSkill = !UEGlobal.GetConfig().GameSet.useDefenseSkill;
			defenseSkillBtn.SetChecked(!UEGlobal.GetConfig().GameSet.useDefenseSkill);
			mChangeGameSetting = true;
		}
	}

	public void bigSkillBtnOnclick()
	{
		if (bigSkillBtn != null)
		{
			UEGlobal.GetConfig().GameSet.useBurstSkill = !UEGlobal.GetConfig().GameSet.useBurstSkill;
			bigSkillBtn.SetChecked(!UEGlobal.GetConfig().GameSet.useBurstSkill);
			mChangeGameSetting = true;
		}
	}

	public void servantSkillBtnOnclick()
	{
		if (servantSkillBtn != null)
		{
			UEGlobal.GetConfig().GameSet.useServantSkill = !UEGlobal.GetConfig().GameSet.useServantSkill;
			servantSkillBtn.SetChecked(!UEGlobal.GetConfig().GameSet.useServantSkill);
			mChangeGameSetting = true;
		}
	}

	public void teamInvitedBtnOnclick()
	{
		if (UEGlobal.GetConfig().GameSet.teamInvited)
		{
			UEUITools.ResetTween(teamInvitedBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(teamInvitedBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.teamInvited = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(teamInvitedBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(teamInvitedBtn.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.teamInvited = true;
			mChangeGameSetting = true;
		}
	}

	public void teamVoiceBtnOnclick()
	{
		if (UEGlobal.GetConfig().GameSet.autoPlayTeamVoice)
		{
			UEUITools.ResetTween(teamVoiceBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(teamVoiceBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.autoPlayTeamVoice = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(teamVoiceBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(teamVoiceBtn.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.autoPlayTeamVoice = true;
			mChangeGameSetting = true;
		}
	}

	public void leagueVoiceBtnOnclick()
	{
		if (UEGlobal.GetConfig().GameSet.autoPlayLeagueVoice)
		{
			UEUITools.ResetTween(autoPlayLeagueBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(autoPlayLeagueBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.autoPlayLeagueVoice = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(autoPlayLeagueBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(autoPlayLeagueBtn.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.autoPlayLeagueVoice = true;
			mChangeGameSetting = true;
		}
	}

	public void worldVoiceBtnOnclick()
	{
		if (UEGlobal.GetConfig().GameSet.autoPlayWorldVoice)
		{
			UEUITools.ResetTween(autoPlayWorldBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(autoPlayWorldBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.autoPlayWorldVoice = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(autoPlayWorldBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(autoPlayWorldBtn.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.autoPlayWorldVoice = true;
			mChangeGameSetting = true;
		}
	}

	public void friendInvitedBtnOnclick()
	{
		if (UEGlobal.GetConfig().GameSet.friendInvited)
		{
			UEUITools.ResetTween(friendInvitedBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(friendInvitedBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.friendInvited = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(friendInvitedBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(friendInvitedBtn.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.friendInvited = true;
			mChangeGameSetting = true;
		}
	}

	public void autoAgreeLeaderInviteBtnOnclick()
	{
		if (UEGlobal.GetConfig().GameSet.autoAgreeLeaderInvite)
		{
			UEUITools.ResetTween(autoAgreeLeaderInviteBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(autoAgreeLeaderInviteBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.autoAgreeLeaderInvite = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(autoAgreeLeaderInviteBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(autoAgreeLeaderInviteBtn.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.autoAgreeLeaderInvite = true;
			mChangeGameSetting = true;
		}
	}

	public void autoGuickGotoWithItemBtnOnclick()
	{
		if (UEGlobal.GetConfig().GameSet.autoQuickGotoWithItem)
		{
			UEUITools.ResetTween(autoGuickGotoWithItemBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(autoGuickGotoWithItemBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.autoQuickGotoWithItem = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(autoGuickGotoWithItemBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(autoGuickGotoWithItemBtn.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.autoQuickGotoWithItem = true;
			mChangeGameSetting = true;
		}
	}

	public void Set3DtouchBtnOnclick()
	{
		if (UEGlobal.GetConfig().SysSet.Set3DTouch)
		{
			UEUITools.ResetTween(Set3DtouchBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(Set3DtouchBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().SysSet.Set3DTouch = false;
		}
		else
		{
			UEUITools.ResetTween(Set3DtouchBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(Set3DtouchBtn.gameObject, animGroup);
			UEGlobal.GetConfig().SysSet.Set3DTouch = true;
		}
		UEGlobal.GetConfig().ApplySystemSetting();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mChangeGameSetting && UEGlobal.GetConfig() != null)
		{
			mChangeGameSetting = false;
			UEGlobal.GetConfig().SaveGameConfigs(true);
		}
	}
}
