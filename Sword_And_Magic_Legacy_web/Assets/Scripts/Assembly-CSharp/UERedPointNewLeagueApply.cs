public class UERedPointNewLeagueApply : UERedPointNewBase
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
			AddBtn(dialog2.ButtonLeague);
		}
		DlgLeagueMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgLeagueMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3._gridViewTab.GetCell(1));
		}
		DlgLeagueMemberMain dialog4 = UEGlobal.GetUIMan().GetDialog<DlgLeagueMemberMain>();
		if (dialog4 != null)
		{
			AddBtn(dialog4._gridViewTab.GetCell(1));
		}
	}
}
