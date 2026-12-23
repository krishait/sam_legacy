public class UELeagueBossActivity : UELeagueActivityBase
{
	private UEGSS2CLeagueBossActivityInfo mGsCmd;

	private UELeagueBoss mLeagueBoss;

	protected uint mAddedBeginTime;

	public UELeagueBossActivity(UELeagueActivityMan.LeagueActivityType type)
		: base(type)
	{
	}

	public override void SetCmd(UEGSCmd gsCmd)
	{
		mGsCmd = gsCmd as UEGSS2CLeagueBossActivityInfo;
		if (mGsCmd != null && UEGlobal.GetLeagueBossMan() != null)
		{
			mLeagueBoss = UEGlobal.GetLeagueBossMan().GetBoss(mGsCmd.boss_id);
		}
		mAddedBeginTime = 0u;
	}

	public override uint GetRelateTaskID()
	{
		return 0u;
	}

	protected override int InitTotalSeconds()
	{
		return 0;
	}

	protected override int InitEndTimeSeconds()
	{
		return 0;
	}

	public override long GetSelfID()
	{
		return -1L;
	}

	public override string GetDlgName()
	{
		return "DlgLeagueBossActivity";
	}

	public override string GetPushDlgName()
	{
		return "DlgLeagueBossPush";
	}

	public override int GetLeftSecond()
	{
		if (mGsCmd != null)
		{
			return (int)((float)mGsCmd.left_time - (float)mAddedBeginTime / 1000f);
		}
		return int.MaxValue;
	}

	public override int GetTotalSeconds()
	{
		if (mLeagueBoss != null)
		{
			return mLeagueBoss.GetBossWarTime();
		}
		return 0;
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		if (mGsCmd != null)
		{
			mAddedBeginTime += deltime;
		}
	}
}
