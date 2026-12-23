using System;
using System.Collections.Generic;
using GNET;
using GNET.Rpcdata;
using UnityEngine;

public class DlgCampResult : DlgPanel
{
	public DlgContainer WinRoot;

	public DlgContainer FailRoot;

	public int ShowTimeSecond = 3;

	public DlgScrollView RankView;

	public UILabel MyRankLabel;

	public UILabel MyScoreLabel;

	private List<CampRoleRank> mRankInfo;

	private UECounter mCounter;

	private DateTime mShowDate;

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 1000u;
		mShowDate = UEGlobal.GetGame().GetServLocalTime();
	}

	public void SetWinCamp(UECampBattleMan.CAMP_ENUM camp)
	{
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (campBattleMan == null)
		{
			return;
		}
		UECampBattleMan.CAMP_ENUM hostPlayerCamp = UECampBattleMan.GetHostPlayerCamp();
		if (hostPlayerCamp == camp)
		{
			if (WinRoot != null)
			{
				WinRoot.Show();
			}
			if (FailRoot != null)
			{
				FailRoot.Hide();
			}
		}
		else
		{
			if (WinRoot != null)
			{
				WinRoot.Hide();
			}
			if (FailRoot != null)
			{
				FailRoot.Show();
			}
		}
	}

	public void SetInfo(GetCampRoleRank_Re info)
	{
		if (MyRankLabel != null)
		{
			MyRankLabel.text = info.my_rank.rank.ToString();
		}
		if (MyScoreLabel != null)
		{
			MyScoreLabel.text = info.my_rank.score.ToString();
		}
		mRankInfo = new List<CampRoleRank>();
		for (int i = 0; i < info.role_ranks.Count; i++)
		{
			CampRoleRank item = info.role_ranks[i] as CampRoleRank;
			mRankInfo.Add(item);
		}
		if (RankView != null)
		{
			RankView.Init(mRankInfo.Count, RankCellCreate);
			RankView.UpdateView();
		}
	}

	private void RankCellCreate(DlgGridCell cell, int index)
	{
		DlgCampInfoCell dlgCampInfoCell = cell as DlgCampInfoCell;
		if (dlgCampInfoCell != null)
		{
			dlgCampInfoCell.SetInfo(mRankInfo[index]);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter == null)
		{
			return;
		}
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter.IncCounter(cnt))
		{
			mCounter.Reset();
			DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
			if ((servLocalTime - mShowDate).TotalSeconds > (double)ShowTimeSecond)
			{
				Close();
			}
		}
	}
}
