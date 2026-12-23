public class UERedPointEquipSoulInlay : UERedPointBase
{
	public override bool CanShow()
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIPMENT);
		if (hostPack != null)
		{
			for (int i = 0; i < hostPack.GetSize(); i++)
			{
				UEIvtrEquip uEIvtrEquip = hostPack.GetItem(i) as UEIvtrEquip;
				if (uEIvtrEquip != null && uEIvtrEquip.GetInlayEquipSoul() == null && uEIvtrEquip.DBEssence != null && uEIvtrEquip.DBEssence.equipsoul_limit_star != 0 && HaveInalySoul(uEIvtrEquip))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool HaveInalySoul(UEIvtrEquip equip)
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		if (hostPack != null)
		{
			for (int i = 0; i < hostPack.GetSize(); i++)
			{
				UEIvtrItem item = hostPack.GetItem(i);
				if (item != null && item.ClassID == IVTR_ITEMCLASS.ICID_EQUIPSOUL)
				{
					UEIvtrEquipSoul uEIvtrEquipSoul = item as UEIvtrEquipSoul;
					if (uEIvtrEquipSoul.CheckInlay(equip))
					{
						return true;
					}
				}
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
		DlgEquipMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquipMain>();
		if (dialog2 != null)
		{
			DlgGridCell tabCell = dialog2.GetTabCell(DlgEquipMain.ChildPanelEnum.equipSoul);
			if (tabCell != null)
			{
				AddBtn(tabCell);
			}
		}
		DlgEquipSoul dialog3 = UEGlobal.GetUIMan().GetDialog<DlgEquipSoul>();
		if (dialog3 != null)
		{
			DlgGridCell cell = dialog3.GetCell(DlgEquipSoul.CHILD_TYPE.EQUIP_SOUL_INLAY);
			if (cell != null)
			{
				AddBtn(cell);
			}
		}
	}
}
