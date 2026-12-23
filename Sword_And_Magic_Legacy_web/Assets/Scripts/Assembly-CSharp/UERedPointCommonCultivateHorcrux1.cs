public class UERedPointCommonCultivateHorcrux1 : UERedPointBase
{
	public override bool CanShow()
	{
		return UECommonCultivateUtil.GetCultivateCanShowRed(UECommonCultivateDef.CultivateStorageType.HORCRUX1);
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
			AddBtn(dialog2._minionButton);
		}
		DlgMinionMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetHorcruxTab());
		}
	}
}
