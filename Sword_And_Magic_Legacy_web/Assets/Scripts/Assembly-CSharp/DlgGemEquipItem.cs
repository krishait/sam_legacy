public class DlgGemEquipItem : DlgInventoryItem
{
	public DlgGridView SlotView;

	protected override void SetItemContent()
	{
		RefreshGemSlot();
		base.SetItemContent();
	}

	protected override void ShowItem(bool isShow)
	{
		base.ShowItem(isShow);
		UEIvtrEquip uEIvtrEquip = IvtrItem as UEIvtrEquip;
		if (uEIvtrEquip == null || uEIvtrEquip.GetSlotNum() == 0)
		{
			if (SlotView != null)
			{
				SlotView.Show(false);
			}
		}
		else if (SlotView != null)
		{
			SlotView.Show(isShow);
		}
	}

	public void RefreshGemSlot()
	{
		UEIvtrEquip uEIvtrEquip = IvtrItem as UEIvtrEquip;
		if (uEIvtrEquip != null && uEIvtrEquip.GetSlotNum() != 0)
		{
			int num = uEIvtrEquip.GetSlotNum() - 1;
			if (SlotView != null)
			{
				SlotView.Show(true);
				SlotView.Init(uEIvtrEquip.GetSlotNum(), SlotCellCreate);
				SlotView.UpdateView();
			}
		}
		else if (SlotView != null)
		{
			SlotView.Show(false);
		}
	}

	private void SlotCellCreate(DlgGridCell cell, int index)
	{
		UEIvtrEquip uEIvtrEquip = IvtrItem as UEIvtrEquip;
		uint[] inlayGem = uEIvtrEquip.GetInlayGem();
		DlgEquipItemSlot dlgEquipItemSlot = cell as DlgEquipItemSlot;
		if (dlgEquipItemSlot != null)
		{
			if (index < 0 || index >= inlayGem.Length)
			{
				dlgEquipItemSlot.SetGem(0u);
			}
			else
			{
				dlgEquipItemSlot.SetGem(inlayGem[index]);
			}
		}
	}
}
