using System;

public class DlgServantEquipCell : DlgGridCell
{
	public DlgInventoryItem InventoryItem;

	public DlgButton UnlayBtn;

	public DlgContainer NoItemNode;

	public DlgContainer LockNode;

	private UEIvtrItem mItem;

	private bool mIsLock;

	private Action<int> UnlayHandler;

	private int mSlot;

	public override void OnInit()
	{
		base.OnInit();
		if (UnlayBtn != null)
		{
			UnlayBtn.SetOnClickCallback(OnClickUnlayBtn);
		}
	}

	public void SetLock()
	{
		mIsLock = true;
		if (LockNode != null)
		{
			LockNode.Show();
		}
		if (InventoryItem != null)
		{
			InventoryItem.SetItem(null);
		}
		if (NoItemNode != null)
		{
			NoItemNode.Show(false);
		}
		if (UnlayBtn != null)
		{
			UnlayBtn.Show(false);
		}
	}

	public bool GetLock()
	{
		return mIsLock;
	}

	public void SetItem(UEIvtrItem item, int slot)
	{
		mIsLock = false;
		mItem = item;
		mSlot = slot;
		if (InventoryItem != null)
		{
			InventoryItem.SetItem(item);
		}
		if (NoItemNode != null)
		{
			NoItemNode.Show(item == null);
		}
		if (UnlayBtn != null)
		{
			UnlayBtn.Show(item != null);
		}
		if (LockNode != null)
		{
			LockNode.Show(false);
		}
	}

	public void SetUnlayHandler(Action<int> handler)
	{
		UnlayHandler = handler;
	}

	private void OnClickUnlayBtn()
	{
		if (UnlayHandler != null)
		{
			UnlayHandler(mSlot);
		}
	}
}
