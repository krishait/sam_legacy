using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEMaidObjMan : UEManager
{
	private Dictionary<int, UEMaid> maidDic = new Dictionary<int, UEMaid>();

	public UEMaidObjMan(UEWorld world)
		: base(world)
	{
		base.idManger = 7;
		base.ManObj = UEMonoTools.NewGameObject("Maid");
		Object.DontDestroyOnLoad(base.ManObj);
	}

	public override bool OnLeaveWorld()
	{
		base.OnLeaveWorld();
		if (!UEGlobal.isInHomeHouseInstance())
		{
			return false;
		}
		maidDic.Clear();
		return true;
	}

	public override bool RayTrace(UERayTrace pTraceInfo)
	{
		if (!UEGlobal.isInHomeHouseInstance())
		{
			return false;
		}
		bool result = false;
		Dictionary<int, UEMaid>.Enumerator enumerator = maidDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEMaid value = enumerator.Current.Value;
			if (value.CanSelect() && value.RayTrace(pTraceInfo))
			{
				result = true;
			}
		}
		return result;
	}

	public bool ProcessMessage(UEMsg msg)
	{
		int id = msg.id;
		if (id == 400)
		{
			OnMsgTap(msg);
		}
		return true;
	}

	private void OnMsgTap(UEMsg msg)
	{
		Vector2 vector = new Vector2(UEMathUtil.Fix16ToFloat(msg.param1), UEMathUtil.Fix16ToFloat(msg.param2));
		Ray ray = UEEngineRoot.UECamera.Camera.ScreenPointToRay(vector);
		UETraceRt traceRt;
		if (UECollision.RayTrace(ray.origin, ray.direction, 2000f, out traceRt))
		{
			long objectID = traceRt.objectID;
			uint hitEntity = traceRt.hitEntity;
			if (hitEntity == 7)
			{
			}
		}
	}

	public bool IsAllMaidEntityInit()
	{
		Dictionary<int, UEMaid>.Enumerator enumerator = maidDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEMaid value = enumerator.Current.Value;
			if (value == null || value.GetActiveEntity() == null || value.GetActiveEntity().transform == null)
			{
				return false;
			}
		}
		return true;
	}

	public void AllMaidWelcom()
	{
		Dictionary<int, UEMaid>.Enumerator enumerator = maidDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEMaid value = enumerator.Current.Value;
			if (value != null && value.GetActiveEntity() != null && value.GetActiveEntity().transform != null && value.FSM != null && value.FSM.curState != null)
			{
				UEMaidStateStand curStateAs_Stand = value.FSM.GetCurStateAs_Stand();
				if (curStateAs_Stand != null)
				{
					curStateAs_Stand.PlayWelComAction();
				}
			}
		}
	}

	public UEMaid GetMaid(int index)
	{
		Dictionary<int, UEMaid>.Enumerator enumerator = maidDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEMaid value = enumerator.Current.Value;
			if (value != null && value.Mid == index)
			{
				return value;
			}
		}
		return null;
	}

	public void DeleteMaidByIndex(int index)
	{
		UEMaid value;
		if (maidDic != null && maidDic.TryGetValue(index, out value))
		{
			value.Release();
			maidDic.Remove(index);
		}
	}

	public UEMaid CreateDemoMaid(MaidInfo info)
	{
		UEMaid uEMaid = new UEMaid(null);
		uEMaid.Init(info);
		return uEMaid;
	}

	public UEMaid ActiveNewMaid(MaidInfo info)
	{
		UEMaid maid = GetMaid(info.Mid);
		if (maid != null)
		{
			return maid;
		}
		if (UEGlobal.GetHomeMaidMan() != null)
		{
			DeleteMaidByIndex(UEGlobal.GetHomeMaidMan().currentMaidId);
			UEGlobal.GetHomeMaidMan().currentMaidId = info.Mid;
			UEGlobal.GetHomeMaidMan().currentOutwardIndex = info.outwardIndex;
		}
		return AddNewMaid(info);
	}

	public UEMaid AddNewMaid(MaidInfo info)
	{
		UEMaid uEMaid = CreateMaidObj(info);
		if (uEMaid != null && UEGlobal.GetHomelandMan() != null)
		{
			UEHomeInstanceConf.HouseInfo currentHouseXML = UEGlobal.GetHomelandMan().GetCurrentHouseXML();
			if (currentHouseXML != null)
			{
				uEMaid.SetPos(currentHouseXML.MaidPosXYZ);
				Quaternion quaternion = Quaternion.Euler(currentHouseXML.MaidDir);
				uEMaid.SetDir(quaternion * Vector3.forward);
			}
		}
		return uEMaid;
	}

	private UEMaid CreateMaidObj(MaidInfo info)
	{
		UEMaid uEMaid = new UEMaid(this);
		uEMaid.SetParent(base.ManObj.transform);
		uEMaid.BornStamp = base.masterWorld.GetBornStamp();
		if (!uEMaid.Init(info))
		{
			UELogMan.LogError("UEHomeFurnitureMan::CreateMaidObj Error!");
			return null;
		}
		maidDic.Add(info.Mid, uEMaid);
		return uEMaid;
	}

	public override void Tick(uint deltime)
	{
		if (!UEGlobal.isInHomeHouseInstance())
		{
			return;
		}
		Dictionary<int, UEMaid>.Enumerator enumerator = maidDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				enumerator.Current.Value.Tick(deltime);
			}
		}
		base.Tick(deltime);
	}
}
