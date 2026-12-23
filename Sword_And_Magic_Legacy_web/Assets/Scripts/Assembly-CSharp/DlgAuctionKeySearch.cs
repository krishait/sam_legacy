public class DlgAuctionKeySearch : DlgChild
{
	public DlgButton CancelBtn;

	public DlgButton OkBtn;

	public DlgCheckBox ItemCheck;

	public DlgCheckBox SellerCheck;

	public UIInput ItemInput;

	public UIInput SellerInput;

	private int mCurSearchType = -1;

	public override void OnInit()
	{
		base.OnInit();
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(CancelClickHandler);
		}
		if (OkBtn != null)
		{
			OkBtn.SetOnClickCallback(OkClickHandler);
		}
		if (ItemCheck != null)
		{
			ItemCheck.SetOnCheckCallback(ItemCheckHandler);
			ItemCheck.SetChecked(true, false);
		}
		if (SellerCheck != null)
		{
			SellerCheck.SetOnCheckCallback(SellerCheckHandler);
			SellerCheck.SetChecked(false, false);
		}
		if (ItemInput != null)
		{
			ItemInput.onChange.Add(new EventDelegate(ItemInputChange));
		}
		if (SellerInput != null)
		{
			SellerInput.onChange.Add(new EventDelegate(SellerInputChange));
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (mCurSearchType < 0 && ItemCheck != null)
		{
			ItemCheck.SetChecked(true);
		}
	}

	private void ItemInputChange()
	{
		if (ItemCheck != null && !ItemCheck.IsChecked())
		{
			ItemCheck.SetChecked(true);
		}
	}

	private void SellerInputChange()
	{
		if (SellerCheck != null && !SellerCheck.IsChecked())
		{
			SellerCheck.SetChecked(true);
		}
	}

	private void CancelClickHandler()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgAuctionSearch>();
	}

	private void OkClickHandler()
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			if (mCurSearchType == 0 && ItemInput != null)
			{
				auctionMan.CurPage = 0u;
				auctionMan.CurItemKeyworld = ItemInput.value;
				auctionMan.CurSearchType = UEAuctionMan.SearchType.ItemName;
				auctionMan.AuctionSearch();
			}
			if (mCurSearchType == 1 && SellerInput != null)
			{
				auctionMan.CurPage = 0u;
				auctionMan.CurSellerKeyworld = SellerInput.value;
				auctionMan.CurSearchType = UEAuctionMan.SearchType.SellerName;
				auctionMan.AuctionSearch();
			}
			UEGlobal.GetUIMan().CloseDialog<DlgAuctionSearch>();
		}
	}

	private void ItemCheckHandler(bool isCheck)
	{
		ItemCheck.SetChecked(true, false);
		if (SellerCheck != null)
		{
			SellerCheck.SetChecked(false, false);
		}
		mCurSearchType = 0;
	}

	private void SellerCheckHandler(bool isCheck)
	{
		SellerCheck.SetChecked(true, false);
		if (ItemCheck != null)
		{
			ItemCheck.SetChecked(false, false);
		}
		mCurSearchType = 1;
	}
}
