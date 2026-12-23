using UnityEngine;

public class DlgMountCell : DlgGridCell
{
	public UILabel UnlockItem;

	public UILabel LockItem;

	public UILabel Level;

	public GameObject Active;

	private UECounter mCounterForRedPoint;

	private MountCell mData;

	public DlgMountCell()
	{
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
	}

	public void Init(int index, MountCell data)
	{
		mData = data;
		base.Index = index;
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

	private void CheckRedPoint()
	{
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser == null)
		{
			return;
		}
		UEHostMount hostMount = hostUser.HostMount;
		if (hostMount == null || mData == null)
		{
			return;
		}
		if (hostMount.CanMountBeTimeActive(mData.mountID) || hostMount.CanMountUnlock(mData.mountID))
		{
			ShowRedPoint(true, RedPointType.Yellow);
		}
		else if (hostMount.IsFullMount(hostMount.GetUnlockMountInfo(mData.mountID)))
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig != null && specialIDConfig.mount_equip_unlock_level <= UEGlobal.GetHostPlayerLevel() && UEGlobal.GetLottery().CanFreeLotteryMount())
			{
				ShowRedPoint(true, RedPointType.Yellow);
			}
		}
		else if (hostMount.CanMountBeUpgraded(mData.mountID))
		{
			ShowRedPoint(true);
		}
		else if (hostMount.HaveEmptySlotAndCanEquip(mData.mountID))
		{
			ShowRedPoint(true);
		}
		else
		{
			ShowRedPoint(false);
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
