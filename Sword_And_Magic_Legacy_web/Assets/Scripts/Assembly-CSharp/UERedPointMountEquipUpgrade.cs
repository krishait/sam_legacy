public class UERedPointMountEquipUpgrade : UERedPointBase
{
	public override bool CanShow()
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			return hostMount.isAnyMountEquipCanUpgrade();
		}
		return true;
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
			AddBtn(dialog3._gridViewTab.GetCell(1));
		}
	}
}
