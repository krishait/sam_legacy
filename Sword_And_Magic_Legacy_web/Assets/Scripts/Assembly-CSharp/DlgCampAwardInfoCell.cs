public class DlgCampAwardInfoCell : DlgGridCell
{
	public UILabel RankLabel;

	public DlgGridView AwardView;

	private UECampBattleMan.RankAward mRankAward;

	private UECampBattleMan mCampBattleMan;

	public void SetInfo(UECampBattleMan.RankAward rankAward)
	{
		mCampBattleMan = UEGlobal.GetCampBattleMan();
		mRankAward = rankAward;
		if (rankAward == null)
		{
			return;
		}
		if (RankLabel != null)
		{
			if (rankAward.MinRank == rankAward.MaxRank)
			{
				RankLabel.text = string.Format(UEGlobal.GetString("CAMP_AWARD_RANK_1"), rankAward.MinRank);
			}
			else
			{
				RankLabel.text = string.Format(UEGlobal.GetString("CAMP_AWARD_RANK"), rankAward.MinRank, rankAward.MaxRank);
			}
		}
		if (AwardView != null)
		{
			AwardView.Init(mRankAward.Awards.Count, AwardCellCreate);
			AwardView.UpdateView();
		}
	}

	private void AwardCellCreate(DlgGridCell cell, int index)
	{
		DlgAwardCell dlgAwardCell = cell as DlgAwardCell;
		if (!(dlgAwardCell != null))
		{
			return;
		}
		if (mRankAward.Awards[index].AType == AwardType.Exp)
		{
			if (mCampBattleMan != null)
			{
				dlgAwardCell.InitAward(AwardType.Exp, mCampBattleMan.GetExpByLv(mRankAward.Awards[index], UEGlobal.GetHostPlayerLevel()));
			}
		}
		else
		{
			dlgAwardCell.InitAward(mRankAward.Awards[index].AType, mRankAward.Awards[index].ItemNum, mRankAward.Awards[index].ItemId);
		}
	}
}
