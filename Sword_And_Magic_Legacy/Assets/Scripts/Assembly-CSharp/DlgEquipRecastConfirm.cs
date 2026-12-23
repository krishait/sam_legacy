using System.Collections.Generic;

public class DlgEquipRecastConfirm : DlgPanel
{
	public DlgButton CancelBtn;

	public DlgButton ConfirmBtn;

	public DlgGridView OldAttriView;

	public DlgGridView NewAttriView;

	private UEIvtrEquip mItem;

	private IVTR_TYPE mType;

	private int mSlot;

	private List<string> mOldAttriDesc;

	private List<string> mNewAttriDesc;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(CancelBtnOnClick);
		}
		if (ConfirmBtn != null)
		{
			ConfirmBtn.SetOnClickCallback(ConfirmBtnOnClick);
		}
	}

	public void SetRecastItem(IVTR_TYPE type, int slot)
	{
		mType = type;
		mSlot = slot;
		UEInventory hostPack = UEGlobal.GetHostPack(type);
		if (hostPack != null)
		{
			mItem = hostPack.GetItem(slot) as UEIvtrEquip;
		}
		if (mItem != null)
		{
			mOldAttriDesc = mItem.GetBasePropDesc();
			List<string> addonDesc = mItem.GetAddonDesc();
			mOldAttriDesc.AddRange(addonDesc);
			if (OldAttriView != null)
			{
				OldAttriView.Init(mOldAttriDesc.Count, OldCellCrate);
				OldAttriView.UpdateView();
			}
			mNewAttriDesc = mItem.GetBasePropDesc(true);
			addonDesc = mItem.GetAddonDesc(true, true);
			mNewAttriDesc.AddRange(addonDesc);
			if (NewAttriView != null)
			{
				NewAttriView.Init(mNewAttriDesc.Count, NewCellCrate);
				NewAttriView.UpdateView();
			}
		}
	}

	private void OldCellCrate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mOldAttriDesc[index];
		}
	}

	private void NewCellCrate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mNewAttriDesc[index];
		}
	}

	private void CancelBtnOnClick()
	{
		UEC2SCmd.ConfirmRecastEquip(mType, mSlot, mItem.Tid, false);
	}

	private void ConfirmBtnOnClick()
	{
		if (mItem != null)
		{
			UEC2SCmd.ConfirmRecastEquip(mType, mSlot, mItem.Tid, true);
		}
	}
}
