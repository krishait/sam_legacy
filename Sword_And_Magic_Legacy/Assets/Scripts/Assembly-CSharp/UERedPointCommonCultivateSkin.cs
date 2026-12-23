public class UERedPointCommonCultivateSkin : UERedPointBase
{
	public override bool CanShow()
	{
		return UECommonCultivateUtil.GetCultivateCanShowRed(UECommonCultivateDef.CultivateStorageType.SKIN);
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
			AddBtn(dialog3.GetSkinTab());
		}
		DlgSkinSecondTitle dialog4 = UEGlobal.GetUIMan().GetDialog<DlgSkinSecondTitle>();
		if (dialog4 != null)
		{
			AddBtn(dialog4.GetSkinCommonCultivateTab());
		}
	}
}
