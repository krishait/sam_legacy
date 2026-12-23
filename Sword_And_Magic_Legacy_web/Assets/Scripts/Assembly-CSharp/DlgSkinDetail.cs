using System.Collections.Generic;
using UnityEngine;

public class DlgSkinDetail : DlgChild
{
	public DlgGridView _gridView;

	public UILabel _name;

	public GameObject _lockRoot;

	public GameObject InLockRoot;

	public DlgButton UnlockBtn;

	public GameObject UnLockRoot;

	public GameObject InActiveRoot;

	public DlgButton ActiveBtn;

	public DlgSimpleTabView _genderTabView;

	public UILabel _progress;

	private SKIN_CONFIG mBaseData;

	private DlgSkinCell mSkinCell;

	private uint[] mUnlockEquipIDs;

	public override void OnInit()
	{
		base.OnInit();
		_genderTabView.Init(OnCellSelected);
		if (ActiveBtn != null)
		{
			ActiveBtn.SetOnClickCallback(ActiveBtnOnClick);
		}
		if (UnlockBtn != null)
		{
			UnlockBtn.SetOnClickCallback(UnlockSkinOnClick);
		}
	}

	public void Init(DlgSkinCell skinCell)
	{
		if (skinCell == null || skinCell.SkinUIData == null || skinCell.BaseConf == null || UEGlobal.GetUserSkin() == null || _genderTabView == null || UEGlobal.GetHostPlayer() == null)
		{
			return;
		}
		mSkinCell = skinCell;
		mBaseData = skinCell.BaseConf;
		mUnlockEquipIDs = UEGlobal.GetUserSkin().GetValidEquipIDs(mSkinCell.SkinUIData.tid);
		if (_name != null)
		{
			_name.text = mBaseData.name;
		}
		if (_lockRoot != null)
		{
			_lockRoot.SetActive(mUnlockEquipIDs.Length > 0);
		}
		_progress.text = UIUtility.GetProgressText(UEGlobal.GetUserSkin().GetCurUnlockCount(mUnlockEquipIDs), mUnlockEquipIDs.Length);
		_gridView.Init(mUnlockEquipIDs.Length, OnCreateGridCell, OnSelectGridCell);
		_gridView.UpdateView();
		_genderTabView.UpdateView();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (UEPlayerUtil.GetProfGenderOpenState(hostPlayer.Profession, 0) != 2)
			{
				DlgGridCell cell = _genderTabView.GetCell(0);
				if (cell != null)
				{
					cell.Hide();
				}
			}
			if (UEPlayerUtil.GetProfGenderOpenState(hostPlayer.Profession, 1) != 2)
			{
				DlgGridCell cell2 = _genderTabView.GetCell(1);
				if (cell2 != null)
				{
					cell2.Hide();
				}
			}
		}
		if (_genderTabView.CurSelectlIndex < 0)
		{
			int index = ((hostPlayer != null) ? UEGlobal.GetHostPlayer().Gender : 0);
			_genderTabView.SelectCell(index);
		}
		else
		{
			_genderTabView.NotSelectIfIndexSame = false;
			_genderTabView.SelectCell(_genderTabView.CurSelectlIndex);
			_genderTabView.NotSelectIfIndexSame = true;
		}
		UpdateContent();
	}

	public void Refresh()
	{
		_gridView.UpdateView();
	}

	private void UpdateContent()
	{
		if (mSkinCell == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (mSkinCell.IsUnlock)
		{
			if (UnLockRoot != null)
			{
				UnLockRoot.SetActive(true);
			}
			if (UnlockBtn != null)
			{
				UnlockBtn.Show(false);
			}
			if (InLockRoot != null)
			{
				InLockRoot.SetActive(false);
			}
			if (hostPlayer.SkinID == mBaseData.id)
			{
				if (ActiveBtn != null)
				{
					ActiveBtn.Show(false);
				}
				if (InActiveRoot != null)
				{
					InActiveRoot.SetActive(true);
				}
				return;
			}
			if (ActiveBtn != null)
			{
				ActiveBtn.Show(true);
				ActiveBtn.SetGray(false);
			}
			if (InActiveRoot != null)
			{
				InActiveRoot.SetActive(false);
			}
			return;
		}
		if (InActiveRoot != null)
		{
			InActiveRoot.SetActive(false);
		}
		if (ActiveBtn != null)
		{
			ActiveBtn.Show(true);
			ActiveBtn.SetGray(true);
		}
		if (UnLockRoot != null)
		{
			UnLockRoot.SetActive(false);
		}
		if (mSkinCell.CanUnlock())
		{
			if (UnlockBtn != null)
			{
				UnlockBtn.Show(true);
			}
			if (InLockRoot != null)
			{
				InLockRoot.SetActive(false);
			}
		}
		else
		{
			if (UnlockBtn != null)
			{
				UnlockBtn.Show(false);
			}
			if (InLockRoot != null)
			{
				InLockRoot.SetActive(true);
			}
		}
	}

	public void OnCreateGridCell(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			component.SetItem(mUnlockEquipIDs[index]);
		}
		uint tid = mUnlockEquipIDs[index];
		bool flag = UEGlobal.GetUserSkin() != null && UEGlobal.GetUserSkin().IsGetEquip(tid);
		bool flag2 = UEGlobal.GetUserSkin() != null && UEGlobal.GetUserSkin().IsWearEquip(tid);
		UISprite cellComponent = cell.GetCellComponent<UISprite>(0);
		Transform cellComponent2 = cell.GetCellComponent<Transform>(1);
		if (cellComponent != null && cellComponent2 != null)
		{
			cell.SetGray(!flag);
			cellComponent.gameObject.SetActive(flag2);
			cellComponent2.gameObject.SetActive(flag && !flag2 && !mSkinCell.IsUnlock);
		}
	}

	public void OnSelectGridCell(DlgGridCell cell, int index)
	{
		uint num = mUnlockEquipIDs[index];
		bool flag = UEGlobal.GetUserSkin() != null && UEGlobal.GetUserSkin().IsGetEquip(num);
		bool flag2 = UEGlobal.GetUserSkin() != null && UEGlobal.GetUserSkin().IsWearEquip(num);
		if (flag)
		{
			if (flag2)
			{
				int slot = UEGlobal.GetHostEquipment().FindItem(num);
				UEIvtrEquip ivtrItem = UEGlobal.GetHostEquipment().GetItem(slot) as UEIvtrEquip;
				UIUtility.ShowIvtrItemHover(ivtrItem);
				return;
			}
			bool flag3 = UEGlobal.GetUserSkin() != null && UEGlobal.GetUserSkin().FindCanWearItem(num);
			int slot2;
			UEIvtrEquip uEIvtrEquip = FindEquip(num, out slot2);
			if (uEIvtrEquip != null && slot2 >= 0)
			{
				if (flag3 && !mSkinCell.IsUnlock)
				{
					int equipSlot = (int)uEIvtrEquip.GetEquipSlot();
					uEIvtrEquip.Use(IVTR_TYPE.IVTR_EQUIP_PACK, slot2, equipSlot);
				}
				else
				{
					UIUtility.ShowIvtrItemHover(uEIvtrEquip, DlgEquipHover.From.OtherOwnEquip, EQUIPMENT_SLOT.INVALID, slot2);
				}
			}
		}
		else
		{
			UIUtility.ShowIvtrItemHover(num);
		}
	}

	private UEIvtrEquip FindEquip(uint tid, out int slot)
	{
		slot = -1;
		UEInventory hostEquipPack = UEGlobal.GetHostEquipPack();
		if (hostEquipPack != null)
		{
			List<uint> allItemSlotsByTid = hostEquipPack.GetAllItemSlotsByTid(tid);
			if (allItemSlotsByTid != null)
			{
				for (int i = 0; i < allItemSlotsByTid.Count; i++)
				{
					UEIvtrEquip uEIvtrEquip = hostEquipPack.GetItem((int)allItemSlotsByTid[i]) as UEIvtrEquip;
					if (uEIvtrEquip != null)
					{
						slot = (int)allItemSlotsByTid[i];
						return uEIvtrEquip;
					}
				}
			}
		}
		return null;
	}

	private void UnlockSkinOnClick()
	{
		if (mSkinCell != null && mSkinCell.SkinUIData != null)
		{
			UEC2SCmd.CmdPlayerUnlockSkin((ushort)mSkinCell.SkinUIData.tid, 1, 0);
		}
	}

	private void ActiveBtnOnClick()
	{
		if (mSkinCell != null && mSkinCell.SkinUIData != null)
		{
			if (!mSkinCell.IsUnlock)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SKIN_ACTIVE_UNLOCK"));
			}
			else
			{
				UEC2SCmd.CmdPlayerSwitchSkin((ushort)mSkinCell.SkinUIData.tid);
			}
		}
	}

	private void OnCellSelected(DlgGridCell cell, int index)
	{
		DlgSkinDemoPlayer dialog = UEGlobal.GetUIMan().GetDialog<DlgSkinDemoPlayer>();
		if (dialog != null)
		{
			dialog.ChangeGender(index);
			UpdateContent();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mUnlockEquipIDs = null;
	}
}
