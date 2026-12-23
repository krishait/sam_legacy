public class UERedPointAuctionSell : UERedPointBase
{
	public override bool CanShow()
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			return auctionMan.HaveSoldAuction;
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null)
		{
			AddBtn(dialog._openMainButtons);
		}
		DlgMainMenu dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
		if (dialog2 != null)
		{
			AddBtn(dialog2.ButtonAuction);
		}
		DlgAuctionMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgAuctionMain>();
		if (dialog3 != null && dialog3.TabView != null)
		{
			AddBtn(dialog3.TabView.GetCell(1));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
