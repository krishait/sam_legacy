public class DlgLeaguePowerCell : DlgGridCell
{
	public DlgSimpleGridView CheckView;

	public UILabel NameLabel;

	private LeagueRight mRight;

	public void Init(LeagueRight right)
	{
		mRight = right;
		if (NameLabel != null)
		{
			NameLabel.text = mRight.GetRightName();
		}
		if (CheckView != null)
		{
			CheckView.Init(OnInitGridCell);
			CheckView.UpdateView();
		}
	}

	private void OnInitGridCell(DlgGridCell cell, int index)
	{
		DlgLeaguePowerRightCell dlgLeaguePowerRightCell = cell as DlgLeaguePowerRightCell;
		if (dlgLeaguePowerRightCell != null)
		{
			dlgLeaguePowerRightCell.SetRight(mRight.GetCasteRight((LEAGUE_CASTES)(index + 1)));
		}
	}
}
