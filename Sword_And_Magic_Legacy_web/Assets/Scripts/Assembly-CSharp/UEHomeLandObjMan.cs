using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEHomeLandObjMan : UEManager
{
	public class HomeObjNormalInfo
	{
		public Vector3 pos;

		public Vector3 dir;

		public UEHomeLandObjType type;

		public uint homeDateID;

		public string modelPath;
	}

	private List<UEHomeLandObj> mDictHomeLandObjList = new List<UEHomeLandObj>();

	private List<HomeObjNormalInfo> objBaseInfoList = new List<HomeObjNormalInfo>();

	public UEHomeLandObjMan(UEWorld world)
		: base(world)
	{
		base.idManger = 5;
		base.ManObj = UEMonoTools.NewGameObject("HomeLandObj");
		Object.DontDestroyOnLoad(base.ManObj);
		Init();
	}

	public void Init()
	{
		objBaseInfoList.Clear();
		List<UIDataHomeLandObj> lstHomeObj = UIDataUtil.GetLstHomeObj();
		for (int i = 0; i < lstHomeObj.Count; i++)
		{
			HomeObjNormalInfo homeObjNormalInfo = new HomeObjNormalInfo();
			homeObjNormalInfo.pos = new Vector3(lstHomeObj[i].px, lstHomeObj[i].py, lstHomeObj[i].pz);
			homeObjNormalInfo.dir = new Vector3(lstHomeObj[i].rx, lstHomeObj[i].ry, lstHomeObj[i].rz);
			homeObjNormalInfo.homeDateID = lstHomeObj[i].dateId;
			homeObjNormalInfo.type = (UEHomeLandObjType)lstHomeObj[i].type;
			homeObjNormalInfo.modelPath = lstHomeObj[i].modelPath;
			objBaseInfoList.Add(homeObjNormalInfo);
		}
	}

	public List<HomeObjNormalInfo> GetHomeNavPointInfo()
	{
		List<HomeObjNormalInfo> list = new List<HomeObjNormalInfo>();
		for (int i = 0; i < objBaseInfoList.Count; i++)
		{
			if (objBaseInfoList[i] != null && objBaseInfoList[i].type == UEHomeLandObjType.Just_For_Pathfinding)
			{
				list.Add(objBaseInfoList[i]);
			}
		}
		return list;
	}

	public Vector3 GetHomeLandObjPos(uint homeDateID, UEHomeLandObjType type)
	{
		for (int i = 0; i < objBaseInfoList.Count; i++)
		{
			if (objBaseInfoList[i] != null && objBaseInfoList[i].homeDateID == homeDateID && objBaseInfoList[i].type == type)
			{
				return objBaseInfoList[i].pos;
			}
		}
		return Vector3.zero;
	}

	public UEHomeLandObj GetHomeLandObj(uint homeDateID, UEHomeLandObjType type)
	{
		for (int i = 0; i < mDictHomeLandObjList.Count; i++)
		{
			if (mDictHomeLandObjList[i] != null && mDictHomeLandObjList[i].homeDateID == homeDateID && mDictHomeLandObjList[i].type == type)
			{
				return mDictHomeLandObjList[i];
			}
		}
		return null;
	}

	public override bool OnLeaveWorld()
	{
		base.OnLeaveWorld();
		for (int i = 0; i < mDictHomeLandObjList.Count; i++)
		{
			if (mDictHomeLandObjList[i] != null)
			{
				mDictHomeLandObjList[i].Release();
			}
		}
		mDictHomeLandObjList.Clear();
		return true;
	}

	public void RemoveObj(uint homeDateID, UEHomeLandObjType type)
	{
		for (int i = 0; i < mDictHomeLandObjList.Count; i++)
		{
			if (mDictHomeLandObjList[i] != null && mDictHomeLandObjList[i].homeDateID == homeDateID && mDictHomeLandObjList[i].type == type)
			{
				mDictHomeLandObjList[i].Release();
				mDictHomeLandObjList.RemoveAt(i);
			}
		}
	}

	public UEHomeLandObj CreateHomeLandObj(HomeObjNormalInfo objInfo)
	{
		UEHomeLandObj uEHomeLandObj = null;
		switch (objInfo.type)
		{
		case UEHomeLandObjType.BillBoard:
			uEHomeLandObj = new UEHomeLandBillBoard(this);
			break;
		case UEHomeLandObjType.Teleport:
			uEHomeLandObj = new UEHomeLandTeleport(this);
			break;
		default:
			UELogMan.LogError("Wrong HomeLandObj type: " + objInfo.type);
			break;
		case UEHomeLandObjType.Just_For_Pathfinding:
			break;
		}
		if (uEHomeLandObj == null)
		{
			return null;
		}
		uEHomeLandObj.SetParent(base.ManObj.transform);
		uEHomeLandObj.BornStamp = base.masterWorld.GetBornStamp();
		uEHomeLandObj.SetPos(objInfo.pos);
		uEHomeLandObj.SetRotation(objInfo.dir);
		uEHomeLandObj.SetModelPath(objInfo.modelPath);
		if (!uEHomeLandObj.Init(objInfo.homeDateID, objInfo.type))
		{
			UELogMan.LogError("UEHomeLandObjMan::CreateHomeLandObj Error!");
			return null;
		}
		return uEHomeLandObj;
	}

	public override void Tick(uint deltime)
	{
		if (!UEGlobal.isInHomeLand())
		{
			return;
		}
		base.Tick(deltime);
		UEConfig config = UEGlobal.GetConfig();
		if (config == null)
		{
			return;
		}
		for (int i = 0; i < objBaseInfoList.Count; i++)
		{
			if (objBaseInfoList[i] == null)
			{
				continue;
			}
			if (CalculateDist(objBaseInfoList[i].pos) < config.SysSet.HomeLandObjViewRadius)
			{
				UEHomeLandObj homeLandObj = GetHomeLandObj(objBaseInfoList[i].homeDateID, objBaseInfoList[i].type);
				if (homeLandObj == null)
				{
					UEHomeLandObj uEHomeLandObj = CreateHomeLandObj(objBaseInfoList[i]);
					if (uEHomeLandObj != null)
					{
						mDictHomeLandObjList.Add(uEHomeLandObj);
					}
				}
			}
			else
			{
				RemoveObj(objBaseInfoList[i].homeDateID, objBaseInfoList[i].type);
			}
		}
		for (int j = 0; j < mDictHomeLandObjList.Count; j++)
		{
			if (mDictHomeLandObjList[j] != null)
			{
				mDictHomeLandObjList[j].Tick(deltime);
			}
		}
	}

	protected float CalculateDist(Vector3 vec)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			return UEMathUtil.MagnitudeH(vec - hostPlayer.GetPos());
		}
		return 0f;
	}
}
