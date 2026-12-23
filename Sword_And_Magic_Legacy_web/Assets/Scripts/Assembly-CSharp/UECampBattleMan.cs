using System;
using System.Collections.Generic;
using GNET;
using UnityEngine;

public class UECampBattleMan
{
	public class CampAward
	{
		public AwardType AType;

		public uint ItemId;

		public int ItemNum;

		public int BaseExp;

		public uint ExpRatioCfgId;
	}

	public class RankAward
	{
		public List<CampAward> Awards = new List<CampAward>();

		public int MinRank;

		public int MaxRank;
	}

	public enum CAMP_ENUM
	{
		NONE_CAMP = 0,
		CAMP_A = 1,
		CAMP_B = 2
	}

	public enum CAMP_PVE_AWARD_STATE
	{
		NOT_REACH = 0,
		CAN_GET = 1,
		GETTEN = 2
	}

	public enum Week_Type_Enum
	{
		SingleWeek = 1,
		DoubleWeek = 2
	}

	private List<CampAward> mJoinAward;

	private List<CampAward> mWinAwardCampA;

	private List<CampAward> mWinAwardCampB;

	private List<CampAward> mFailAwardCampA;

	private List<CampAward> mFailAwardCampB;

	private List<RankAward> mWinLeagueRankAwardCampA;

	private List<RankAward> mWinLeagueRankAwardCampB;

	private List<RankAward> mFailLeagueRankAwardCampA;

	private List<RankAward> mFailLeagueRankAwardCampB;

	private List<RankAward> mRoleRankAwardCampA;

	private List<RankAward> mRoleRankAwardCampB;

	public Dictionary<int, CAMP_PVE_AWARD_STATE> Pve_Award_State = new Dictionary<int, CAMP_PVE_AWARD_STATE>();

	public uint CampABoom;

	public uint CampBBoom;

	private int mReceiveConfigTimeStamp;

	private int mRemain_time;

	public uint GetMaxBoom()
	{
		return 100u;
	}

	public int GetPVEAwardLvCount()
	{
		return 5;
	}

