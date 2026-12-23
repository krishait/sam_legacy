using UEEngine;
using UEMatterDef;

public class UEMatterMine : UEMatter
{
	public enum MINE_STATUS
	{
		STATUS_UNLOCK = 0,
		STATUS_LOCKED = 1,
		STATUS_COOLING = 2
	}

	public enum MINE_HOME_TYPE
	{
		NONE = 0,
		GIFT = 1
	}

	public MINE_CONFIG MineConf { get; set; }

	public MINE_STATUS Status { get; set; }

	public long GatheringPlayer { get; set; }

	public UEMatterMine(UEMatterMan man)
		: base(man)
	{
	}

	public override bool Init(InfoMatter info)
	{
		if (base.Init(info))
		{
			if (MineConf != null && MineConf.home_type == 1)
			{
				UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
				if (homelandMan != null)
				{
					homelandMan.ResetHomeGiftHigh(this);
				}
			}
			return true;
		}
		return false;
	}

	public override bool InitDataConfig(uint tid, long mid)
	{
		if (!base.InitDataConfig(tid, mid))
		{
			return false;
		}
		DATA_TYPE dt;
		MineConf = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MINE_CONFIG;
		if (MineConf != null)
		{
			mMatterName = MineConf.name;
			if (string.IsNullOrEmpty(mMatterModelPath))
			{
				mMatterModelPath = UEGlobal.GetDataMan().GetPathByID(MineConf.file_matter);
			}
		}
		return true;
	}

	protected override void OnMatterModelLoaded(UEEntityMessageParam param)
	{
		base.OnMatterModelLoaded(param);
		PlayAction(MATTER_ACTION.ACT_BORN);
	}

	public override bool CanTouch()
	{
		if (MineConf == null)
		{
			return false;
		}
		float start_gather_dist = MineConf.start_gather_dist;
		if (base.DistToHost >= start_gather_dist)
		{
			return false;
		}
		return true;
	}

	public override bool ShowTitleName()
	{
		if (MineConf != null && MineConf.home_type == 1 && UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
		{
			return false;
		}
		return true;
	}

	public override uint GatherCheck(bool keeping = false, uint checkmask = uint.MaxValue)
	{
		if (MineConf == null)
		{
			return uint.MaxValue;
		}
		if ((checkmask & 1) != 0)
		{
			float num = ((!keeping) ? MineConf.start_gather_dist : (MineConf.stop_gather_dist * 2f));
			if (MineConf.home_type == 1)
			{
				if (base.DistToHostH >= num)
				{
					return 1u;
				}
			}
			else if (base.DistToHost >= num)
			{
				return 1u;
			}
		}
		if ((checkmask & 2) != 0 && Status != MINE_STATUS.STATUS_UNLOCK)
		{
			return 2u;
		}
		if ((checkmask & 4) != 0 && GatheringPlayer != 0)
		{
			return 4u;
		}
		if ((checkmask & 8) != 0 && MineConf.taskID != 0)
		{
			bool flag = true;
			bool flag2 = false;
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null || hostTaskMan.GetActiveTaskByID(MineConf.taskID) == null)
			{
				flag = false;
			}
			if (MineConf.taskID2 != 0)
			{
				flag2 = true;
				if (hostTaskMan == null || hostTaskMan.GetActiveTaskByID(MineConf.taskID2) == null)
				{
					flag2 = false;
				}
			}
			if (!flag && !flag2)
			{
				return 8u;
			}
		}
		if ((checkmask & 0x10) != 0 && MineConf.is_league_mine != 0 && !UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_DINNER_APPLY))
		{
			return 16u;
		}
		if (MineConf.instance_tid_when_success != 0)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig((uint)MineConf.instance_tid_when_success);
			if (dungeonConfig == null)
			{
				return uint.MaxValue;
			}
			if (dungeonConfig.type == 1 && dungeonConfig.min_team_members > 1)
			{
				if ((checkmask & 0x20) != 0 && (hostPlayer == null || hostPlayer.Team == null))
				{
					return 32u;
				}
				if ((checkmask & 0x40) != 0 && (hostPlayer == null || hostPlayer.Team == null || hostPlayer.Team.GetLeaderId() != hostPlayer.CID))
				{
					return 64u;
				}
			}
		}
		if (MineConf.is_faction_limited != 0 && (checkmask & 0x80) != 0)
		{
			bool flag3 = false;
			UEHostPlayer hostPlayer2 = UEGlobal.GetHostPlayer();
			for (int i = 0; i < MineConf.faction_conf.Length; i++)
			{
				if ((hostPlayer2.CampMask & MineConf.faction_conf[i].faction_mask) != 0)
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				return 128u;
			}
		}
		if ((checkmask & 0x100) != 0 && MineConf.home_type == 1)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && UEGlobal.GetHostPlayerID() == homelandMan.CurrentHouseOwnerId)
			{
				return 256u;
			}
		}
		return 0u;
	}
}
