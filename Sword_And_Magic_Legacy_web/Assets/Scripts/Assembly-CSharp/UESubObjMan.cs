using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UESubObjMan : UEManager
{
	private Dictionary<long, UESubObj> mDictSubObj = new Dictionary<long, UESubObj>();

	private long[] lstRemove = new long[128];

	private const int SIZE_REMOVETAB = 128;

	public UESubObjMan(UEWorld world)
		: base(world)
	{
		base.idManger = 3;
		base.ManObj = UEMonoTools.NewGameObject("SubObjects");
		Object.DontDestroyOnLoad(base.ManObj);
	}

	public Dictionary<long, UESubObj> GetSubObjDict()
	{
		return mDictSubObj;
	}

	public override void Tick(uint deltime)
	{
		UpdateSubObjInRange(deltime);
		int num = 0;
		Dictionary<long, UESubObj>.Enumerator enumerator = mDictSubObj.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UESubObj value = enumerator.Current.Value;
			if (value.ShouldDisappear())
			{
				if (num < 128)
				{
					lstRemove[num] = enumerator.Current.Key;
					num++;
				}
			}
			else
			{
				value.Tick(deltime);
			}
		}
		for (int i = 0; i < num; i++)
		{
			SubObjLeave(lstRemove[i]);
		}
	}

	public UESubObj GetSubObj(long sid, uint bornStamp = 0u)
	{
		UESubObj value = null;
		mDictSubObj.TryGetValue(sid, out value);
		if (value == null)
		{
			return null;
		}
		if (bornStamp != 0 && bornStamp != value.BornStamp)
		{
			return null;
		}
		return value;
	}

	public bool SubObjEnter(InfoSubObj info, bool born, float startTime)
	{
		UESubObj subObj = GetSubObj(info.sid);
		if (subObj == null)
		{
			if ((subObj = CreateSubObj(info, born, startTime)) == null)
			{
				return false;
			}
			mDictSubObj.Add(info.sid, subObj);
		}
		else
		{
			subObj.SetDead(false);
		}
		return true;
	}

	public UESubObj CreateSubObj(InfoSubObj info, bool born, float startTime)
	{
		UESubObj uESubObj = new UESubObj(this);
		if (uESubObj == null)
		{
			return null;
		}
		uESubObj.SetParent(base.ManObj.transform);
		uESubObj.BornStamp = base.masterWorld.GetBornStamp();
		uESubObj.BornInSight = born;
		if (!uESubObj.Init(info, startTime))
		{
			UELogMan.LogError("UESubObjMan::CreateSubObj Error! " + info.sid);
			return null;
		}
		if (!uESubObj.Visible)
		{
			return null;
		}
		return uESubObj;
	}

	public void SubObjLeave(long sid, bool isDirectLeave = true)
	{
		UESubObj subObj = GetSubObj(sid);
		if (subObj != null)
		{
			UEObject ownerObj = subObj.GetOwnerObj();
			if (ownerObj == null || ownerObj.IsPlayer() || ownerObj.IsNPC())
			{
			}
			if (!isDirectLeave)
			{
				subObj.SetDead(true);
				return;
			}
			subObj.Release();
			subObj = null;
			mDictSubObj.Remove(sid);
		}
	}

	private void UpdateSubObjInRange(uint deltime)
	{
		int num = 0;
		Dictionary<long, UESubObj>.Enumerator enumerator = mDictSubObj.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UESubObj value = enumerator.Current.Value;
			if (value.DistToHostH >= 500f && num < 128)
			{
				lstRemove[num] = enumerator.Current.Key;
				num++;
			}
		}
		for (int i = 0; i < num; i++)
		{
			SubObjLeave(lstRemove[i]);
		}
	}

	public override bool OnEnterWorld(UEWorld uEWorld)
	{
		base.OnEnterWorld(uEWorld);
		return true;
	}

	public override bool OnLeaveWorld()
	{
		base.OnLeaveWorld();
		Dictionary<long, UESubObj>.Enumerator enumerator = mDictSubObj.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				enumerator.Current.Value.Release();
			}
		}
		mDictSubObj.Clear();
		mDictSubObj = null;
		lstRemove = null;
		return true;
	}
}
