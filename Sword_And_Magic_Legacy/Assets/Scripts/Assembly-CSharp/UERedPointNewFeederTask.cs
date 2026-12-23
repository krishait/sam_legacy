public class UERedPointNewFeederTask : UERedPointNewBase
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
			AddBtn(dialog2._dailyTaskButton);
		}
		DlgTaskMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgTaskMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3._gridViewTab.GetCell(0));
		}
	}
}
