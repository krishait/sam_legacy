using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;

public class UELeagueBossMan
{
	private List<UELeagueBoss> mLstBoss;

	public bool Init()
	{
		LEAGUE_ACTIVITY_CONFIG leagueActivityConfig = UEDataUtil.GetLeagueActivityConfig();
		if (leagueActivityConfig != null)
		{
			mLstBoss = new List<UELeagueBoss>();
			for (int i = 0; i < leagueActivityConfig.arr_league_boss.Length; i++)
			{
				if (UEGlobal.GetUIMiscConf() != null && UEGlobal.GetUIMiscConf().LstLeagueBossConf != null && i >= 0 && i < UEGlobal.GetUIMiscConf().LstLeagueBossConf.Count)
				{
					UELeagueBoss item = new UELeagueBoss(leagueActivityConfig.arr_league_boss[i], UEGlobal.GetUIMiscConf().LstLeagueBossConf[i]);
					mLstBoss.Add(item);
				}
			}
			return true;
		}
		return false;
	}

	public void Tick(uint deltime)
	{
	}

	public List<UELeagueBoss> GetBossLst()
	{
		return mLstBoss;
	}

	public void SetLeagueBossInfo(RpcDataVector<LeagueBossInfo> boss_infos)
	{
		if (mLstBoss == null)
		{
			return;
		}
		for (int i = 0; i < mLstBoss.Count; i++)
		{
			if (mLstBoss[i] != null && i >= 0 && i < boss_infos.Count)
			{
				mLstBoss[i].SetBossInfo((LeagueBossInfo)boss_infos[i]);
			}
		}
	}

	public UELeagueBoss GetBoss(uint bossID)
	{
		if (mLstBoss != null)
		{
			for (int i = 0; i < mLstBoss.Count; i++)
			{
				if (mLstBoss[i] != null && mLstBoss[i].GetBossD() == bossID)
				{
					return mLstBoss[i];
				}
			}
		}
		return null;
	}
}
