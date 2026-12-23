public class DlgWelfareContiLogin : DlgWelfareSingleOper
{
	public DlgSimpleGridView LoginView;

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (LoginView != null)
		{
			LoginView.Init(OnInitLoginCell);
		}
	}

	private void OnInitLoginCell(DlgGridCell cell, int index)
	{
		DlgWelfareBatchAwardCellSingle dlgWelfareBatchAwardCellSingle = cell as DlgWelfareBatchAwardCellSingle;
		if (dlgWelfareBatchAwardCellSingle != null && index >= 0 && index < mActivity.GetAwards().Count)
		{
			dlgWelfareBatchAwardCellSingle.Init(mActivity.GetAwards()[index]);
		}
	}
}
