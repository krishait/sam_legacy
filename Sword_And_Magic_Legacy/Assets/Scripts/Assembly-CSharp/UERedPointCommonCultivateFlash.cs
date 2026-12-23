public class UERedPointCommonCultivateFlash : UERedPointBase
{
	public override bool CanShow()
	{
		return UECommonCultivateUtil.GetCultivateCanShowRed(UECommonCultivateDef.CultivateStorageType.FLASH);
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
			AddBtn(dialog2.ButtonSkin);
		}
		DlgSkinMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgSkinMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetFlashTab());
		}
		DlgFlashSecondTitle dialog4 = UEGlobal.GetUIMan().GetDialog<DlgFlashSecondTitle>();
		if (dialog4 != null)
		{
			AddBtn(dialog4.GetFlashCommonCultivateTab());
		}
	}
}
