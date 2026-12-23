using System;
using UnityEngine;

public class DlgMountEquipSlotItem : DlgInventoryItem
{
	public DlgButton RemoveBtn;

	public DlgButton ShowHoverBtn;

	public DlgButton LongPressShowHoverBtn;

	public GameObject InlayFlag;

	public GameObject CanNotInlayFlag;

	public UISprite _Slotframe;

	public Transform EffectNode;

	public string LevelUpEffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private Action<int> UnlayHandler;

	private uint mMountEquipTid;

	private int mSlot;

	private int Quality;

	public void Init(int slot, int quality)
	{
		mSlot = slot;
		Quality = quality;
		if (RemoveBtn != null)
		{
			RemoveBtn.SetOnClickCallback(UnlayClickHandler);
		}
		if (ShowHoverBtn != null)
		{
			ShowHoverBtn.SetOnClickCallback(ShowHoverClickHandler);
		}
		if (LongPressShowHoverBtn != null)
		{
			LongPressShowHoverBtn.SetOnLongPressCallback(ShowHoverClickHandler);
		}
		if (_Slotframe != null)
		{
			_Slotframe.color = UEUtility.GetQualityColor32(Quality);
		}
		ResetEffect();
	}

	public void PlayEffect()
	{
		UEGlobal.AddUIEffect(LevelUpEffectPath, EffectNode);
	}

	public void ResetEffect()
	{
		if (EffectNode != null)
		{
			UEMonoTools.DestroyAllChildren(EffectNode.gameObject, false);
		}
	}

	public void SetGemId(uint tid)
	{
		mMountEquipTid = tid;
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
		UIUtility.ShowIvtrItemHover(mMountEquipTid);
	}

	public bool IsNull()
	{
		return mMountEquipTid == 0;
	}

	public uint GetGemId()
	{
		return mMountEquipTid;
	}

	public void SetInlayFlag(bool isShow)
	{
		if (!(InlayFlag == null) && !(CanNotInlayFlag == null))
		{
			if (mMountEquipTid != 0)
			{
				InlayFlag.SetActive(false);
				CanNotInlayFlag.SetActive(false);
			}
			else
			{
				InlayFlag.SetActive(isShow);
				CanNotInlayFlag.SetActive(!isShow);
			}
		}
	}

	private void OnDestroy()
	{
		UnlayHandler = null;
	}
}
