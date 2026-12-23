using System.Collections.Generic;

public class DlgCampAwardInfo : DlgPanel
{
	public UILabel NameLabel;

	public DlgScrollView AwardView;

	private List<UECampBattleMan.RankAward> mAwards;

	public void SetInfo(List<UECampBattleMan.RankAward> awards)
	{
		mAwards = awards;
		if (AwardView != null)
		{
			AwardView.Init(mAwards.Count, CreateAwardCell);
			AwardView.UpdateView();
		}
	}

	private void CreateAwardCell(DlgGridCell cell, int index)
	{
		DlgCampAwardInfoCell dlgCampAwardInfoCell = cell as DlgCampAwardInfoCell;
		if (dlgCampAwardInfoCell != null)
		{
			dlgCampAwardInfoCell.SetInfo(mAwards[index]);
		}
	}

	public void SetName(string desc)
	{
		if (NameLabel != null)
		{
			NameLabel.text = desc;
		}
	}
}
