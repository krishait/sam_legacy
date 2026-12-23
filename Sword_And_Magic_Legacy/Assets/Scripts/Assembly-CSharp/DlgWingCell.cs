using System.Collections.Generic;
using UnityEngine;

public class DlgWingCell : DlgGridCell
{
	public GameObject UnlockObj;

	public GameObject LockObj;

	public UILabel UnlockItem;

	public UILabel LockItem;

	public UILabel UnlockLevelLabel;

	public UILabel LockLevelLabel;

	public GameObject Active;

	public WingCell mData;

	private UECounter mCounterForRedPoint;

	private UEHostWing mInfo;

	public DlgWingCell()
	{
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
	}

	public void Init(int index, WingCell data)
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
		if (data.state != WING_STATE.WING_STATE_LOCKED || data.isTimeActive)
		{
			if (LockObj != null)
			{
				LockObj.gameObject.SetActive(false);
			}
			if (UnlockObj != null)
			{
				UnlockObj.gameObject.SetActive(true);
			}
			if (UnlockItem != null && UnlockLevelLabel != null)
			{
				UnlockItem.text = data.name;
				List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
				for (int i = 0; i < lstWing.Count; i++)
				{
					if (lstWing[i].tid == data.wingID)
					{
						UnlockLevelLabel.text = UEHostWing.GetWingStageString(lstWing[i].level);
						break;
					}
				}
			}
		}
		else if (data.state == WING_STATE.WING_STATE_LOCKED)
		{
			if (UnlockObj != null)
			{
				UnlockObj.gameObject.SetActive(false);
			}
			if (LockObj != null)
			{
				LockObj.gameObject.SetActive(true);
			}
			if (LockItem != null)
			{
				LockItem.text = data.name;
			}
			if (LockLevelLabel != null)
			{
				List<UIDataWing> lstWing2 = UIDataUtil.GetLstWing();
				for (int j = 0; j < lstWing2.Count; j++)
				{
					if (lstWing2[j].tid == data.wingID)
					{
						LockLevelLabel.text = UEHostWing.GetWingStageString(lstWing2[j].level);
						break;
					}
				}
			}
			if (Active != null && !data.isTimeActive)
			{
				Active.SetActive(false);
			}
		}
		mInfo = ((UEGlobal.GetHostUser() == null) ? null : UEGlobal.GetHostUser().HostWing);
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

	private void CheckRedPoint()
	{
		if (mInfo != null)
		{
			if (mInfo.CanWingBeTimeActive((uint)mData.wingID) || mInfo.CanWingUnlock((uint)mData.wingID))
			{
				ShowRedPoint(true, RedPointType.Yellow);
			}
			else if (mInfo.CanWingUpgradeOrBreak((uint)mData.wingID))
			{
				ShowRedPoint(true);
			}
			else
			{
				ShowRedPoint(false);
			}
		}
	}
}
