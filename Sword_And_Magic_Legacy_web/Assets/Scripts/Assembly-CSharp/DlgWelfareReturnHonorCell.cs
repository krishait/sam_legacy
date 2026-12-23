using System.Collections.Generic;
using UEWelfare;

public class DlgWelfareReturnHonorCell : DlgGridCell
{
	public UILabel Title;

	public DlgGridView AwardView;

	public UILabel CurrencyLabel;

	public UISprite CurrencySp;

	public UILabel BuyTimeLabel;

	public DlgButton BuyBtn;

	private UIDataReturnHonor mUIData;

	private AwardData mAwardData;

	private List<Award> mAwardLst;

	private int mBuyTimes;

	private AwardType mCurrencyType;

	private int mCurrencyId;

	private int mCurrencyNum;

	public override void OnInit()
	{
		base.OnInit();
		if (BuyBtn != null)
		{
			BuyBtn.SetOnClickCallback(BuyBtnOnClick);
		}
	}

	public void InitUiData(UIDataReturnHonor uidata)
	{
		mUIData = uidata;
		mCurrencyNum = uidata.price;
		mCurrencyId = uidata.currency_id;
		mCurrencyType = UEWelfareReturnHonor.GetCurrenyType(uidata.currency_type);
		mAwardData = new AwardData();
		mAwardData.InitAward(uidata.award_id);
		if (Title != null)
		{
			Title.text = mUIData.name;
		}
		if (CurrencyLabel != null)
		{
			CurrencyLabel.text = uidata.price.ToString();
		}
		if (CurrencySp != null)
		{
			UEUITools.SetSpriteName(CurrencySp, UECommonAward.GetCommonItemIcon(mCurrencyType, mCurrencyId));
		}
		int prof = 0;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			prof = hostPlayer.Profession;
		}
		mAwardLst = mAwardData.GetProfAwards(prof);
		if (AwardView != null)
		{
			AwardView.Init(mAwardLst.Count, AwardCellCreate, AwardCellSelect);
			AwardView.UpdateView();
		}
		RefreshBuyInfo();
	}

	private void AwardCellCreate(DlgGridCell cell, int index)
	{
		DlgAwardCell dlgAwardCell = cell as DlgAwardCell;
		if (dlgAwardCell != null)
		{
			Award award = mAwardLst[index];
			AwardType awardType = award.GetAwardType();
			if (awardType == AwardType.Item)
			{
				dlgAwardCell.InitAward(awardType, award.awardAmount, (uint)award.awardID);
			}
			else
			{
				dlgAwardCell.InitAward(awardType, award.awardAmount);
			}
		}
	}

	private void AwardCellSelect(DlgGridCell cell, int index)
	{
		Award award = mAwardLst[index];
		if (award.GetAwardType() == AwardType.Item)
		{
			UIUtility.ShowIvtrItemHover((uint)award.awardID);
		}
	}

	public void RefreshBuyInfo()
	{
		mBuyTimes = 0;
		if (mUIData != null)
		{
			bool flag = true;
			UEWelfareMan welfareMan = UEGlobal.GetWelfareMan();
			if (welfareMan != null)
			{
				mBuyTimes = welfareMan.GetReturnHonorLeftBuyTimes(mUIData.id);
			}
			if (BuyTimeLabel != null)
			{
				BuyTimeLabel.text = string.Format(UEGlobal.GetString("RETURN_HONOR_LEFT_TIME"), mBuyTimes);
			}
			long commonItemNum = UECommonAward.GetCommonItemNum(mCurrencyType, mCurrencyId);
			if (mBuyTimes <= 0 || commonItemNum < mCurrencyNum)
			{
				flag = false;
			}
			if (BuyBtn != null)
			{
				BuyBtn.SetEnable(flag, !flag);
			}
		}
	}

	private void BuyBtnOnClick()
	{
		if (mBuyTimes > 0)
		{
			long commonItemNum = UECommonAward.GetCommonItemNum(mCurrencyType, mCurrencyId);
			if (commonItemNum >= mCurrencyNum)
			{
				UEC2SCmd.BuyReturnHonor(mUIData.id);
			}
		}
	}
}
