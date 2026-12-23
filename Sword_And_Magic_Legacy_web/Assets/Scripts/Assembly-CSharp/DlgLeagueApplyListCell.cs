using System;
using GNET.Rpcdata;
using UnityEngine;

public class DlgLeagueApplyListCell : DlgScrollCell
{
	public UISprite ProfIcon;

	public UILabel PlayerName;

	public UILabel PlayerPorf;

	public UILabel Level;

	public UILabel ApplyTime;

	public UILabel FightValue;

	public DlgButton YesBtn;

	public DlgButton NoBtn;

	public GameObject Back1;

	public GameObject Back2;

	private LeagueApplyInfo mApplyInfo;

	public void Init(LeagueApplyInfo leagueApplyInfo)
	{
		mApplyInfo = leagueApplyInfo;
		if (mApplyInfo == null)
		{
			return;
		}
		if (PlayerName != null)
		{
			PlayerName.text = UEDataUtil.UnmarshalString(mApplyInfo.name);
		}
		if (PlayerPorf != null)
		{
			PlayerPorf.text = UEPlayerUtil.GetProfessionName(mApplyInfo.prof);
		}
		if (Level != null)
		{
			Level.text = UIUtility.GetLevelText(mApplyInfo.level);
		}
		if (FightValue != null)
		{
			FightValue.text = leagueApplyInfo.fight_value.ToString();
		}
		if (ApplyTime != null && UEGlobal.GetGame() != null)
		{
			TimeSpan timeSpan = UEGlobal.GetGame().GetServLocalTime().Subtract(UETimeUtil.UtcToServerTime((int)mApplyInfo.apply_time));
			if (mApplyInfo.apply_time == 0)
			{
				ApplyTime.text = string.Format(UEGlobal.GetString("LEAGUE_LINE_OFFLINE"));
			}
			else if (timeSpan.Days > 0)
			{
				ApplyTime.text = string.Format(UEGlobal.GetString("LEAGUE_LINE_APPLY_DAY"), timeSpan.Days);
			}
			else if (timeSpan.Hours > 0)
			{
				ApplyTime.text = string.Format(UEGlobal.GetString("LEAGUE_LINE_APPLY_HOUR"), timeSpan.Hours);
			}
			else if (timeSpan.Minutes > 0)
			{
				ApplyTime.text = string.Format(UEGlobal.GetString("LEAGUE_LINE_APPLY_MINUTE"), timeSpan.Minutes);
			}
			else if (timeSpan.Seconds > 0)
			{
				ApplyTime.text = string.Format(UEGlobal.GetString("LEAGUE_LINE_APPLY_SECOND"), timeSpan.Seconds);
			}
		}
		if (YesBtn != null)
		{
			YesBtn.SetOnClickCallback(YesBtnOnClick);
		}
		if (NoBtn != null)
		{
			NoBtn.SetOnClickCallback(NoBtnOnClick);
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			if (!UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_RECRUIT))
			{
				YesBtn.SetEnable(false);
				NoBtn.SetEnable(false);
			}
			if (ProfIcon != null)
			{
				UEUITools.SetSpriteName(ProfIcon, UEPlayerUtil.GetProfIcon(mApplyInfo.prof));
			}
		}
	}

	private void YesBtnOnClick()
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			LEAGUE_CASTES caste = hostLeague.GetDetail().GetCaste(UEGlobal.GetHostPlayerID());
			if (!UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_RECRUIT))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_RIGHTS_NOT_OK"));
			}
			else if (UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueAuditApply(mApplyInfo.roleid, true);
			}
		}
	}

	private void NoBtnOnClick()
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			LEAGUE_CASTES caste = hostLeague.GetDetail().GetCaste(UEGlobal.GetHostPlayerID());
			if (!UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_RECRUIT))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_RIGHTS_NOT_OK"));
			}
			else if (UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueAuditApply(mApplyInfo.roleid, false);
			}
		}
	}
}
