public class UERedPointNewFullExp : UERedPointNewBase
{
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
			AddBtn(dialog2.ButtonExchange);
		}
		DlgExchangeMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgExchangeMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetCell(DlgExchangeMain.ExchangeTab.EXCHANGE_NORMAL));
		}
		DlgExchange dialog4 = UEGlobal.GetUIMan().GetDialog<DlgExchange>();
		if (dialog4 != null)
		{
			AddBtn(dialog4.GetShop(dialog4.FullExpExChangeId));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
