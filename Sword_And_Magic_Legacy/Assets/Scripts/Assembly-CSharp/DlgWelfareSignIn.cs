using System.Collections.Generic;
using UEWelfare;
using UnityEngine;

public class DlgWelfareSignIn : DlgWelfareBase
{
	public DlgScrollView SignInScrollView;

	public UILabel MonthTitle;

	public UILabel SignInTotalDay;

	public DlgButton AddUpBtn;

	public UILabel AddUpCost;

	public DlgButton PatchBtn;

	public DlgButton SignInBtn;

	public UITexture TopBg;

	public string TopBgPath = "Interface&Atlas&Textures&Texture_BG&Rename_Bg";

	private int mEmptyCount;

	public override void OnInit()
	{
		base.OnInit();
		if (AddUpBtn != null)
		{
			AddUpBtn.SetOnClickCallback(AddUpBtnOnClick);
		}
		if (PatchBtn != null)
		{
			PatchBtn.SetOnClickCallback(PatchBtnOnClick);
		}
		if (SignInBtn != null)
		{
			SignInBtn.SetOnClickCallback(SignInBtnOnClick);
		}
		mEmptyCount = (int)UETimeUtil.GetServFirstDayInMonth(true).DayOfWeek;
		if (SignInScrollView != null)
		{
			SignInScrollView.Init(mEmptyCount + UETimeUtil.GetServDaysInMonth(true), OnCreateSignInCell);
			SignInScrollView.UpdateView();
			int index = UETimeUtil.GetServDay(true) - 1 + mEmptyCount;
			DlgWelfareSignInCell dlgWelfareSignInCell = SignInScrollView.GetCell(index) as DlgWelfareSignInCell;
			if (dlgWelfareSignInCell != null)
			{
				dlgWelfareSignInCell.ShowSignInCell();
			}
		}
		if (null != TopBg && null == TopBg.mainTexture)
		{
			UEGlobal.GetUIAsset(TopBgPath, MapTextureLoaded);
		}
	}

	private void AddUpBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgWelfareSignInAccumulate>();
	}

	private void PatchBtnOnClick()
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (mActivity != null && hostTreasure != null)
		{
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(GetAddUpCostCash(), ref unbindcost, false, true))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("WELFARE_PATCH_SIGN_IN_SURE"), GetAddUpCostCash()), null, SureCallBack, mActivity, GetAddUpCostCash());
			}
		}
	}

	private void SureCallBack(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		UEWelfareActivity uEWelfareActivity = info1 as UEWelfareActivity;
		int num = (int)info2;
		if (uEWelfareActivity != null && hostTreasure != null)
		{
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(num, ref unbindcost, false, true))
			{
				UEC2SCmd.CmdAcceptActivityAward(uEWelfareActivity.GetID(), uEWelfareActivity.GetFirstUngetedAwardIndex());
			}
		}
	}

	private void SignInBtnOnClick()
	{
		if (UEDistrictConf.IsJapanBreakPoint())
		{
			UEJapanUtil.ReportSignIn();
		}
		if (mActivity != null)
		{
			UEC2SCmd.CmdAcceptActivityAward(mActivity.GetID(), UETimeUtil.GetServDay(true) - 1);
		}
	}

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (UEGlobal.GetWelfareMan() != null)
		{
			if (SignInScrollView != null)
			{
				SignInScrollView.UpdateViewOnly();
			}
			if (MonthTitle != null)
			{
				MonthTitle.text = UEGlobal.GetString("WELFARE_SIGN_IN_MONTH_" + UETimeUtil.GetServMonth(true));
			}
			if (AddUpCost != null)
			{
				AddUpCost.text = GetAddUpCostCash().ToString();
			}
			if (SignInBtn != null && UEGlobal.GetWelfareMan() != null)
			{
				bool flag = UEGlobal.GetWelfareMan().CanSignInToday();
				SignInBtn.SetEnable(flag);
				SignInBtn.ShowRedPoint(flag, DlgButton.RedPointType.Yellow);
			}
			if (SignInTotalDay != null)
			{
				SignInTotalDay.text = string.Format(UEGlobal.GetString("WELFARE_TOTAL_SIGN_IN"), GetSignInTotolCount());
			}
		}
	}

	private void OnCreateSignInCell(DlgGridCell cell, int index)
	{
		if (mActivity == null)
		{
			return;
		}
		DlgWelfareSignInCell dlgWelfareSignInCell = cell as DlgWelfareSignInCell;
		if (!(dlgWelfareSignInCell != null))
		{
			return;
		}
		if (index < mEmptyCount)
		{
			dlgWelfareSignInCell.Init(null);
			if (dlgWelfareSignInCell.AwardCell != null)
			{
				dlgWelfareSignInCell.AwardCell.Hide();
			}
			return;
		}
		if (dlgWelfareSignInCell.AwardCell != null)
		{
			dlgWelfareSignInCell.AwardCell.Show();
		}
		int num = UETimeUtil.GetServDay(true) - 1 - (index - mEmptyCount);
		dlgWelfareSignInCell.ShowTodayMark(num == 0);
		List<BatchAward> awards = mActivity.GetAwards();
		int num2 = index - mEmptyCount;
		if (num2 >= 0 && num2 < awards.Count)
		{
			dlgWelfareSignInCell.Init(awards[num2]);
		}
	}

	private int GetAddUpCostCash()
	{
		if (mActivity != null)
		{
			return mActivity.GetParam1();
		}
		return 0;
	}

	protected override void Tick()
	{
		base.Tick();
		if (UEGlobal.GetWelfareMan() == null)
		{
			return;
		}
		if (PatchBtn != null && UEGlobal.GetHostTreasure() != null && mActivity != null)
		{
			PatchBtn.SetEnable(mActivity.GetFirstUngetedAwardIndex() >= 0 && mActivity.GetFirstUngetedAwardIndex() < UETimeUtil.GetServDay(true) - 1);
		}
		if (AddUpCost != null && UEGlobal.GetHostTreasure() != null)
		{
			long unbindcost = 0L;
			UIUtility.SetLabelRed(AddUpCost, !UEGlobal.GetHostTreasure().CheckCash(GetAddUpCostCash(), ref unbindcost));
		}
		if (AddUpBtn != null)
		{
			UEWelfareActivity accSignInActivity = UEGlobal.GetWelfareMan().GetAccSignInActivity();
			if (accSignInActivity != null)
			{
				AddUpBtn.ShowRedPoint(accSignInActivity.HasUngetedAward(), DlgButton.RedPointType.Yellow);
			}
		}
	}

	public int GetSignInTotolCount()
	{
		if (mActivity != null)
		{
			return mActivity.GetAwardCountByState(BatchAwardState.Geted);
		}
		return 0;
	}

	public int GetEmptyCount()
	{
		return mEmptyCount;
	}

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			TopBg.mainTexture = obj as Texture;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (TopBg != null)
		{
			TopBg.mainTexture = null;
			UEUITools.ReleaseAsset(TopBgPath, MapTextureLoaded);
		}
	}
}