	public float GetWoodAddRatio()
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null)
		{
			return campBattleConfig.res_ratio;
		}
		return 0f;
	}

	public float GetFruitAddRatio()
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null)
		{
			return campBattleConfig.res_ratio;
		}
		return 0f;
	}

	public float GetMineralAddRatio()
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null)
		{
			return campBattleConfig.res_ratio;
		}
		return 0f;
	}

	public void CanGetJoinAward(uint boomA, uint boomB, ref bool awardA, ref bool awardB)
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null)
		{
			int encourage_join_camp_param = campBattleConfig.encourage_join_camp_param;
			if (boomA >= boomB && boomA - boomB > encourage_join_camp_param)
			{
				awardB = true;
			}
			else
			{
				awardB = false;
			}
			if (boomB >= boomA && boomB - boomA > encourage_join_camp_param)
			{
				awardA = true;
			}
			else
			{
				awardA = false;
			}
		}
	}

	public List<CampAward> GetJoinAwards()
	{
		if (mJoinAward == null)
		{
			CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
			if (campBattleConfig == null)
			{
				return null;
			}
			mJoinAward = new List<CampAward>();
			mJoinAward = GetAwardFormMail(campBattleConfig.disadvantaged_camp_reward);
		}
		return mJoinAward;
	}

	public void JoinCamp(CAMP_ENUM camp)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (UEGlobal.GetHostLeague() == null)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("JOIN_CAMP_ERRO_NO_LEAGUE"));
			}
			else if (!UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_CAMP_BATTLE_APPLY))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("JOIN_CAMP_ERRP_CASTE"));
			}
			else
			{
				UEC2SDlv.JoinCamp(camp);
			}
		}
	}

	public int GetPrivateScore()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		int num = 51;
		if (hostPlayer != null && num >= 0 && num < hostPlayer.Reputation.Length)
		{
			return hostPlayer.Reputation[num];
		}
		return 0;
	}

	public int GetPrivateScoreLv()
	{
		int privateScore = GetPrivateScore();
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null)
		{
			for (int i = 0; i < campBattleConfig.self_score_lv.Length; i++)
			{
				if (privateScore < campBattleConfig.self_score_lv[i])
				{
					return i;
				}
			}
			return campBattleConfig.self_score_lv.Length;
		}
		return 0;
	}

	public int GetMaxPrivateScore()
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null)
		{
			return campBattleConfig.self_score_lv[campBattleConfig.self_score_lv.Length - 1];
		}
		return 0;
	}

	public List<CampAward> GetPVELVAward(int lv, CAMP_ENUM camp)
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig == null || lv <= 0 || lv > GetPVEAwardLvCount() || camp == CAMP_ENUM.NONE_CAMP)
		{
			return null;
		}
		CampBattleConfig.PveRewardLevel pveRewardLevel = null;
		switch (camp)
		{
		case CAMP_ENUM.CAMP_A:
			pveRewardLevel = campBattleConfig.campA_lvAwards[lv - 1];
			break;
		case CAMP_ENUM.CAMP_B:
			pveRewardLevel = campBattleConfig.campB_lvAwards[lv - 1];
			break;
		}
		List<CampAward> list = new List<CampAward>();
		for (int i = 0; i < pveRewardLevel.awards.Length; i++)
		{
			CampAward campAward = new CampAward();
			campAward.AType = AwardType.Item;
			campAward.ItemId = (uint)pveRewardLevel.awards[i].item_id;
			campAward.ItemNum = pveRewardLevel.awards[i].item_num;
			list.Add(campAward);
		}
		return list;
	}

	public static CAMP_ENUM GetHostPlayerCamp()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			return hostPlayer.CampFaction;
		}
		return CAMP_ENUM.NONE_CAMP;
	}

	public static void SetHostCamp(UEHostPlayer player, CAMP_ENUM camp)
	{
		if (player != null)
		{
			player.CampFaction = camp;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			hostLeague.SetCamp(camp);
		}
	}

	public bool IsInCampBattleMap()
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf == null)
		{
			return false;
		}
		if (UEGlobal.GetCurWorld() != null)
		{
			return UEGlobal.GetCurWorld().InstanceID == clientSpecialConf.CampSceneId;
		}
		return false;
	}

	public string GetTowerIcon(CAMP_ENUM camp, bool isDestory)
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null)
		{
			switch (camp)
			{
			case CAMP_ENUM.CAMP_A:
				if (isDestory)
				{
					return clientSpecialConf.TowerCampADestoryIcon;
				}
				return clientSpecialConf.TowerCampAIcon;
			case CAMP_ENUM.CAMP_B:
				if (isDestory)
				{
					return clientSpecialConf.TowerCampBDestoryIcon;
				}
				return clientSpecialConf.TowerCampBIcon;
			}
		}
		return string.Empty;
	}

	public string GetStrongPointIcon(CAMP_ENUM camp)
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		string result = string.Empty;
		if (clientSpecialConf != null)
		{
			switch (camp)
			{
			case CAMP_ENUM.CAMP_A:
				result = clientSpecialConf.StrongPointCampAIcon;
				break;
			case CAMP_ENUM.CAMP_B:
				result = clientSpecialConf.StrongPointCampBIcon;
				break;
			case CAMP_ENUM.NONE_CAMP:
				result = clientSpecialConf.StrongPointNeutralIcon;
				break;
			}
		}
		return result;
	}

	public string GetWorkShopIcon(CAMP_ENUM camp)
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		string result = string.Empty;
		if (clientSpecialConf != null)
		{
			switch (camp)
			{
			case CAMP_ENUM.CAMP_A:
				result = clientSpecialConf.WorkShopCampAIcon;
				break;
			case CAMP_ENUM.CAMP_B:
				result = clientSpecialConf.WorkShopCampBIcon;
				break;
			case CAMP_ENUM.NONE_CAMP:
				result = clientSpecialConf.WorkShopNeutralIcon;
				break;
			}
		}
		return result;
	}

	public string GetBossIcon(CAMP_ENUM camp)
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		string result = string.Empty;
		if (clientSpecialConf != null)
		{
			switch (camp)
			{
			case CAMP_ENUM.CAMP_A:
				result = clientSpecialConf.BossCampAIcon;
				break;
			case CAMP_ENUM.CAMP_B:
				result = clientSpecialConf.BossCampBIcon;
				break;
			}
		}
		return result;
	}

	public void Tick(uint delTime)
	{
	}

	public static CAMP_ENUM GetElsePlayerCamp(UEElsePlayer elsePlayer)
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (elsePlayer != null && campBattleConfig != null && campBattleConfig.faction_mask.Length >= 2)
		{
			if ((elsePlayer.CampMask & campBattleConfig.faction_mask[0]) != 0)
			{
				return CAMP_ENUM.CAMP_A;
			}
			if ((elsePlayer.CampMask & campBattleConfig.faction_mask[1]) != 0)
			{
				return CAMP_ENUM.CAMP_B;
			}
		}
		return CAMP_ENUM.NONE_CAMP;
	}

	public static CAMP_ENUM GetNpcCamp(UENPC npc)
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (npc != null && campBattleConfig != null && campBattleConfig.faction_mask.Length >= 2)
		{
			if ((npc.CampMask & campBattleConfig.faction_mask[0]) != 0)
			{
				return CAMP_ENUM.CAMP_A;
			}
			if ((npc.CampMask & campBattleConfig.faction_mask[1]) != 0)
			{
				return CAMP_ENUM.CAMP_B;
			}
		}
		return CAMP_ENUM.NONE_CAMP;
	}

	public static string GetCampName(CAMP_ENUM camp)
	{
		switch (camp)
		{
		case CAMP_ENUM.CAMP_A:
			return UEGlobal.GetString("CAMPA_NAME");
		case CAMP_ENUM.CAMP_B:
			return UEGlobal.GetString("CAMPB_NAME");
		case CAMP_ENUM.NONE_CAMP:
			return UEGlobal.GetString("NOCAMP_NAME");
		default:
			return string.Empty;
		}
	}

	public static Color32 GetCampColor(CAMP_ENUM camp)
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf == null)
		{
			return Color.white;
		}
		switch (camp)
		{
		case CAMP_ENUM.CAMP_A:
			return UEUITools.CovertStringToColor(clientSpecialConf.CampAColor);
		case CAMP_ENUM.CAMP_B:
			return UEUITools.CovertStringToColor(clientSpecialConf.CampBColor);
		case CAMP_ENUM.NONE_CAMP:
			return UEUITools.CovertStringToColor(clientSpecialConf.NoCampColor);
		default:
			return Color.white;
		}
	}

	public void OnGetLeagueActivityConfigRe(GetLeagueActivityCfg_Re p)
	{
		mRemain_time = p.remain_time;
		if (UEGlobal.GetGame() != null)
		{
			mReceiveConfigTimeStamp = UEGlobal.GetGame().GetCurServStampTime();
		}
	}

	public int GetLeftTime()
	{
		if (UEGlobal.GetGame() != null)
		{
			return mRemain_time - (UEGlobal.GetGame().GetCurServStampTime() - mReceiveConfigTimeStamp);
		}
		return 0;
	}

	public List<CampAward> GetWinCampReward(CAMP_ENUM camp)
	{
		return null;
	}

	public List<CampAward> GetFailCampReward(CAMP_ENUM camp)
	{
		return null;
	}

	public List<RankAward> GetWinLeagueRankAward(CAMP_ENUM camp)
	{
		return null;
	}

	public List<RankAward> GetFailLeagueRankAward(CAMP_ENUM camp)
	{
		return null;
	}

	public List<RankAward> GetRoleRankAward(CAMP_ENUM camp)
	{
		return null;
	}

	private List<CampAward> GetAwardFormMail(uint mailId)
	{
		List<CampAward> list = new List<CampAward>();
		DATA_TYPE dt;
		SYSTEM_MAIL_CONFIG sYSTEM_MAIL_CONFIG = UEGlobal.GetDataMan().GetData(mailId, ID_SPACE.ID_SPACE_CONFIG, out dt) as SYSTEM_MAIL_CONFIG;
		if (sYSTEM_MAIL_CONFIG != null)
		{
			for (int i = 0; i < sYSTEM_MAIL_CONFIG.items.Length; i++)
			{
				if (sYSTEM_MAIL_CONFIG.items[i].item_id != 0)
				{
					CampAward campAward = new CampAward();
					campAward.AType = AwardType.Item;
					campAward.ItemId = sYSTEM_MAIL_CONFIG.items[i].item_id;
					campAward.ItemNum = sYSTEM_MAIL_CONFIG.items[i].item_count;
					list.Add(campAward);
				}
			}
			if (sYSTEM_MAIL_CONFIG.base_exp > 0)
			{
				CampAward campAward2 = new CampAward();
				campAward2.AType = AwardType.Exp;
				campAward2.BaseExp = sYSTEM_MAIL_CONFIG.base_exp;
				campAward2.ExpRatioCfgId = (uint)sYSTEM_MAIL_CONFIG.exp_ratio_cfg_id;
				list.Add(campAward2);
			}
		}
		return list;
	}

	public int GetExpByLv(CampAward award, int lv)
	{
		int result = 0;
		if (award != null && lv > 0)
		{
			DATA_TYPE dt;
			TASK_FIX_CONFIG tASK_FIX_CONFIG = UEGlobal.GetDataMan().GetData(award.ExpRatioCfgId, ID_SPACE.ID_SPACE_CONFIG, out dt) as TASK_FIX_CONFIG;
			if (tASK_FIX_CONFIG != null && lv - 1 < tASK_FIX_CONFIG.task_factor.Length)
			{
				result = (int)((float)award.BaseExp * tASK_FIX_CONFIG.task_factor[lv - 1]);
			}
		}
		return result;
	}

	public int GetSceneVarDataId(CAMP_ENUM camp)
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null)
		{
			switch (camp)
			{
			case CAMP_ENUM.CAMP_A:
				return campBattleConfig.campA_boss;
			case CAMP_ENUM.CAMP_B:
				return campBattleConfig.campB_boss;
			}
		}
		return 0;
	}

	public int GetMaxBossVaule()
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null)
		{
			return campBattleConfig.max_boss;
		}
		return 0;
	}

	public bool IsInOpenTime()
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null)
		{
			DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
			if (campBattleConfig.time_start.TimeIsOver(servLocalTime) && !campBattleConfig.time_end.TimeIsOver(servLocalTime))
			{
				return true;
			}
		}
		return false;
	}

	public DateTime GetNextOpenTime()
	{
		DateTime dateTime = default(DateTime);
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null && campBattleConfig.time_start.IsValid())
		{
			DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
			dateTime = new DateTime(servLocalTime.Year, servLocalTime.Month, servLocalTime.Day, campBattleConfig.time_start.hour, campBattleConfig.time_start.minute, campBattleConfig.time_start.second);
			if (campBattleConfig.time_start.weekday != -1)
			{
				int num = (int)servLocalTime.DayOfWeek;
				if (num == 0)
				{
					num = 7;
				}
				num = campBattleConfig.time_start.weekday - num;
				if (num < 0)
				{
					num += 7;
				}
				dateTime = dateTime.AddDays(num);
			}
			if (dateTime < servLocalTime)
			{
				dateTime = dateTime.AddDays(7.0);
			}
		}
		return dateTime;
	}

	public void GetRefreshTime()
	{
	}
}
