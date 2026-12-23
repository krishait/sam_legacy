using System;
using UnityEngine;

public class DlgGemSlotItem : DlgInventoryItem
{
	public DlgButton RemoveBtn;

	public DlgButton ShowHoverBtn;

	public GameObject InlayFlag;

	private Action<int> UnlayHandler;

	private uint mGemTid;

	private int mSlot;

	public void Init(int slot)
	{
		mSlot = slot;
		if (RemoveBtn != null)
		{
			RemoveBtn.SetOnClickCallback(UnlayClickHandler);
		}
		if (ShowHoverBtn != null)
		{
			ShowHoverBtn.SetOnClickCallback(ShowHoverClickHandler);
		}
	}

	public void SetGemId(uint tid)
	{
		mGemTid = tid;
		if (tid == 0)
		{
			SetItem(null);
			if (RemoveBtn != null)
			{
				RemoveBtn.Show(false);
			}
			if (ShowHoverBtn != null)
			{
				ShowHoverBtn.Show(false);
			}
		}
		else
		{
			SetItem(tid);
			if (RemoveBtn != null)
			{
				RemoveBtn.Show(true);
			}
			if (ShowHoverBtn != null)
			{
				ShowHoverBtn.Show(true);
			}
		}
		SetInlayFlag(true);
	}

	public void SetUnlayClickHandler(Action<int> auction)
	{
		UnlayHandler = auction;
	}

	private void UnlayClickHandler()
	{
		if (UnlayHandler != null)
		{
			UnlayHandler(mSlot);
		}
	}

	private void ShowHoverClickHandler()
	{
		UIUtility.ShowIvtrItemHover(mGemTid);
	}

	public bool IsNull()
	{
		return mGemTid == 0;
	}

	public uint GetGemId()
	{
		return mGemTid;
	}

	public void SetInlayFlag(bool isShow)
	{
		if (!(InlayFlag == null))
		{
			if (mGemTid != 0)
			{
				InlayFlag.SetActive(false);
			}
			else
			{
				InlayFlag.SetActive(isShow);
			}
		}
	}

	private void OnDestroy()
	{
		UnlayHandler = null;
	}
}
