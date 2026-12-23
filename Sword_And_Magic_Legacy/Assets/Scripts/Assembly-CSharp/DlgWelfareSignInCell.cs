using UEWelfare;
using UnityEngine;

public class DlgWelfareSignInCell : DlgWelfareBatchAwardCellSingle
{
	public UILabel DateLabel;

	public GameObject TodayMarkObj;

	public GameObject WelfCardObj;

	protected override void OnInitAward()
	{
		base.OnInitAward();
		if (DateLabel != null)
		{
			DlgWelfareSignIn dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfareSignIn>();
			if (dialog != null)
			{
				int num = base.Index + 1 - dialog.GetEmptyCount();
				DateLabel.text = string.Format(UEGlobal.GetString("STRING_DATE_MONTH_DAY"), UETimeUtil.GetServMonth(true), num);
			}
		}
		if (WelfCardObj != null)
		{
			bool flag = false;
			if (mBatchAward != null)
			{
				flag = mBatchAward.GetWelfCardParam() > 0;
			}
			WelfCardObj.SetActive(flag);
		}
	}

	protected override void OnStateChanged(BatchAwardState newState)
	{
		base.OnStateChanged(newState);
		if (newState == BatchAwardState.Geted)
		{
			ShowSignInCell();
		}
	}

	public void ShowSignInCell()
	{
		if (!IsInView())
		{
			DlgScrollView dlgScrollView = base.ParentView as DlgScrollView;
			if (dlgScrollView != null)
			{
				dlgScrollView.ScrollToCell(base.Index, true);
			}
		}
	}

	public void ShowTodayMark(bool isShow)
	{
		if (TodayMarkObj != null)
		{
			TodayMarkObj.SetActive(isShow);
		}
	}
}
