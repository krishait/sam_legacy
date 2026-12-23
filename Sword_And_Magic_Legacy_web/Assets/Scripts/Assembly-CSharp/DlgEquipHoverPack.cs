using System.Collections.Generic;

public class DlgEquipHoverPack : DlgChild
{
	public DlgScrollView _scrollView;

	private List<UEIvtrEquip> mEquips;

	private EQUIPMENT_SLOT mSlot = EQUIPMENT_SLOT.INVALID;

	public void Init(EQUIPMENT_SLOT slot)
	{
		if (mSlot != slot)
		{
			mSlot = slot;
			mEquips = UIUtility.GetEquipsBySlot(slot);
			_scrollView.Init(mEquips.Count, OnScrollCellCreate, OnScrollCellSelect);
			_scrollView.UpdateView();
		}
	}

	private void OnScrollCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		component.SetItem(index, DlgInventoryItem.State.Occupied, mEquips[index]);
	}

	private void OnScrollCellSelect(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		DlgEquipHover dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipHover>();
		if (dialog != null)
		{
			int packIndexByEquipIndex = UIUtility.GetPackIndexByEquipIndex(index, mSlot);
			dialog.UpdateEquip(component.IvtrItem as UEIvtrEquip, false, false, packIndexByEquipIndex);
		}
	}

	public void SelectEquip(int index)
	{
		int equipIndexByPackIndex = UIUtility.GetEquipIndexByPackIndex(index, mSlot);
		if (equipIndexByPackIndex >= 0 && mEquips != null && equipIndexByPackIndex < mEquips.Count && _scrollView != null && _scrollView.CurSelectlIndex != equipIndexByPackIndex)
		{
			_scrollView.SelectCell(equipIndexByPackIndex);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mEquips = null;
	}
}
