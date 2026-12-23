using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgLeagueActivityBase : DlgPanel
{
	public DlgGridView LeagueView;

	public UILabel TimeLabel;

	public UISlider TimeProgress;

	public UILabel ExpLabel;

	public UISlider ExpProgress;

	public DlgButton HelpBtn;

	public GameObject HelpInfoObj;

	public GameObject NoInfoTip;

	protected UELeagueActivityBase mLeagueActivity;

	protected List<UELeagueActivityBase.ActivityInfoBase> mInfos;

	private UECounter mSlowTickCounter;

	private const int SLOW_TICK_FRAME_INTERNAL = 1000;

	public override void OnInit()
	{
		base.OnInit();
		mSlowTickCounter = new UECounter();
		mSlowTickCounter.period = 1000u;
		if (HelpBtn != null)
		{
			HelpBtn.SetOnPressDownCallback(HelpBtnOnPressDown);
			HelpBtn.SetOnPressUpCallback(HelpBtnOnPressUp);
		}
		ShowHelp(false);
		Refresh();
	}

	private void HelpBtnOnPressDown()
	{
		ShowHelp(true);
	}

	private void HelpBtnOnPressUp()
	{
		ShowHelp(false);
	}

	private void ShowHelp(bool isShow)
	{
		if (HelpInfoObj != null)
		{
			HelpInfoObj.SetActive(isShow);
		}
	}

	public virtual void Refresh()
	{
		mLeagueActivity = UEGlobal.GetLeagueActivityMan().GetCurActivity();
		if (mLeagueActivity == null)
		{
			UELogMan.LogError("mLeagueActivity == null");
			Hide();
			return;
		}
		if (LeagueView != null)
		{
			mInfos = mLeagueActivity.GetActivityInfos();
			if (mInfos != null)
			{
				LeagueView.Init(mInfos.Count, OnCreateCell, OnSelectCell);
				if (NoInfoTip != null)
				{
					NoInfoTip.SetActive(false);
				}
			}
			else
			{
				LeagueView.Init(0, null);
				if (NoInfoTip != null)
				{
					NoInfoTip.SetActive(true);
				}
			}
			LeagueView.UpdateView();
		}
		SlowRefresh();
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgLeagueActivityCellBase dlgLeagueActivityCellBase = cell as DlgLeagueActivityCellBase;
		if (dlgLeagueActivityCellBase != null)
		{
			dlgLeagueActivityCellBase.Init(mInfos[index]);
		}
	}

	protected virtual void OnSelectCell(DlgGridCell cell, int index)
	{
	}

	protected override void Tick()
	{
		base.Tick();
		if (mSlowTickCounter != null)
		{
			mSlowTickCounter.IncCounter((uint)(Time.deltaTime * 1000f));
			if (mSlowTickCounter.IsFull())
			{
				mSlowTickCounter.Reset();
				SlowRefresh();
			}
		}
	}

	private void SlowRefresh()
	{
		if (ExpLabel != null)
		{
			ExpLabel.text = mLeagueActivity.GetRalateTaskExp().ToString();
		}
		if (ExpProgress != null)
		{
			ExpProgress.value = mLeagueActivity.GetRalateTaskProgress();
		}
		if (TimeLabel != null)
		{
			if (mLeagueActivity.GetLeftSecond() == int.MaxValue)
			{
				TimeLabel.text = string.Empty;
			}
			else
			{
				TimeLabel.text = UIUtility.TimeToString(mLeagueActivity.GetLeftSecond());
			}
		}
		if (TimeProgress != null)
		{
			TimeProgress.value = (float)mLeagueActivity.GetLeftSecond() / (float)mLeagueActivity.GetTotalSeconds();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mInfos = null;
	}
}
