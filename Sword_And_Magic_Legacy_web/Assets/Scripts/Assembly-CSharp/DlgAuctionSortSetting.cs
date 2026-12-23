public class DlgAuctionSortSetting : DlgPanel
{
	public DlgCheckBox PricePriorCheck;

	public DlgCheckBox PriceL2HCheck;

	public DlgCheckBox PriceH2LCheck;

	public DlgCheckBox QualityPriorCheck;

	public DlgCheckBox QualityL2HCheck;

	public DlgCheckBox QualityH2LCheck;

	public DlgCheckBox UseLevelPriorCheck;

	public DlgCheckBox UseLevelL2HCheck;

	public DlgCheckBox UseLevelH2LCheck;

	public DlgButton CancelBtn;

	public DlgButton OkBtn;

	private UEAuctionMan.PRIOR_TYPE mPriorType;

	private UEAuctionMan.SORT_TYPE mPriceSort;

	private UEAuctionMan.SORT_TYPE mQualitySort;

	private UEAuctionMan.SORT_TYPE mUseLevelSort;

	public override void OnInit()
	{
		base.OnInit();
		if (PricePriorCheck != null)
		{
			PricePriorCheck.SetOnCheckCallback(PricePriorCheckHandler);
		}
		if (QualityPriorCheck != null)
		{
			QualityPriorCheck.SetOnCheckCallback(QualityPriorCheckHandler);
		}
		if (UseLevelPriorCheck != null)
		{
			UseLevelPriorCheck.SetOnCheckCallback(UseLevelPriorCheckHandler);
		}
		if (PriceL2HCheck != null)
		{
			PriceL2HCheck.SetOnCheckCallback(PriceL2HHandler);
		}
		if (PriceH2LCheck != null)
		{
			PriceH2LCheck.SetOnCheckCallback(PriceH2LHandler);
		}
		if (QualityL2HCheck != null)
		{
			QualityL2HCheck.SetOnCheckCallback(QualityL2HHandler);
		}
		if (QualityH2LCheck != null)
		{
			QualityH2LCheck.SetOnCheckCallback(QualityH2LHandler);
		}
		if (UseLevelL2HCheck != null)
		{
			UseLevelL2HCheck.SetOnCheckCallback(UseLevelL2HHandler);
		}
		if (UseLevelH2LCheck != null)
		{
			UseLevelH2LCheck.SetOnCheckCallback(UseLevelH2LHandler);
		}
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(CancelHandler);
		}
		if (OkBtn != null)
		{
			OkBtn.SetOnClickCallback(OkHandler);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			SetPriorCheck(auctionMan.CurSortConditon.PriorType);
			SetSort(UEAuctionMan.PRIOR_TYPE.PRICE, auctionMan.CurSortConditon.Price_sort, PriceL2HCheck, PriceH2LCheck);
			SetSort(UEAuctionMan.PRIOR_TYPE.QUALITY, auctionMan.CurSortConditon.Quality_sort, QualityL2HCheck, QualityH2LCheck);
			SetSort(UEAuctionMan.PRIOR_TYPE.USE_LEVEL, auctionMan.CurSortConditon.Use_level_sort, UseLevelL2HCheck, UseLevelH2LCheck);
		}
	}

	private void PricePriorCheckHandler(bool isCheck)
	{
		SetPriorCheck(UEAuctionMan.PRIOR_TYPE.PRICE);
	}

	private void QualityPriorCheckHandler(bool isCheck)
	{
		SetPriorCheck(UEAuctionMan.PRIOR_TYPE.QUALITY);
	}

	private void UseLevelPriorCheckHandler(bool isCheck)
	{
		SetPriorCheck(UEAuctionMan.PRIOR_TYPE.USE_LEVEL);
	}

	private void PriceL2HHandler(bool isCheck)
	{
		SetSort(UEAuctionMan.PRIOR_TYPE.PRICE, UEAuctionMan.SORT_TYPE.LOW_TO_HIGHT, PriceL2HCheck, PriceH2LCheck);
	}

	private void PriceH2LHandler(bool isCheck)
	{
		SetSort(UEAuctionMan.PRIOR_TYPE.PRICE, UEAuctionMan.SORT_TYPE.HIGHT_TO_LOW, PriceL2HCheck, PriceH2LCheck);
	}

	private void QualityL2HHandler(bool isCheck)
	{
		SetSort(UEAuctionMan.PRIOR_TYPE.QUALITY, UEAuctionMan.SORT_TYPE.LOW_TO_HIGHT, QualityL2HCheck, QualityH2LCheck);
	}

	private void QualityH2LHandler(bool isCheck)
	{
		SetSort(UEAuctionMan.PRIOR_TYPE.QUALITY, UEAuctionMan.SORT_TYPE.HIGHT_TO_LOW, QualityL2HCheck, QualityH2LCheck);
	}

	private void UseLevelL2HHandler(bool isCheck)
	{
		SetSort(UEAuctionMan.PRIOR_TYPE.USE_LEVEL, UEAuctionMan.SORT_TYPE.LOW_TO_HIGHT, UseLevelL2HCheck, UseLevelH2LCheck);
	}

	private void UseLevelH2LHandler(bool isCheck)
	{
		SetSort(UEAuctionMan.PRIOR_TYPE.USE_LEVEL, UEAuctionMan.SORT_TYPE.HIGHT_TO_LOW, UseLevelL2HCheck, UseLevelH2LCheck);
	}

	private void SetPriorCheck(UEAuctionMan.PRIOR_TYPE priorType)
	{
		mPriorType = priorType;
		if (PricePriorCheck != null)
		{
			PricePriorCheck.SetChecked(false, false);
		}
		if (QualityPriorCheck != null)
		{
			QualityPriorCheck.SetChecked(false, false);
		}
		if (UseLevelPriorCheck != null)
		{
			UseLevelPriorCheck.SetChecked(false, false);
		}
		switch (priorType)
		{
		case UEAuctionMan.PRIOR_TYPE.PRICE:
			if (PricePriorCheck != null)
			{
				PricePriorCheck.SetChecked(true, false);
			}
			break;
		case UEAuctionMan.PRIOR_TYPE.QUALITY:
			if (QualityPriorCheck != null)
			{
				QualityPriorCheck.SetChecked(true, false);
			}
			break;
		case UEAuctionMan.PRIOR_TYPE.USE_LEVEL:
			if (UseLevelPriorCheck != null)
			{
				UseLevelPriorCheck.SetChecked(true, false);
			}
			break;
		}
	}

	private void SetSort(UEAuctionMan.PRIOR_TYPE type, UEAuctionMan.SORT_TYPE sortType, DlgCheckBox l2hCheck, DlgCheckBox h2lCheck)
	{
		if (l2hCheck != null)
		{
			l2hCheck.SetChecked(sortType == UEAuctionMan.SORT_TYPE.LOW_TO_HIGHT, false);
		}
		if (h2lCheck != null)
		{
			h2lCheck.SetChecked(sortType == UEAuctionMan.SORT_TYPE.HIGHT_TO_LOW, false);
		}
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			switch (type)
			{
			case UEAuctionMan.PRIOR_TYPE.PRICE:
				mPriceSort = sortType;
				break;
			case UEAuctionMan.PRIOR_TYPE.QUALITY:
				mQualitySort = sortType;
				break;
			case UEAuctionMan.PRIOR_TYPE.USE_LEVEL:
				mUseLevelSort = sortType;
				break;
			}
		}
	}

	private void CancelHandler()
	{
		Close();
	}

	private void OkHandler()
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			auctionMan.CurSortConditon.PriorType = mPriorType;
			auctionMan.CurSortConditon.Price_sort = mPriceSort;
			auctionMan.CurSortConditon.Quality_sort = mQualitySort;
			auctionMan.CurSortConditon.Use_level_sort = mUseLevelSort;
			auctionMan.AuctionSearch();
		}
		Close();
	}
}
