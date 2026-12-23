public class DlgEquipmentPanel : DlgPanel
{
	public DlgSimpleGridView EquipView;

	public DlgInventoryItem SelectInventoryItem;

	public DlgButton InventoryBtn;

	public UILabel SelectNameLabel;

	protected IVTR_TYPE mSelectIvtrType = IVTR_TYPE.IVTR_INVALID;

	protected int mSelectSlot = -1;

	protected UEIvtrEquip mSelectItem;

	private UEInventory mPack;

	public override void OnPostInit()
	{
		base.OnPostInit();
		InitView();
		if (InventoryBtn != null)
		{
			InventoryBtn.SetOnClickCallback(InventoryBtnOnClick);
		}
	}

	protected void Refresh()
	{
		InitView();
	}

	private void InitView()
	{
		mPack = UEGlobal.GetHostEquipment();
		mSelectSlot = -1;
		if (EquipView != null)
		{
			EquipView.Init(OnCreateItemCell, OnClickItemCell);
			EquipView.UpdateView(0);
		}
	}

	private void OnCreateItemCell(DlgGridCell cell, int index)
	{
		if (cell != null)
		{
			DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
			if (component != null)
			{
				SetItemCellInfo(component, index);
			}
		}
	}

	protected void SetItemCellInfo(DlgInventoryItem itemCell, int index)
	{
		UEIvtrItem uEIvtrItem = ((mPack != null) ? mPack.GetItem(index) : null);
		if (itemCell != null)
		{
			if (uEIvtrItem == null)
			{
				itemCell.SetItem(index, DlgInventoryItem.State.Empty);
			}
			else
			{
				itemCell.SetItem(index, DlgInventoryItem.State.Occupied, uEIvtrItem);
			}
		}
	}

	private void OnClickItemCell(DlgGridCell item, int index)
	{
		if (mSelectIvtrType != IVTR_TYPE.IVTR_EQUIPMENT || mSelectSlot != index)
		{
			mSelectIvtrType = IVTR_TYPE.IVTR_EQUIPMENT;
			mSelectSlot = index;
			mSelectItem = ((mPack != null) ? (mPack.GetItem(index) as UEIvtrEquip) : null);
			SelectItem();
		}
	}

	public void UpdateItemCell(int slot = -1)
	{
		if (mPack == null || EquipView == null)
		{
			return;
		}
		if (slot == -1)
		{
			for (int i = 0; i < EquipView.GetCellCount(); i++)
			{
				DlgGridCell cell = EquipView.GetCell(i);
				if (cell != null)
				{
					DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
					SetItemCellInfo(component, i);
				}
			}
		}
		else
		{
			DlgGridCell cell2 = EquipView.GetCell(slot);
			if (cell2 != null)
			{
				DlgInventoryItem component2 = cell2.GetComponent<DlgInventoryItem>();
				SetItemCellInfo(component2, slot);
			}
		}
	}

	public virtual void SelectItem()
	{
		if (mSelectIvtrType != IVTR_TYPE.IVTR_EQUIPMENT && EquipView != null)
		{
			EquipView.UnSelectCell();
		}
		if (SelectNameLabel != null)
		{
			if (mSelectItem != null)
			{
				SelectNameLabel.text = mSelectItem.GetNameWithColor();
			}
			else
			{
				SelectNameLabel.text = string.Empty;
			}
		}
		if (SelectInventoryItem != null)
		{
			SelectInventoryItem.SetItem(mSelectItem);
		}
	}

	private void InventoryBtnOnClick()
	{
		if (mSelectItem != null)
		{
			UIUtility.ShowIvtrItemHover(mSelectItem);
		}
	}
}
