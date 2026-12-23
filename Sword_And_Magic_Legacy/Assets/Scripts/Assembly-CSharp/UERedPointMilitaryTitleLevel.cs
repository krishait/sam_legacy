public class UERedPointMilitaryTitleLevel : UERedPointBase
{
	public override bool CanShow()
	{
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (UEDataUtil.GetSpecialIDConfig() != null && hostPlayerLevel < UEDataUtil.GetSpecialIDConfig().military_title_open_need_level)
		{
			return false;
		}
		UEMilitaryTitleMan militaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (militaryTitleMan != null)
		{
			if (militaryTitleMan.HaveCanInlaySlot())
			{
				return true;
			}
			if (militaryTitleMan.CheckCanUpgrade())
			{
				return true;
			}
			if (militaryTitleMan.HaveCanUnlockSlot())
			{
				return true;
			}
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
			DlgGridCell tabCell2 = dialog4.GetTabCell(DlgTitleSecondPage.ChildPanelEnum.MILITARY_TITLE_LEVEL);
			if (tabCell2 != null)
			{
				AddBtn(tabCell2);
			}
		}
	}
}
