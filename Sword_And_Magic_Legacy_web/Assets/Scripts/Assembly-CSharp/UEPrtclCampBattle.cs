using GNET;
using GNET.Rpcdata;

public class UEPrtclCampBattle
{
	private static int On_Protocol_GetAllCampInfoRe(Protocol protocol)
	{
		GetAllCampInfo_Re getAllCampInfo_Re = protocol as GetAllCampInfo_Re;
		DlgJoinTheCamp dialog = UEGlobal.GetUIMan().GetDialog<DlgJoinTheCamp>();
		if (dialog != null && getAllCampInfo_Re.camp_boom_infos.Count >= 2)
		{
			CampBoomInfo boomInfo = getAllCampInfo_Re.camp_boom_infos[0] as CampBoomInfo;
			CampBoomInfo boomInfo2 = getAllCampInfo_Re.camp_boom_infos[1] as CampBoomInfo;
			dialog.ShowContent();
			dialog.SetBoomInfo(boomInfo, boomInfo2);
		}
		return 0;
	}

	private static int On_Protocol_GetCampInfoRe(Protocol protocol)
	{
		GetCampInfo_Re getCampInfo_Re = protocol as GetCampInfo_Re;
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (campBattleMan != null)
		{
			for (int i = 0; i < campBattleMan.GetPVEAwardLvCount(); i++)
			{
				UECampBattleMan.CAMP_PVE_AWARD_STATE value = UECampBattleMan.CAMP_PVE_AWARD_STATE.NOT_REACH;
				if (i < getCampInfo_Re.Camp_rewards.reward_level && i < getCampInfo_Re.Camp_rewards.rewards_state.Count)
				{
					value = UECampBattleMan.CAMP_PVE_AWARD_STATE.CAN_GET;
					CampRewardState campRewardState = getCampInfo_Re.Camp_rewards.rewards_state[i] as CampRewardState;
					if (campRewardState.reward_state == 1)
					{
						value = UECampBattleMan.CAMP_PVE_AWARD_STATE.GETTEN;
					}
				}
				if (campBattleMan.Pve_Award_State != null)
				{
					campBattleMan.Pve_Award_State[i] = value;
				}
			}
		}
		DlgTheCamp dialog = UEGlobal.GetUIMan().GetDialog<DlgTheCamp>();
		if (dialog != null)
		{
			dialog.ShowContent();
			if (getCampInfo_Re.camp_scores != null && getCampInfo_Re.camp_scores.Count >= 2)
			{
				CampScore campScore = getCampInfo_Re.camp_scores[0] as CampScore;
				CampScore campScore2 = getCampInfo_Re.camp_scores[1] as CampScore;
				dialog.SetCampScore(campScore.camp_score, campScore2.camp_score);
				dialog.SetWood(campScore.wood_score, campScore2.wood_score);
				dialog.SetMineral(campScore.mine_score, campScore2.mine_score);
				dialog.SetFruit(campScore.fruit_score, campScore2.mine_score);
			}
			dialog.SetPVEAwardState(getCampInfo_Re.Camp_rewards);
			dialog.SetGetCampInfoTime(getCampInfo_Re.end_week);
		}
		return 0;
	}

	private static int On_Protocol_JoinCampRe(Protocol protocol)
	{
		JoinCamp_Re joinCamp_Re = protocol as JoinCamp_Re;
		if (joinCamp_Re.retcode != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetNetErrorMsg((NET_ERROR)joinCamp_Re.retcode));
			return 0;
		}
		CampScore campScore = joinCamp_Re.camp_scores[0] as CampScore;
		UECampBattleMan.CAMP_ENUM camp_id = (UECampBattleMan.CAMP_ENUM)campScore.camp_id;
		UECampBattleMan.SetHostCamp(UEGlobal.GetHostPlayer(), camp_id);
		UEGlobal.GetUIMan().CloseDialog<DlgJoinTheCamp>();
		UEGlobal.GetUIMan().OpenDialog<DlgTheCamp>();
		return 0;
	}

	private static int On_Protocol_GetCampRoleRankRe(Protocol protocol)
	{
		GetCampRoleRank_Re getCampRoleRank_Re = protocol as GetCampRoleRank_Re;
		return 0;
	}

	public static void RegisterPrtclMarry(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(1108, new HandlerStub(On_Protocol_GetAllCampInfoRe, 2));
			handler.RegisterHandler(1101, new HandlerStub(On_Protocol_GetCampInfoRe, 2));
			handler.RegisterHandler(1104, new HandlerStub(On_Protocol_JoinCampRe, 2));
			handler.RegisterHandler(1116, new HandlerStub(On_Protocol_GetCampRoleRankRe, 2));
		}
	}
}
