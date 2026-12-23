public class UERedPointEquipSoulReinforce : UERedPointBase
{
	public override bool CanShow()
	{
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgEquipMain dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipMain>();
		if (dialog != null)
		{
			DlgGridCell tabCell = dialog.GetTabCell(DlgEquipMain.ChildPanelEnum.equipSoul);
			if (tabCell != null)
			{
				AddBtn(tabCell);
			}
		}
		DlgEquipSoul dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquipSoul>();
		if (dialog2 != null)
		{
			DlgGridCell cell = dialog2.GetCell(DlgEquipSoul.CHILD_TYPE.EQUIP_SOUL_REINFORCE);
			if (cell != null)
			{
				AddBtn(cell);
			}
		}
	}
}
