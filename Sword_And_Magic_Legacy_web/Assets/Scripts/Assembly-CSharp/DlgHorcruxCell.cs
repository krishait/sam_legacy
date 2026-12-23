using System.Collections.Generic;
using UnityEngine;

public class DlgHorcruxCell : DlgGridCell
{
	public GameObject ActiveNode;

	public GameObject UnlockNode;

	public UILabel UnlockNameLabel;

	public UILabel UnlockLVLabel;

	public GameObject LockNode;

	public UILabel LockNameLabel;

	private UIDataHorcrux mDataHorcrux;

	private UECounter mCounter;

	private UnlockHorInfo mUnlockInfo;

	private UEHostHorcrux mHorMan;

	public void Init(UIDataHorcrux horConfig)
	{
		mDataHorcrux = horConfig;
		if (mDataHorcrux != null)
		{
			if (UnlockNameLabel != null)
			{
				UnlockNameLabel.text = horConfig.name;
			}
			if (LockNameLabel != null)
			{
				LockNameLabel.text = horConfig.name;
			}
			RefreshHorState();
			mCounter = new UECounter();
			mCounter.period = 500u;
		}
	}

	public void RefreshHorState()
	{
		if (mDataHorcrux == null)
		{
			return;
		}
		mHorMan = UEGlobal.GetHostHorcruxMan();
		if (mHorMan == null)
		{
			return;
		}
		HORCRUX_CONFIG horcruxConfig = UEHostHorcrux.GetHorcruxConfig(mDataHorcrux.tid);
		if (horcruxConfig == null)
		{
			return;
		}
		mUnlockInfo = mHorMan.GetUnlockHorInfoById(mDataHorcrux.tid);
		if (mUnlockInfo == null)
		{
			if (ActiveNode != null)
			{
				ActiveNode.SetActive(false);
			}
			if (UnlockNode != null)
			{
				UnlockNode.SetActive(false);
			}
			if (LockNode != null)
			{
				LockNode.SetActive(true);
			}
			return;
		}
		if (LockNode != null)
		{
			LockNode.SetActive(false);
		}
		if (ActiveNode != null)
		{
			ActiveNode.SetActive(mHorMan.GetActiveHorcruxId() == mDataHorcrux.tid);
		}
		if (UnlockNode != null)
		{
			UnlockNode.SetActive(true);
		}
		if (UnlockLVLabel != null)
		{
			if (mUnlockInfo.GetStageType() == UEHostHorcrux.HorcruxStageType.Max)
			{
				UnlockLVLabel.text = UEGlobal.GetString("MOUNT_LEVELFULL");
			}
			else
			{
				UnlockLVLabel.text = string.Format(UEGlobal.GetString("MOUNT_LEVEL"), mUnlockInfo.HorcruxStage);
			}
		}
	}

	public uint GetHorId()
	{
		if (mDataHorcrux != null)
		{
			return mDataHorcrux.tid;
		}
		return 0u;
	}

	public UIDataHorcrux GetUIData()
	{
		return mDataHorcrux;
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter == null || !mCounter.IncCounter(cnt))
		{
			return;
		}
		mCounter.Reset();
		if (mUnlockInfo != null)
		{
			if (mUnlockInfo.CheckBreak() || mUnlockInfo.CheckUpgrade())
			{
				ShowRedPoint(true);
			}
			else
			{
				ShowRedPoint(false);
			}
		}
		else
		{
			if (mHorMan == null)
			{
				return;
			}
			List<UnLockCondition> unlockCondition = mHorMan.GetUnlockCondition(mDataHorcrux.tid);
			bool isShow = true;
			for (int i = 0; i < unlockCondition.Count; i++)
			{
				if (!unlockCondition[i].CanActive())
				{
					isShow = false;
					break;
				}
			}
			ShowRedPoint(isShow, RedPointType.Yellow);
		}
	}
}
