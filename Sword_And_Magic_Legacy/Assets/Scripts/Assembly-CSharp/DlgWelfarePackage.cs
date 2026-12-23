public class DlgWelfarePackage : DlgPanel
{
	public DlgButton PreBtn;

	public DlgButton NextBtn;

	public DlgCheckBox NoMorePopBtn;

	public DlgScrollView ActivityScrollView;

	public DlgGridView CurTabScrollview;

	private UEWelfareBase[] mWelfares;

	private int mWelfareCount;

	private int mCurrentIndex;

	public override void OnInit()
	{
		base.OnInit();
		if (PreBtn != null)
		{
			PreBtn.SetOnClickCallback(PreBtnOnClick);
		}
		if (NextBtn != null)
		{
			NextBtn.SetOnClickCallback(NextBtnOnClick);
		}
		if (NoMorePopBtn != null)
		{
			NoMorePopBtn.SetOnCheckCallback(NoMorePopBtnOnCheck);
			NoMorePopBtn.SetChecked(!UEWelfareUtil.IsAlwaysPopWelfarePackage());
		}
		if (ActivityScrollView != null)
		{
			ActivityScrollView.SetAutoAlignFinishCallback(OnScrollActivityFinished);
		}
		if (UEGlobal.GetWelfareMan() != null)
		{
			UEWelfareBase[] welfarePackage = UEGlobal.GetWelfareMan().GetWelfarePackage();
			InitActivities(welfarePackage);
		}
	}

	public void InitActivities(UEWelfareBase[] welfares)
	{
		mWelfares = welfares;
		if (mWelfares == null || mWelfares.Length == 0)
		{
			Hide();
			return;
		}
		mWelfareCount = mWelfares.Length;
		mCurrentIndex = 0;
		OnInitActivities();
	}

	private void OnInitActivities()
	{
		if (UEGlobal.GetWelfareMan() != null && mWelfares != null && mWelfares.Length != 0)
		{
			if (ActivityScrollView != null)
			{
				ActivityScrollView.Init(mWelfareCount, OnCreateActivityCell);
				ActivityScrollView.UpdateView();
			}
			if (CurTabScrollview != null)
			{
				CurTabScrollview.Init(mWelfareCount, OnCreateTabCell, OnSelectTabCell);
				CurTabScrollview.UpdateView();
			}
			Scroll2CurrentActivity();
		}
	}

	private void Scroll2CurrentActivity()
	{
		if (mCurrentIndex >= 0 && mCurrentIndex < mWelfareCount && ActivityScrollView != null)
		{
			ActivityScrollView.ScrollToCell(mCurrentIndex, true);
		}
	}

	private void UpdateCurrentShow()
	{
		if (mWelfares != null && mWelfares.Length != 0 && mCurrentIndex >= 0 && mCurrentIndex < mWelfareCount)
		{
			if (PreBtn != null)
			{
				PreBtn.Show(mCurrentIndex > 0);
			}
			if (NextBtn != null)
			{
				NextBtn.Show(mCurrentIndex < mWelfareCount - 1);
			}
			if (CurTabScrollview != null)
			{
				CurTabScrollview.SelectCell(mCurrentIndex, false);
			}
		}
	}

	private void PreBtnOnClick()
	{
		if (mWelfareCount != 0)
		{
			mCurrentIndex = (mCurrentIndex - 1 + mWelfareCount) % mWelfareCount;
			Scroll2CurrentActivity();
		}
	}

	private void NextBtnOnClick()
	{
		if (mWelfareCount != 0)
		{
			mCurrentIndex = (mCurrentIndex + 1) % mWelfareCount;
			Scroll2CurrentActivity();
		}
	}

	private void NoMorePopBtnOnCheck(bool isChecked)
	{
		if (isChecked)
		{
			UEWelfareUtil.IsNeedPopWelfarePackage = false;
		}
		else
		{
			UEWelfareUtil.IsNeedPopWelfarePackage = true;
		}
	}

	private void OnCreateActivityCell(DlgGridCell cell, int index)
	{
		DlgWelfarePackageCell dlgWelfarePackageCell = cell as DlgWelfarePackageCell;
		if (dlgWelfarePackageCell != null)
		{
			dlgWelfarePackageCell.Init(mWelfares[index]);
		}
	}

	private void OnScrollActivityFinished(int index)
	{
		if (index >= 0 && index < mWelfareCount)
		{
			mCurrentIndex = index;
			UpdateCurrentShow();
		}
	}

	private void OnCreateTabCell(DlgGridCell cell, int index)
	{
	}

	private void OnSelectTabCell(DlgGridCell cell, int index)
	{
		ActivityScrollView.ScrollToCell(index, true);
	}

	public UEWelfareBase[] GetActivityArray()
	{
		return mWelfares;
	}
}
