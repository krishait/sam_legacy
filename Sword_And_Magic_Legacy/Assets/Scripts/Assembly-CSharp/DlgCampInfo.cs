using System.Collections.Generic;
using GNET;
using GNET.Rpcdata;

public class DlgCampInfo : DlgPanel
{
	public UILabel MyRankLabel;

	public UILabel MyScoreLable;

	public DlgGridView RankGridView;

	private List<CampRoleRank> mRankInfo;

	public void SetInfo(GetCampRoleRank_Re info)
	{
		if (MyRankLabel != null)
		{
			if (info.my_rank.rank == 0)
			{
				MyRankLabel.text = UEGlobal.GetString("NO_RANK");
			}
			else
			{
				MyRankLabel.text = info.my_rank.rank.ToString();
			}
		}
		if (MyScoreLable != null)
		{
			MyScoreLable.text = info.my_rank.score.ToString();
		}
		mRankInfo = new List<CampRoleRank>();
		for (int i = 0; i < info.role_ranks.Count; i++)
		{
			CampRoleRank item = info.role_ranks[i] as CampRoleRank;
			mRankInfo.Add(item);
		}
		if (RankGridView != null)
		{
			RankGridView.Init(mRankInfo.Count, RankCellCreate);
			RankGridView.UpdateView();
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
}
