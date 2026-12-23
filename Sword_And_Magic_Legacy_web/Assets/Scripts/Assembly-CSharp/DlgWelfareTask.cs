using System.Collections.Generic;
using UEWelfare;

public class DlgWelfareTask : DlgWelfareBase
{
	public DlgScrollView DayView;

	public DlgTabView TabView;

	public DlgScrollView TaskView;

	public UILabel TimeLabel;

	private int mCurDayIndex = -1;

	private int mCurTabIndex = -1;

	private UECounter mCounter;

	private UEGame mGame;

	private List<UEWelfareDayTask.DayTaskActivity> mDays;

	private UIDataWelfareTask dayTask;

	private UEWelfareDayTask mWelfareDayTask;

	private List<UEWelfareDayTask.DayTaskActivity> mDayTaskActivityLst;

	private bool hasRedPoint;

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 500u;
		mGame = UEGlobal.GetGame();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mGame != null && mCounter != null && mWelfareDayTask != null && mCounter.IncCounter(mGame.TickTime))
		{
			RefreshTime();
			mCounter.Reset();
		}
	}

	private void RefreshTime()
	{
		if (mWelfareDayTask == null)
		{
			return;
		}
		if (TimeLabel != null)
		{
			TimeLabel.text = mWelfareDayTask.GetLeftTimeDesc(UEWelfareBase.LeftTimeFormart.Days);
		}
		if (mDayTaskActivityLst == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < mDayTaskActivityLst.Count; i++)
		{
			bool flag2 = false;
			int typeCount = mDayTaskActivityLst[i].GetTypeCount();
			for (int j = 0; j < typeCount; j++)
			{
				bool flag3 = mDayTaskActivityLst[i].HaveAwardGetByTabIndex(j);
				if (i == mCurDayIndex && TabView != null)
				{
					DlgGridCell cell = TabView.GetCell(j);
					if (cell != null)
					{
						cell.ShowRedPoint(flag3, DlgButton.RedPointType.Yellow);
					}
				}
				if (flag3)
				{
					flag2 = true;
					if (i != mCurDayIndex)
					{
						break;
					}
				}
			}
			if (DayView != null)
			{
				DlgGridCell cell2 = DayView.GetCell(i);
				if (cell2 != null)
				{
					cell2.ShowRedPoint(flag2, DlgButton.RedPointType.Yellow);
				}
			}
			if (flag2)
			{
				flag = true;
			}
		}
		if (flag != hasRedPoint)
		{
			hasRedPoint = flag;
			DlgWelfare dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfare>();
			if (dialog != null)
			{
				dialog.SpecialShowRedPoint(hasRedPoint, mWelfareDayTask.GetID());
			}
		}
	}

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (mWelfareDayTask == null)
		{
			return;
		}
		mDayTaskActivityLst = mWelfareDayTask.GetDayTaskActivity();
		if (TimeLabel != null)
		{
			TimeLabel.text = mWelfareDayTask.GetLeftTimeDesc(UEWelfareBase.LeftTimeFormart.Days);
		}
		mDays = mWelfareDayTask.GetDayTaskActivity();
		if (mDays != null && DayView != null)
		{
			if (mDays.Count > 1)
			{
				DayView.Show(true);
				DayView.Init(mDays.Count, OnDayViewCellCreate, OnDayViewCellSelect);
				DayView.UpdateView(0);
			}
			else
			{
				DayView.Show(false);
				if (mDays.Count > 0)
				{
					mCurDayIndex = 0;
					mCurTabIndex = -1;
					RefreshTabView();
				}
			}
		}
		RefreshTime();
	}

	protected override void ChangeWelfareType()
	{
		if (mWelfare != null && mWelfare.GetWelfareType() == WelfareType.WELFARE_DAYTASK)
		{
			mWelfareDayTask = mWelfare as UEWelfareDayTask;
		}
	}

	private void OnDayViewCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = string.Format(UEGlobal.GetString("WELFARE_DAY"), (index + 1).ToString());
		}
	}

	private void OnDayViewCellSelect(DlgGridCell cell, int index)
	{
		if (index != mCurDayIndex)
		{
			mCurDayIndex = index;
			RefreshTabView();
		}
	}

	private void RefreshTabView()
	{
		dayTask = mDays[mCurDayIndex].GetUIData();
		if (!(TabView != null) || dayTask == null)
		{
			return;
		}
		if (dayTask.lst.Count == 1)
		{
			TabView.Show(false);
			mCurTabIndex = 0;
			if (TaskView != null)
			{
				TaskView.Init(dayTask.lst[0].taskIdLst.Count, OnTaskViewCellCreate);
				TaskView.UpdateView();
			}
			return;
		}
		int defaultSelectedIndex = 0;
		if (mCurTabIndex >= 0 && mCurTabIndex < dayTask.lst.Count)
		{
			defaultSelectedIndex = mCurTabIndex;
			mCurTabIndex = -1;
		}
		TabView.Show(true);
		TabView.Init(dayTask.lst.Count, OnTabViewCellCreate, OnTabViewCellSelect);
		TabView.UpdateView(defaultSelectedIndex);
	}

	private void OnTabViewCellCreate(DlgGridCell cell, int index)
	{
		DlgTabCell dlgTabCell = cell as DlgTabCell;
		if (dlgTabCell != null)
		{
			dlgTabCell.Init(dayTask.lst[index].typeName);
		}
	}

	private void OnTabViewCellSelect(DlgGridCell cell, int index)
	{
		if (mCurTabIndex != index)
		{
			mCurTabIndex = index;
			if (mCurTabIndex < dayTask.lst.Count && TaskView != null)
			{
				TaskView.Init(dayTask.lst[mCurTabIndex].taskIdLst.Count, OnTaskViewCellCreate);
				TaskView.UpdateView();
			}
		}
	}

	private void OnTaskViewCellCreate(DlgGridCell cell, int index)
	{
		DlgWelfareTaskCell dlgWelfareTaskCell = cell as DlgWelfareTaskCell;
		if (dlgWelfareTaskCell != null && mCurTabIndex < dayTask.lst.Count && dayTask.lst[mCurTabIndex].taskIdLst != null && index < dayTask.lst[mCurTabIndex].taskIdLst.Count)
		{
			dlgWelfareTaskCell.InitTask((uint)dayTask.lst[mCurTabIndex].taskIdLst[index]);
		}
	}

	public void TaskRefresh(uint taskId)
	{
		if (!(TaskView != null))
		{
			return;
		}
		int cellCount = TaskView.GetCellCount();
		DlgWelfareTaskCell dlgWelfareTaskCell = null;
		for (int i = 0; i < cellCount; i++)
		{
			dlgWelfareTaskCell = TaskView.GetCell(i) as DlgWelfareTaskCell;
			if (dlgWelfareTaskCell != null)
			{
				dlgWelfareTaskCell.TaskRefresh(taskId);
			}
		}
	}
}
