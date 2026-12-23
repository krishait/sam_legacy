using UEWelfare;

public class DlgWelfareSignInAccumulate : DlgWelfareMultiAward
{
	private UEWelfareActivity mSignInActivity;

	private UEWelfareActivity mSignInAccumulate;

	private UEWelfareActivity mLifetimeCardActivity;

	public override void OnInit()
	{
		base.OnInit();
		DlgWelfareSignIn dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfareSignIn>();
		if (dialog != null)
		{
			mSignInActivity = dialog.GetActivity() as UEWelfareActivity;
		}
		if (UEGlobal.GetWelfareMan() != null && mSignInActivity != null && mSignInActivity.GetParam2() > 0)
		{
			mSignInAccumulate = UEGlobal.GetWelfareMan().GetActivityByID(mSignInActivity.GetParam2()) as UEWelfareActivity;
			mLifetimeCardActivity = UEGlobal.GetWelfareMan().GetActivityByID(mSignInActivity.GetParam3()) as UEWelfareActivity;
			if (mLifetimeCardActivity != null)
			{
				mLifetimeCardActivity.SetOnInfoChangeCallback(OnActivityInfoChanged);
			}
			InitActivity(mSignInAccumulate);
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
		if (!(dlgWelfareBatchAwardCell != null))
		{
			return;
		}
		UILabel cellComponent = dlgWelfareBatchAwardCell.GetCellComponent<UILabel>(0);
		if (cellComponent != null && dlgWelfareBatchAwardCell.GetBatchAward() != null)
		{
			DlgWelfareSignIn dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfareSignIn>();
			if (dialog != null)
			{
				cellComponent.text = dlgWelfareBatchAwardCell.GetBatchAward().GetCondNeedValue().ToString();
			}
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
