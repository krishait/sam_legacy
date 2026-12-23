public class UERedPointCommonCultivateTitle : UERedPointBase
{
	public override bool CanShow()
	{
		return UECommonCultivateUtil.GetCultivateCanShowRed(UECommonCultivateDef.CultivateStorageType.TITLE);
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
			AddBtn(dialog2.ButtonTitle);
		}
		DlgTitleMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgTitleMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetTabCell(DlgTitleMain.ChildPanelEnum.ADVENTURE_TITLE));
		}
		DlgAdventureNameSecondPage dialog4 = UEGlobal.GetUIMan().GetDialog<DlgAdventureNameSecondPage>();
		if (dialog4 != null)
		{
			AddBtn(dialog4.GetTabCell(DlgAdventureNameSecondPage.ChildPanelEnum.COMMON_CULTIVATE_ADVENTURENAME));
		}
	}
}
