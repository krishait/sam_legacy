public class UERedPointNewWelfareRecharge : UERedPointNewBase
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
			AddBtn(dialog2._welfareButton);
		}
		DlgChargeMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgChargeMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetCell(DlgChargeMain.ChargeTab.WELFARE_RECHARE));
		}
	}
}
