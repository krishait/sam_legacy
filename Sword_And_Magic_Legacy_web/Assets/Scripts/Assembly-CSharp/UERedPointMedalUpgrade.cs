public class UERedPointMedalUpgrade : UERedPointBase
{
	public override bool CanShow()
	{
		UEMilitaryTitleMan militaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (militaryTitleMan != null)
		{
			return militaryTitleMan.HaveCanUpgradeMedal();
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
			AddBtn(dialog2.ButtonTitle);
		}
		DlgTitleMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgTitleMain>();
		if (dialog3 != null)
		{
			DlgGridCell tabCell = dialog3.GetTabCell(DlgTitleMain.ChildPanelEnum.MILITARY_TITLE);
			if (tabCell != null)
			{
				AddBtn(tabCell);
			}
		}
		DlgTitleSecondPage dialog4 = UEGlobal.GetUIMan().GetDialog<DlgTitleSecondPage>();
		if (dialog4 != null)
		{
			DlgGridCell tabCell2 = dialog4.GetTabCell(DlgTitleSecondPage.ChildPanelEnum.MEDAL_UPGRADE);
			if (tabCell2 != null)
			{
				AddBtn(tabCell2);
			}
		}
	}
}
