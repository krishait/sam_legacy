using System.Collections.Generic;

public class UELeagueDinner : UELeagueActivityBase
{
	public class DonationInfo : ActivityInfoBase
	{
		private UEGSS2CLeagueDinnerInfo.DonationInfo mDonationInfo;

		public DonationInfo(UELeagueActivityBase activity)
		{
			mLeagueActivity = activity;
		}

		public void SetCmdData(UEGSS2CLeagueDinnerInfo.DonationInfo donationInfo)
		{
			mDonationInfo = donationInfo;
		}

		public override string GetName()
		{
			if (mDonationInfo != null)
			{
				return UEGlobal.GetPlayerName(mDonationInfo.player_id, true);
			}
			return null;
		}

		public override long GetID()
		{
			if (mDonationInfo != null)
			{
				return mDonationInfo.player_id;
			}
			return 0L;
		}

		public override int GetValue()
		{
			if (mDonationInfo != null)
			{
				return mDonationInfo.donation;
			}
			return 0;
		}
	}

	public static bool IsWaitingNav;

	private UEGSS2CLeagueDinnerInfo mGsCmd;

	public UELeagueDinner(UELeagueActivityMan.LeagueActivityType type)
		: base(type)
	{
	}

	public override void SetCmd(UEGSCmd gsCmd)
	{
		mGsCmd = gsCmd as UEGSS2CLeagueDinnerInfo;
		if (mGsCmd.infos != null)
		{
			mInfos.Clear();
			for (int i = 0; i < mGsCmd.infos.Length; i++)
			{
				DonationInfo donationInfo = new DonationInfo(this);
				donationInfo.SetCmdData(mGsCmd.infos[i]);
				mInfos.Add(donationInfo);
			}
		}
		else if (GetDinnerLevel() > 1)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_DINNER_LEVEL_UP"), DlgTipMan.MessageType.SUCCES);
		}
	}

	public override uint GetRelateTaskID()
	{
		return UELeagueActivityMan.GetLeagueRelateTaskID(UELeagueActivityMan.LeagueActivityType.Dinner);
	}

	protected override int InitTotalSeconds()
	{
		List<WEEKDAY_TIME> leagueDinnerEndTime = UELeagueActivityMan.GetLeagueDinnerEndTime();
		List<WEEKDAY_TIME> leagueDinnerStartTime = UELeagueActivityMan.GetLeagueDinnerStartTime();
		if (leagueDinnerEndTime.Count > 0 && leagueDinnerStartTime.Count > 0)
		{
			return UETimeUtil.GetWeekdayTotalSeconds(leagueDinnerEndTime[0]) - UETimeUtil.GetWeekdayTotalSeconds(leagueDinnerStartTime[0]);
		}
		return 0;
	}

	protected override int InitEndTimeSeconds()
	{
		List<WEEKDAY_TIME> leagueDinnerEndTime = UELeagueActivityMan.GetLeagueDinnerEndTime();
		if (leagueDinnerEndTime.Count > 0)
		{
			return UETimeUtil.GetWeekdayTotalSeconds(leagueDinnerEndTime[0]);
		}
		return 0;
	}

	public override long GetSelfID()
	{
		return UEGlobal.GetHostPlayerID();
	}

	public override string GetDlgName()
	{
		return "DlgLeagueDinner";
	}

	public int GetDinnerLevel()
	{
		if (mGsCmd != null)
		{
			return 1 + (int)(mGsCmd.dinner_cash / GetDonateCost());
		}
		return 0;
	}

	public uint GetDonateCost()
	{
		LEAGUE_ACTIVITY_CONFIG leagueActivityConfig = UEDataUtil.GetLeagueActivityConfig();
		if (leagueActivityConfig != null)
		{
			return leagueActivityConfig.banquet_levelup_cash_required;
		}
		return 0u;
	}

	public override string GetPushDlgName()
	{
		return "DlgLeagueDinnerPush";
	}
}
