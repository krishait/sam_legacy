public class DlgLeagueWelfare : DlgPanel
{
	public DlgGridView AwardGridVeiw;

	public UILabel LeftTimeLabel;

	private UESkillLeagueMan.LeagueWelfare[] mWelfares;

	public override void OnInit()
	{
		base.OnInit();
		Refresh();
	}

	public void Refresh()
	{
		if (AwardGridVeiw != null && UEGlobal.GetSkillLeagueMan() != null)
		{
			mWelfares = UEGlobal.GetSkillLeagueMan().GetLeagueWelfares();
			AwardGridVeiw.Init(mWelfares.Length, OnCreateAwardCell);
			AwardGridVeiw.UpdateView();
		}
	}

	private void OnCreateAwardCell(DlgGridCell cell, int index)
	{
		DlgLeagueWelfareCell dlgLeagueWelfareCell = cell as DlgLeagueWelfareCell;
		if (dlgLeagueWelfareCell != null)
		{
			dlgLeagueWelfareCell.Init(mWelfares[index]);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (LeftTimeLabel != null)
		{
			int num = UETimeUtil.GetOneDayTotalSeconds() - UETimeUtil.GetTodayPassSeconds(true);
			if (num > 0)
			{
				LeftTimeLabel.text = UIUtility.TimeToString(num);
			}
			else
			{
				LeftTimeLabel.text = string.Empty;
			}
		}
	}

	protected override void BackButtonOnClick()
	{
		base.BackButtonOnClick();
	}
}
