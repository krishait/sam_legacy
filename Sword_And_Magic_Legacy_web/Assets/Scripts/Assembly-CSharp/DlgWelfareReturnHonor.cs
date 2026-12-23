using System.Collections.Generic;
using UEWelfare;

public class DlgWelfareReturnHonor : DlgWelfareBase
{
	public UILabel NameLabel;

	public UILabel CurrencyNum;

	public UISprite CurrencySp;

	public DlgButton HelpBtn;

	public DlgScrollView ScrollView;

	private UEWelfareReturnHonor mWelfareReturnHonor;

	private List<UIDataReturnHonor> mReturnHonorLst;

	private AwardType mCurrencyType;

	private int mCurrencyId;

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (mWelfareReturnHonor != null)
		{
			mReturnHonorLst = mWelfareReturnHonor.GetReturnHonorUIData();
			if (mReturnHonorLst != null && ScrollView != null)
			{
				ScrollView.Init(mReturnHonorLst.Count, AwardCellCreate);
				ScrollView.UpdateView();
			}
			mWelfareReturnHonor.GetCurrencyData(ref mCurrencyId, ref mCurrencyType);
			if (CurrencySp != null)
			{
				UEUITools.SetSpriteName(CurrencySp, UECommonAward.GetCommonItemIcon(mCurrencyType, mCurrencyId));
			}
			RefreshCurrency();
			if (HelpBtn != null)
			{
				HelpBtn.SetOnClickCallback(HelpBtnOnClick);
			}
		}
	}

	protected override void ChangeWelfareType()
	{
		if (mWelfare != null && mWelfare.GetWelfareType() == WelfareType.WELFARE_RETURNHONOR)
		{
			mWelfareReturnHonor = mWelfare as UEWelfareReturnHonor;
		}
	}

	private void HelpBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgWelfareReturnHonorHelp>();
	}

	private void RefreshCurrency()
	{
		if (CurrencyNum != null)
		{
			CurrencyNum.text = UECommonAward.GetCommonItemNum(mCurrencyType, mCurrencyId).ToString();
		}
	}

	private void AwardCellCreate(DlgGridCell cell, int index)
	{
		DlgWelfareReturnHonorCell dlgWelfareReturnHonorCell = cell as DlgWelfareReturnHonorCell;
		if (dlgWelfareReturnHonorCell != null)
		{
			dlgWelfareReturnHonorCell.InitUiData(mReturnHonorLst[index]);
		}
	}

	public void RefreshHonorInfo()
	{
		RefreshCurrency();
		if (!(ScrollView != null))
		{
			return;
		}
		List<DlgGridCell> cellList = ScrollView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgWelfareReturnHonorCell dlgWelfareReturnHonorCell = cellList[i] as DlgWelfareReturnHonorCell;
			if (dlgWelfareReturnHonorCell != null)
			{
				dlgWelfareReturnHonorCell.RefreshBuyInfo();
			}
		}
	}
}
