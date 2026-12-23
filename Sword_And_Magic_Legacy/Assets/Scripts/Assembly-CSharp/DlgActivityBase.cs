using System.Collections.Generic;
using UnityEngine;

public class DlgActivityBase : DlgPanel
{
	public DlgScrollView ActivityView;

	private UEActivityMan mActivityMan;

	private UECounter mCounterForRedPoint;

	private List<UEActivity> mShowActivityLst;

	protected ACTIVITY_PARENT_TYPE mParentType;

	public override void OnInit()
	{
		base.OnInit();
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
		mActivityMan = UEGlobal.GetActivityMan();
	}

	public override void OnShow()
	{
		base.OnShow();
		mShowActivityLst = mActivityMan.GetActivitysByParentType(mParentType);
		if (ActivityView != null)
		{
			ActivityView.Init(mShowActivityLst.Count, OnInitGridCell, OnSelectGridCell);
			ActivityView.UpdateView();
		}
	}

	private void OnInitGridCell(DlgGridCell cell, int cellIndex)
	{
		DlgActivityCell dlgActivityCell = cell as DlgActivityCell;
		if (dlgActivityCell != null && mActivityMan != null)
		{
			dlgActivityCell.SetActivity(mShowActivityLst[cellIndex]);
		}
	}

	private void OnSelectGridCell(DlgGridCell cell, int cellIndex)
	{
		DlgActivityCell dlgActivityCell = cell as DlgActivityCell;
		if (!(dlgActivityCell != null))
		{
			return;
		}
		UEActivity activity = dlgActivityCell.GetActivity();
		if (activity == null)
		{
			return;
		}
		activity.CheckShowRedPointNew();
		ACTIVITY_OPEN_STATE tempOpenState = dlgActivityCell.GetTempOpenState();
		ACTIVITY_OPEN_STATE aCTIVITY_OPEN_STATE = ((tempOpenState != ACTIVITY_OPEN_STATE.FINISH) ? activity.GetActivityOpenState(true) : activity.GetActivityOpenState());
		if (tempOpenState != aCTIVITY_OPEN_STATE)
		{
			dlgActivityCell.Refresh();
		}
		if (aCTIVITY_OPEN_STATE != ACTIVITY_OPEN_STATE.LOCK)
		{
			UEActivityMan activityMan = UEGlobal.GetActivityMan();
			if (activityMan != null)
			{
				activityMan.OpenByActivity(activity);
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (mShowActivityLst == null || !(ActivityView != null))
		{
			return;
		}
		for (int i = 0; i < mShowActivityLst.Count; i++)
		{
			if (mShowActivityLst[i].ActivityID == num)
			{
				ActivityView.SelectCell(i);
				break;
			}
		}
	}

	private void CheckRedPoint()
	{
		if (UEGlobal.GetActivityMan() == null || ActivityView == null)
		{
			return;
		}
		Dictionary<int, bool> redPointActivity = UEGlobal.GetActivityMan().RedPointActivity;
		List<DlgGridCell> cellList = ActivityView.GetCellList();
		int num = 0;
		bool value = false;
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgActivityCell dlgActivityCell = cellList[i] as DlgActivityCell;
			if (dlgActivityCell != null)
			{
				num = dlgActivityCell.GetActivityId();
				if (redPointActivity.TryGetValue(num, out value))
				{
					dlgActivityCell.ShowRedPoint(value, DlgButton.RedPointType.New);
				}
			}
		}
	}

	public DlgActivityCell GetActivityCellByID(int activityId)
	{
		List<DlgGridCell> cellList = ActivityView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgActivityCell dlgActivityCell = cellList[i] as DlgActivityCell;
			if (dlgActivityCell != null && activityId == dlgActivityCell.GetActivityId())
			{
				return dlgActivityCell;
			}
		}
		return null;
	}

	public DlgActivityCell GetActivityCellByOpenType(ACTIVITY_TYPE activityType)
	{
		List<DlgGridCell> cellList = ActivityView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgActivityCell dlgActivityCell = cellList[i] as DlgActivityCell;
			if (dlgActivityCell != null && activityType == dlgActivityCell.GetActivityOpenType())
			{
				return dlgActivityCell;
			}
		}
		return null;
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounterForRedPoint != null && mCounterForRedPoint.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			CheckRedPoint();
			mCounterForRedPoint.Reset();
		}
	}
}
