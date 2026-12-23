using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEHangInteractOperate
{
	public class HANG_POINT_INTERACT
	{
		public Transform interactTransform;

		public float DistToHostH;

		public Vector3 GetHangRoteDir(Transform playerHang, Transform player)
		{
			if (playerHang == null || player == null)
			{
				return Vector3.zero;
			}
			Quaternion quaternion = Quaternion.FromToRotation(playerHang.right, interactTransform.right);
			return quaternion * player.forward;
		}
	}

	public uint Tid;

	public int InteractSize;

	protected List<HANG_POINT_INTERACT> mInteracts = new List<HANG_POINT_INTERACT>();

	protected UEObject mObject;

	protected int effectInteractIndex;

	public bool isEventActive { get; set; }

	public UEHangInteractOperate(UEObject obj)
	{
		mObject = obj;
	}

	public virtual void Init(uint tid)
	{
		Tid = tid;
	}

	public virtual void SetFurnitureHang()
	{
	}

	public virtual HANG_POINT_INTERACT GetFurnitureHang(int index)
	{
		if (mInteracts != null && mInteracts.Count > index && index >= 0)
		{
			return mInteracts[index];
		}
		return null;
	}

	public virtual void Tick(uint deltime)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			for (int i = 0; i < mInteracts.Count; i++)
			{
				if (mInteracts[i] != null && mInteracts[i].interactTransform != null)
				{
					mInteracts[i].DistToHostH = UEMathUtil.MagnitudeH(mInteracts[i].interactTransform.position - hostPlayer.GetPos());
				}
			}
		}
		if (!isEventActive)
		{
			int nearestAndCanUse = GetNearestAndCanUse();
			if (nearestAndCanUse >= 0)
			{
				InitEvent(nearestAndCanUse);
			}
			else
			{
				DeleteEvent();
			}
		}
		else
		{
			OnEvent();
		}
	}

	public int GetNearestAndCanUse()
	{
		float num = 999f;
		int result = -1;
		for (int i = 0; i < mInteracts.Count; i++)
		{
			if (CanUse(i) && num > mInteracts[i].DistToHostH)
			{
				num = mInteracts[i].DistToHostH;
				result = i;
			}
		}
		return result;
	}

	public virtual bool CanUse(int interactIndex)
	{
		return true;
	}

	public virtual void InitEvent(int arminteract)
	{
		effectInteractIndex = arminteract;
	}

	public virtual void DeleteEvent()
	{
		effectInteractIndex = -1;
	}

	public virtual void OnEvent()
	{
	}

	public virtual void Release()
	{
	}
}
