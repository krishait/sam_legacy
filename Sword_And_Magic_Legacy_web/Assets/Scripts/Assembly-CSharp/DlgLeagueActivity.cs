using System.Collections.Generic;

public class DlgLeagueActivity : DlgChild
{
	public const int SHOW_LEAGUE_ACTIVITY_NUM = 2;

	public DlgScrollView ActivityView;

	private UEActivity mActivity;

	private List<uint> mChildTasks;

	public override void OnInit()
	{
		base.OnInit();
		RefreshActivity();
	}

	public void RefreshActivity()
	{
		if (ActivityView != null)
		{
			if (UEGlobal.GetActivityMan() != null)
			{
				mActivity = UEGlobal.GetActivityMan().GetActivity(UEActivity.GetLeagueActivityID());
			}
			if (mActivity != null)
			{
				mChildTasks = mActivity.GetRelateChildTasks();
				ActivityView.Init(mChildTasks.Count, OnCreateCell, OnSelectCell);
				ActivityView.UpdateView();
			}
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgLeagueActivityCell dlgLeagueActivityCell = cell as DlgLeagueActivityCell;
		if (dlgLeagueActivityCell != null)
		{
			dlgLeagueActivityCell.Init(mActivity, mChildTasks[index]);
		}
	}

	private void OnSelectCell(DlgGridCell cell, int index)
	{
	}

	public UEActivity GetActivity()
	{
		return mActivity;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildTasks = null;
	}
}
