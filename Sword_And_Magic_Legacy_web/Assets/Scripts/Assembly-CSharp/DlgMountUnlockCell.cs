using UnityEngine;

public class DlgMountUnlockCell : DlgGridCell
{
	public UILabel MountUnlockName;

	public UILabel MountUnlockNum;

	public GameObject ServantUnLock;

	public GameObject ItemUnlock;

	public DlgButton ServantItemBtn;

	public GameObject staticHead;

	public DlgButton ItemBtn;

	public DlgServantCell serverCell;

	public DlgInventoryItem dlgInventoryItem;

	private int m_mountId;

	private UEHostMount mMount;

	private UEMountMan mountMan;

	public void Init(int mountID)
	{
		m_mountId = mountID;
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountID);
		if (mountConfig == null)
		{
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null)
		{
			return;
		}
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount == null)
		{
			return;
		}
		mountMan = UEGlobal.GetMountMan();
		if (mountMan == null || MountUnlockName == null || MountUnlockNum == null || ServantUnLock == null || staticHead == null || ItemUnlock == null || ServantItemBtn == null || ItemBtn == null || serverCell == null)
		{
			return;
		}
		int usingUnlockCells = 0;
		mountMan.CanUnlock(mountID, out usingUnlockCells);
		if (base.Index < usingUnlockCells)
		{
			Show(true);
			staticHead.SetActive(false);
			MountUnlockName.text = mountMan.GetDes(mountID, base.Index);
			MountUnlockNum.text = mountMan.GetUnlockNumDes(mountID, base.Index);
			switch (mountMan.GetUnLockType(mountID))
			{
			case UEMountMan.UnlockType.NONE:
				Show(false);
				break;
			case UEMountMan.UnlockType.MOUNT_NUM:
			case UEMountMan.UnlockType.TASK:
				if (ServantUnLock != null)
				{
					ServantUnLock.SetActive(false);
				}
				if (ItemUnlock != null)
				{
					ItemUnlock.SetActive(false);
				}
				break;
			case UEMountMan.UnlockType.ITEM:
				if (ServantUnLock != null)
				{
					ServantUnLock.SetActive(false);
				}
				if (ItemUnlock != null)
				{
					ItemUnlock.SetActive(true);
				}
				dlgInventoryItem.SetItem(mountConfig.unlock_req_item[base.Index].unlock_req_item_tid);
				ItemBtn.SetOnClickCallback(OnClickItemCell);
				break;
			case UEMountMan.UnlockType.SERVANT:
			{
				if (ServantUnLock != null)
				{
					ServantUnLock.SetActive(true);
				}
				if (ItemUnlock != null)
				{
					ItemUnlock.SetActive(false);
				}
				ServantItemBtn.SetOnClickCallback(OnClickServantCell);
				UEHostServant.ServantItem servantItem = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem(mountMan.ServantData[base.Index].id));
				if (servantItem != null)
				{
					staticHead.SetActive(base.Index == 0);
					serverCell.Init(servantItem);
					serverCell.SetLevel((int)mountMan.ServantData[base.Index].level);
					serverCell.SetStarNum((int)mountMan.ServantData[base.Index].star);
					if (servantItem.Level >= mountMan.ServantData[base.Index].level && servantItem.StarNum >= mountMan.ServantData[base.Index].star)
					{
						MountUnlockNum.text = "1/1";
					}
					else
					{
						MountUnlockNum.text = "0/1";
					}
				}
				break;
			}
			case UEMountMan.UnlockType.MOUNT:
				if (ServantUnLock != null)
				{
					ServantUnLock.SetActive(false);
				}
				if (ItemUnlock != null)
				{
					ItemUnlock.SetActive(false);
				}
				break;
			}
		}
		else
		{
			Show(false);
		}
	}

	public void OnClickItemCell()
	{
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)m_mountId);
		if (mountConfig != null)
		{
			UIUtility.ShowIvtrItemHover(mountConfig.unlock_req_item[base.Index].unlock_req_item_tid);
		}
	}

	public void OnClickServantCell()
	{
		DlgMinionMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
		if (!(dialog != null) || !(dialog._gridViewTab != null))
		{
			return;
		}
		dialog._gridViewTab.SelectCell(0);
		DlgServantPropertyMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgServantPropertyMain>();
		if (!(dialog2 != null) || !(dialog2._gridViewTab != null))
		{
			return;
		}
		dialog2._gridViewTab.SelectCell(3);
		DlgServantCollection dialog3 = UEGlobal.GetUIMan().GetDialog<DlgServantCollection>();
		if (!(dialog3 != null))
		{
			return;
		}
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return;
		}
		for (int i = 0; i < hostServant.LstServantItem.Count; i++)
		{
			if (hostServant.LstServantItem[i].GetID() == mountMan.ServantData[base.Index].id && dialog3.AllItemsView != null)
			{
				dialog3.AllItemsView.SelectCell(i);
				break;
			}
		}
	}
}
