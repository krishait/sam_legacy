using UEWelfare;

public class DlgWelfareLevelGift : DlgWelfareMultiAward
{
	private UEWelfareActivity mLifetimeCardActivity;

	protected override void OnInitActivity()
	{
		DlgWelfareBaseOnInitActivityProxy();
		if (UEGlobal.GetWelfareMan() == null || mActivity == null || mActivity.GetAwards() == null)
		{
			return;
		}
		int param = mActivity.GetParam1();
		if (param != 0)
		{
			mLifetimeCardActivity = UEGlobal.GetWelfareMan().GetActivityByID(param) as UEWelfareActivity;
			if (mLifetimeCardActivity != null)
			{
				mLifetimeCardActivity.SetOnInfoChangeCallback(OnActivityInfoChanged);
			}
		}
		if (BatchAwardScrollView != null)
		{
			BatchAwardScrollView.Init(mActivity.GetAwards().Count, OnCreateWelfareCell);
			BatchAwardScrollView.UpdateView();
			BatchAwardScrollView.ScrollToCell(mActivity.GetDefaultShowAwardIndex());
		}
	}

	protected override void OnCreateWelfareCell(DlgGridCell cell, int index)
	{
		DlgWelfareBatchAwardCell dlgWelfareBatchAwardCell = cell as DlgWelfareBatchAwardCell;
		if (dlgWelfareBatchAwardCell != null)
		{
			BatchAward batchAward = mActivity.GetAwards()[index];
			BatchAward extraAward = null;
			if (mLifetimeCardActivity != null)
			{
				extraAward = mLifetimeCardActivity.GetAwards()[index];
			}
			dlgWelfareBatchAwardCell.Init(batchAward, extraAward);
		}
	}

	public override void OnClose()
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			DlgWelfareSignInAccumulatePop dialog = uIMan.GetDialog<DlgWelfareSignInAccumulatePop>();
			if (dialog != null)
			{
				dialog.Close();
			}
		}
	}
}
