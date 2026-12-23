using UEWelfare;

public class DlgWelfareMultiAward : DlgWelfareBase
{
	public DlgScrollView BatchAwardScrollView;

	public DlgButton BuyBtn;

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (UEGlobal.GetWelfareMan() != null && mWelfare != null && mWelfare.GetAwards() != null)
		{
			RefreshBatchAwardView();
			if (BuyBtn != null)
			{
				BuyBtn.SetOnClickCallback(BuyBtnOnClick);
				BuyBtn.Show(mWelfare.GetCondition() == WelfareCondition.COND_VIP || mWelfare.GetCondition() == WelfareCondition.COND_RAND || !mWelfare.HasQualification());
			}
		}
	}

	protected virtual void RefreshBatchAwardView()
	{
		if (BatchAwardScrollView != null)
		{
			BatchAwardScrollView.Init(mWelfare.GetAwards().Count, OnCreateWelfareCell);
			BatchAwardScrollView.UpdateView();
			BatchAwardScrollView.ScrollToCell(mWelfare.GetDefaultShowAwardIndex());
		}
	}

	protected void DlgWelfareBaseOnInitActivityProxy()
	{
		base.OnInitActivity();
	}

	private void BuyBtnOnClick()
	{
		if (mWelfare != null)
		{
			Close();
			DlgWelfareBase dlgWelfareBase = DlgWelfareCell.OpenRefPanel(mWelfare.GetRefBuyPanelName());
			if (dlgWelfareBase != null)
			{
				dlgWelfareBase.InitActivity(mWelfare);
			}
		}
	}

	protected virtual void OnCreateWelfareCell(DlgGridCell cell, int index)
	{
		DlgWelfareBatchAwardCell dlgWelfareBatchAwardCell = cell as DlgWelfareBatchAwardCell;
		if (dlgWelfareBatchAwardCell != null)
		{
			dlgWelfareBatchAwardCell.Init(mWelfare.GetAwards()[index]);
		}
	}
}
