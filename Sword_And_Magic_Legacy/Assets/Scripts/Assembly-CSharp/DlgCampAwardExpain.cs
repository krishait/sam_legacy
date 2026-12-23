using System.Collections.Generic;

public class DlgCampAwardExpain : DlgPanel
{
	public DlgAwardCell WinCampAward;

	public DlgAwardCell FailCampAward;

	public DlgAwardCell RoleAward;

	public DlgAwardCell WinLeagueAward;

	public DlgAwardCell FailLeagueAward;

	public DlgButton CampDescBtn;

	public DlgButton RoleAwardBtn;

	public DlgButton LeagueWinAwardBtn;

	public DlgButton LeagueFailAwardBtn;

	private UECampBattleMan mCampBattleMan;

	private UECampBattleMan.CAMP_ENUM mCamp;

	public override void OnInit()
	{
		base.OnInit();
		mCampBattleMan = UEGlobal.GetCampBattleMan();
		if (mCampBattleMan == null)
		{
			return;
		}
		mCamp = UECampBattleMan.GetHostPlayerCamp();
		List<UECampBattleMan.CampAward> winCampReward = mCampBattleMan.GetWinCampReward(mCamp);
		if (WinCampAward != null && winCampReward != null && winCampReward.Count > 0)
		{
			if (winCampReward[0].AType == AwardType.Exp)
			{
				WinCampAward.InitAward(AwardType.Exp, mCampBattleMan.GetExpByLv(winCampReward[0], UEGlobal.GetHostPlayerLevel()));
			}
			else
			{
				WinCampAward.InitAward(winCampReward[0].AType, winCampReward[0].ItemNum, winCampReward[0].ItemId);
			}
		}
		winCampReward = mCampBattleMan.GetFailCampReward(mCamp);
		if (FailCampAward != null && winCampReward != null && winCampReward.Count > 0)
		{
			if (winCampReward[0].AType == AwardType.Exp)
			{
				FailCampAward.InitAward(AwardType.Exp, mCampBattleMan.GetExpByLv(winCampReward[0], UEGlobal.GetHostPlayerLevel()));
			}
			else
			{
				FailCampAward.InitAward(winCampReward[0].AType, winCampReward[0].ItemNum, winCampReward[0].ItemId);
			}
		}
		List<UECampBattleMan.RankAward> roleRankAward = mCampBattleMan.GetRoleRankAward(mCamp);
		if (roleRankAward != null && RoleAward != null && roleRankAward.Count > 0 && roleRankAward[0].Awards.Count > 0)
		{
			winCampReward = roleRankAward[0].Awards;
			if (winCampReward[0].AType == AwardType.Exp)
			{
				RoleAward.InitAward(AwardType.Exp, mCampBattleMan.GetExpByLv(winCampReward[0], UEGlobal.GetHostPlayerLevel()));
			}
			else
			{
				RoleAward.InitAward(winCampReward[0].AType, winCampReward[0].ItemNum, winCampReward[0].ItemId);
			}
		}
		roleRankAward = mCampBattleMan.GetWinLeagueRankAward(mCamp);
		if (roleRankAward != null && WinLeagueAward != null && roleRankAward.Count > 0 && roleRankAward[0].Awards.Count > 0)
		{
			winCampReward = roleRankAward[0].Awards;
			if (winCampReward[0].AType == AwardType.Exp)
			{
				WinLeagueAward.InitAward(AwardType.Exp, mCampBattleMan.GetExpByLv(winCampReward[0], UEGlobal.GetHostPlayerLevel()));
			}
			else
			{
				WinLeagueAward.InitAward(winCampReward[0].AType, winCampReward[0].ItemNum, winCampReward[0].ItemId);
			}
		}
		roleRankAward = mCampBattleMan.GetFailLeagueRankAward(mCamp);
		if (roleRankAward != null && FailLeagueAward != null && roleRankAward.Count > 0 && roleRankAward[0].Awards.Count > 0)
		{
			winCampReward = roleRankAward[0].Awards;
			if (winCampReward[0].AType == AwardType.Exp)
			{
				FailLeagueAward.InitAward(AwardType.Exp, mCampBattleMan.GetExpByLv(winCampReward[0], UEGlobal.GetHostPlayerLevel()));
			}
			else
			{
				FailLeagueAward.InitAward(winCampReward[0].AType, winCampReward[0].ItemNum, winCampReward[0].ItemId);
			}
		}
		if (CampDescBtn != null)
		{
			CampDescBtn.SetOnClickCallback(OnClickCampDescBtn);
		}
		if (RoleAwardBtn != null)
		{
			RoleAwardBtn.SetOnClickCallback(OnClickRoleAwardBtn);
		}
		if (LeagueWinAwardBtn != null)
		{
			LeagueWinAwardBtn.SetOnClickCallback(OnClickLeagueWinAwardBtn);
		}
		if (LeagueFailAwardBtn != null)
		{
			LeagueFailAwardBtn.SetOnClickCallback(OnClickLeagueFailAwardBtn);
		}
	}

	private void OnClickCampDescBtn()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgCampAwardDesc>();
	}

	private void OnClickRoleAwardBtn()
	{
		DlgCampAwardInfo dlgCampAwardInfo = UEGlobal.GetUIMan().OpenDialog<DlgCampAwardInfo>();
		if (dlgCampAwardInfo != null && mCampBattleMan != null)
		{
			List<UECampBattleMan.RankAward> roleRankAward = mCampBattleMan.GetRoleRankAward(mCamp);
			if (roleRankAward != null)
			{
				dlgCampAwardInfo.SetInfo(roleRankAward);
				dlgCampAwardInfo.SetName(UEGlobal.GetString("CAMP_ROLE_RANK"));
			}
		}
	}

	private void OnClickLeagueWinAwardBtn()
	{
		DlgCampAwardInfo dlgCampAwardInfo = UEGlobal.GetUIMan().OpenDialog<DlgCampAwardInfo>();
		if (dlgCampAwardInfo != null && mCampBattleMan != null)
		{
			List<UECampBattleMan.RankAward> winLeagueRankAward = mCampBattleMan.GetWinLeagueRankAward(mCamp);
			if (winLeagueRankAward != null)
			{
				dlgCampAwardInfo.SetInfo(winLeagueRankAward);
				dlgCampAwardInfo.SetName(UEGlobal.GetString("CAMP_WIN_LEAGUE_RANK"));
			}
		}
	}

	private void OnClickLeagueFailAwardBtn()
	{
		DlgCampAwardInfo dlgCampAwardInfo = UEGlobal.GetUIMan().OpenDialog<DlgCampAwardInfo>();
		if (dlgCampAwardInfo != null && mCampBattleMan != null)
		{
			List<UECampBattleMan.RankAward> failLeagueRankAward = mCampBattleMan.GetFailLeagueRankAward(mCamp);
			if (failLeagueRankAward != null)
			{
				dlgCampAwardInfo.SetInfo(failLeagueRankAward);
				dlgCampAwardInfo.SetName(UEGlobal.GetString("CAMP_FAIL_LEAGUE_RANK"));
			}
		}
	}
}
