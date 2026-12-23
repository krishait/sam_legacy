using UnityEngine;

public class DlgMountSealCell : DlgGridCell
{
	public UILabel UnlockItem;

	public UILabel LockItem;

	public UILabel Level;

	public GameObject Active;

	public DlgGridView MountEquipSlotGridView;

	private UECounter mCounterForRedPoint;

	private MountCell mData;

	private UEHostMount mMount;

	private UEMountMan mountMan;

	private UEMountSealMan sealMan;

	public DlgMountSealCell()
	{
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
	}

	public void Init(int index, MountCell data)
	{
		mData = data;
		base.Index = index;
		mMount = UEGlobal.GetHostMount();
		mountMan = UEGlobal.GetMountMan();
		sealMan = UEGlobal.GetMountSealMan();
		if (mMount == null || sealMan == null || mountMan == null)
		{
			return;
		}
		RefeshMountEquipSlot(data.mountID);
		if (data.isActive)
		{
			Active.gameObject.SetActive(true);
		}
		else
		{
			Active.gameObject.SetActive(false);
		}
		if (!data.islock || data.isTimeActive)
		{
			if (LockItem != null)
			{
				LockItem.gameObject.SetActive(false);
			}
			if (UnlockItem != null)
			{
				UnlockItem.gameObject.SetActive(true);
				UnlockItem.text = data.name;
			}
			if (Level != null)
			{
				if (data.level == 0)
				{
					Level.text = string.Empty;
				}
				else if (!data.isMaxStage)
				{
					Level.text = string.Format(UEGlobal.GetString("MOUNT_LEVEL"), data.level);
				}
				else
				{
					Level.text = UEGlobal.GetString("MOUNT_LEVELFULL");
				}
			}
		}
		else if (data.islock)
		{
			if (UnlockItem != null)
			{
				UnlockItem.gameObject.SetActive(false);
			}
			if (LockItem != null)
			{
				LockItem.gameObject.SetActive(true);
			}
			if (LockItem != null)
			{
				LockItem.text = data.name;
			}
			if (Active != null && !data.isTimeActive)
			{
				Active.SetActive(false);
			}
		}
	}

	public void RefeshMountEquipSlot(int id)
	{
		if (mountMan != null && MountEquipSlotGridView != null)
		{
			MountEquipSlotGridView.Clear();
			int slotCount = (mMount != null && mMount.GetMountEquipSlotQuilty(id) != null) ? mMount.GetMountEquipSlotQuilty(id).Count : 5;
			MountEquipSlotGridView.Init(slotCount, OnCreateMountEquipSlotCell);
			MountEquipSlotGridView.UpdateView();
		}
	}

	public void OnCreateMountEquipSlotCell(DlgGridCell item, int index)
	{
		if (mMount == null || sealMan == null || mountMan == null || mData == null)
		{
			return;
		}
		DlgMountEquipSlotItem component = item.GetComponent<DlgMountEquipSlotItem>();
		if (component != null && mMount.GetMountEquipSlotQuilty(mData.mountID) != null && mMount.GetMountEquipSlotQuilty(mData.mountID).Count > index)
		{
			component.Init(index, (int)mMount.GetMountEquipSlotQuilty(mData.mountID)[index]);
			UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mData.mountID);
			if (unlockMountInfo != null)
			{
				component.SetGemId((uint)unlockMountInfo.MountEquipId[index]);
			}
			else
			{
				component.SetGemId(0u);
			}
			component.SetInlayFlag(mountMan.CanEquipInMountAboutSlot(mData.mountID, false));
		}
	}

	private void CheckRedPoint()
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			if (hostMount.HaveEmptySlotAndCanEquip(mData.mountID))
			{
				ShowRedPoint(true);
			}
			else if (hostMount.HaveMountEquipCanUpgrade(mData.mountID))
			{
				ShowRedPoint(true);
			}
			else
			{
				ShowRedPoint(false);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounterForRedPoint != null && mCounterForRedPoint.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			CheckRedPoint();
			mCounterForRedPoint.Reset();
		}
	}
}
