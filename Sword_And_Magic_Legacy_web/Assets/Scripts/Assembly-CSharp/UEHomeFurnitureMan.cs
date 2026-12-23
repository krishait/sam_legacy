using System.Collections.Generic;
using System.Linq;
using UEEngine;
using UnityEngine;

public class UEHomeFurnitureMan : UEManager
{
	public class SingleFixedDic
	{
		public int cacheFurnitureId;

		public int curentShowId;

		public FurnitureInitInfo lastUseAndHaveBuyInfo;
	}

	private Dictionary<int, UEHomeFurnitureObjBase> mBuyHomeFurnitureDic = new Dictionary<int, UEHomeFurnitureObjBase>();

	private Dictionary<int, UEHomeFurnitureObjBase> mPreviewHomeFurnitureDic = new Dictionary<int, UEHomeFurnitureObjBase>();

	private Dictionary<UEHomeFurnitureType, SingleFixedDic> mSingleFixedFurnitureDic = new Dictionary<UEHomeFurnitureType, SingleFixedDic>();

	private List<int> DelayDeleteList = new List<int>();

	private List<int> DelayPutIndexList = new List<int>();

	public const int PRIVIEW_INIT_NUM = 10000;

	private int PreviewHomeFurnitureIndex = 10000;

	public UEHomeFurnitureMan(UEWorld world)
		: base(world)
	{
		base.idManger = 6;
		base.ManObj = UEMonoTools.NewGameObject("HomeFurniture");
		Object.DontDestroyOnLoad(base.ManObj);
	}

	public int GetmPreviewHomeFurnitureDicNum()
	{
		return mPreviewHomeFurnitureDic.Count;
	}

	public override bool OnLeaveWorld()
	{
		base.OnLeaveWorld();
		if (!UEGlobal.isInHomeHouseInstance())
		{
			return false;
		}
		ReleasePreviewHomeFurniture(true);
		ReleaseBuyHomeFurniture();
		DelayPutIndexList.Clear();
		if (UEGlobal.GetCamCtrlMan() != null)
		{
			UEGlobal.GetCamCtrlMan().SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.GAME, true);
			UEGlobal.GetCamCtrlMan().GetGameCamCtrl().Reset();
		}
		return true;
	}

	public override bool RayTrace(UERayTrace pTraceInfo)
	{
		if (!UEGlobal.isInHomeHouseInstance())
		{
			return false;
		}
		bool result = false;
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mBuyHomeFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEHomeFurnitureObjBase value = enumerator.Current.Value;
			if (value.CanSelect() && value.RayTrace(pTraceInfo))
			{
				result = true;
			}
		}
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator2 = mPreviewHomeFurnitureDic.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			UEHomeFurnitureObjBase value2 = enumerator2.Current.Value;
			if (value2.CanSelect() && value2.RayTrace(pTraceInfo))
			{
				result = true;
			}
		}
		return result;
	}

	public override bool BrushTrace(BrushTraceInfo pTraceInfo)
	{
		if (!UEGlobal.isInHomeHouseInstance())
		{
			return false;
		}
		bool result = false;
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mBuyHomeFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEHomeFurnitureObjBase value = enumerator.Current.Value;
			if (value.BrushTrace(pTraceInfo))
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
		if (UECollision.RayTrace(ray.origin, ray.direction, 2000f, out traceRt, 3u))
		{
			long objectID = traceRt.objectID;
			uint hitEntity = traceRt.hitEntity;
			if (hitEntity == 7)
			{
				ClickFurniture((int)objectID);
			}
		}
	}

	public void ClickFurniture(int mid)
	{
		UEHomeFurnitureObjBase furnitureObj = GetFurnitureObj(mid);
		if (furnitureObj != null)
		{
			furnitureObj.OnClick();
		}
	}

	public bool IsBaseFurnitureEntityInit()
	{
		if (mBuyHomeFurnitureDic != null && mBuyHomeFurnitureDic.Count > 0)
		{
			bool flag = false;
			Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mBuyHomeFurnitureDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEHomeFurnitureObjBase value = enumerator.Current.Value;
				if ((value == null || !value.isModelLoadErr) && (value.type == UEHomeFurnitureType.CEILING || value.type == UEHomeFurnitureType.DOOR || value.type == UEHomeFurnitureType.DROPLIGHT || value.type == UEHomeFurnitureType.FIREPLACE || value.type == UEHomeFurnitureType.FLOOR || value.type == UEHomeFurnitureType.WALL || value.type == UEHomeFurnitureType.WINDOW) && (value.GetActiveEntity() == null || value.GetActiveEntity().transform == null))
				{
					flag = true;
				}
			}
			return !flag;
		}
		return false;
	}

	public bool IsAllFurnitureEntityInit()
	{
		if (mBuyHomeFurnitureDic != null && mBuyHomeFurnitureDic.Count > 0)
		{
			Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mBuyHomeFurnitureDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEHomeFurnitureObjBase value = enumerator.Current.Value;
				if (value != null && !value.isModelLoadErr && (value.GetActiveEntity() == null || value.GetActiveEntity().transform == null))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public UEHomeFurnitureObjBase GetFurnitureObj(int index)
	{
		UEHomeFurnitureObjBase haveBuyFurniture = GetHaveBuyFurniture(index);
		if (haveBuyFurniture != null)
		{
			return haveBuyFurniture;
		}
		haveBuyFurniture = GetPreviewFurniture(index);
		if (haveBuyFurniture != null)
		{
			return haveBuyFurniture;
		}
		return null;
	}

	private UEHomeFurnitureObjBase GetHaveBuyFurniture(int index)
	{
		UEHomeFurnitureObjBase value;
		if (mBuyHomeFurnitureDic != null && mBuyHomeFurnitureDic.TryGetValue(index, out value))
		{
			return value;
		}
		return null;
	}

	private UEHomeFurnitureObjBase GetPreviewFurniture(int index)
	{
		UEHomeFurnitureObjBase value;
		if (mPreviewHomeFurnitureDic != null && mPreviewHomeFurnitureDic.TryGetValue(index, out value))
		{
			return value;
		}
		return null;
	}

	public void DeleteFurnitureByIndex(int index)
	{
		UEHomeFurnitureObjBase value;
		if (mBuyHomeFurnitureDic != null && mBuyHomeFurnitureDic.TryGetValue(index, out value))
		{
			value.Release();
			mBuyHomeFurnitureDic.Remove(index);
		}
		UEHomeFurnitureObjBase value2;
		if (mPreviewHomeFurnitureDic != null && mPreviewHomeFurnitureDic.TryGetValue(index, out value2))
		{
			value2.Release();
			mPreviewHomeFurnitureDic.Remove(index);
		}
	}

	public void SetFurniturePos(FurnitureInitInfo info)
	{
		UEHomeFurnitureObjBase value;
		if (mBuyHomeFurnitureDic != null && mBuyHomeFurnitureDic.TryGetValue(info.mid, out value))
		{
			UEHomeFurnitureNormal uEHomeFurnitureNormal = value as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null)
			{
				uEHomeFurnitureNormal.isSelected = false;
				uEHomeFurnitureNormal.PutFurniture(false);
				uEHomeFurnitureNormal.SetCellXZ(info.cellX, info.cellZ);
				uEHomeFurnitureNormal.PutFurniture(true);
			}
		}
	}

	public bool isSingleFixedFurniture(uint Tid)
	{
		DATA_TYPE dt;
		FURNITURE_CONFIG fURNITURE_CONFIG = UEGlobal.GetDataMan().GetData(Tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
		if (fURNITURE_CONFIG != null)
		{
			UEHomeFurnitureType furniture_type = (UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type;
			if (GetLogicType(furniture_type) == FurnitureLogicType.SingleFixed)
			{
				return true;
			}
		}
		return false;
	}

	public bool isCurrentUsingSingleFixed(uint Tid)
	{
		DATA_TYPE dt;
		FURNITURE_CONFIG fURNITURE_CONFIG = UEGlobal.GetDataMan().GetData(Tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
		if (fURNITURE_CONFIG != null)
		{
			UEHomeFurnitureType furniture_type = (UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type;
			if (GetLogicType(furniture_type) == FurnitureLogicType.SingleFixed && mSingleFixedFurnitureDic != null && mSingleFixedFurnitureDic.ContainsKey(furniture_type) && mSingleFixedFurnitureDic[furniture_type] != null)
			{
				UEHomeFurnitureSingleFixed uEHomeFurnitureSingleFixed = GetFurnitureObj(mSingleFixedFurnitureDic[furniture_type].curentShowId) as UEHomeFurnitureSingleFixed;
				if (uEHomeFurnitureSingleFixed != null && uEHomeFurnitureSingleFixed.TID == Tid)
				{
					return true;
				}
				UEHomeFurnitureSingleFixed uEHomeFurnitureSingleFixed2 = GetFurnitureObj(mSingleFixedFurnitureDic[furniture_type].cacheFurnitureId) as UEHomeFurnitureSingleFixed;
				if (uEHomeFurnitureSingleFixed2 != null && uEHomeFurnitureSingleFixed2.TID == Tid)
				{
					return true;
				}
			}
		}
		return false;
	}

	public int AddPreviewFurniture(FurnitureInitInfo info)
	{
		if (UEGlobal.GetHomeCellMan() == null || info == null)
		{
			return 0;
		}
		info.mid = CreateTemFurnitureIndex();
		UEHomeFurnitureObjBase uEHomeFurnitureObjBase = CreateFurnitureObj(info);
		if (uEHomeFurnitureObjBase != null)
		{
			uEHomeFurnitureObjBase.isBuy = false;
			mPreviewHomeFurnitureDic.Add(info.mid, uEHomeFurnitureObjBase);
			UEGlobal.GetHomeCellMan().DeleteFuriniture(UEGlobal.GetHomeCellMan().NeedDeleteFurnitureId);
			UEGlobal.GetHomeCellMan().NeedDeleteFurnitureId = -1;
			UEHomeFurnitureNormal uEHomeFurnitureNormal = GetFurnitureObj(UEGlobal.GetHomeCellMan().PullbackFurniture) as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null && !uEHomeFurnitureNormal.isLegal())
			{
				UEGlobal.GetHomeCellMan().DeleteFuriniture(UEGlobal.GetHomeCellMan().PullbackFurniture);
			}
			UEGlobal.GetHomeCellMan().PullbackFurniture = -1;
			UEHomeFurnitureSingleFixed uEHomeFurnitureSingleFixed = uEHomeFurnitureObjBase as UEHomeFurnitureSingleFixed;
			if (uEHomeFurnitureSingleFixed != null)
			{
				ChangeSingleFixedFurniture(uEHomeFurnitureSingleFixed);
			}
		}
		return info.mid;
	}

	public void AddBuyFurniture(FurnitureInitInfo info, bool DeleteIllegal = false)
	{
		if (UEGlobal.GetHomeCellMan() == null || UEGlobal.GetHomelandMan() == null)
		{
			return;
		}
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return;
		}
		DATA_TYPE dt;
		FURNITURE_CONFIG fURNITURE_CONFIG = dataMan.GetData(info.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
		if (fURNITURE_CONFIG == null)
		{
			return;
		}
		UEHomeFurnitureType furniture_type = (UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type;
		if (GetLogicType(furniture_type) == FurnitureLogicType.SingleFixed && mSingleFixedFurnitureDic != null && mSingleFixedFurnitureDic.ContainsKey(furniture_type) && mSingleFixedFurnitureDic[furniture_type] != null && mSingleFixedFurnitureDic[furniture_type].curentShowId == info.mid)
		{
			int cacheFurnitureId = mSingleFixedFurnitureDic[furniture_type].cacheFurnitureId;
			if (cacheFurnitureId != info.mid)
			{
				DeleteFurnitureByIndex(cacheFurnitureId);
				mSingleFixedFurnitureDic[furniture_type].cacheFurnitureId = -1;
			}
			return;
		}
		UEHomeFurnitureObjBase uEHomeFurnitureObjBase = CreateFurnitureObj(info);
		if (uEHomeFurnitureObjBase == null)
		{
			return;
		}
		uEHomeFurnitureObjBase.isBuy = true;
		if (mBuyHomeFurnitureDic.ContainsKey(info.mid))
		{
			mBuyHomeFurnitureDic[info.mid].Release();
			mBuyHomeFurnitureDic[info.mid] = uEHomeFurnitureObjBase;
		}
		else
		{
			mBuyHomeFurnitureDic.Add(info.mid, uEHomeFurnitureObjBase);
		}
		UEGlobal.GetHomeCellMan().DeleteFuriniture(UEGlobal.GetHomeCellMan().NeedDeleteFurnitureId);
		UEGlobal.GetHomeCellMan().NeedDeleteFurnitureId = -1;
		UEHomeFurnitureNormal uEHomeFurnitureNormal = GetFurnitureObj(UEGlobal.GetHomeCellMan().PullbackFurniture) as UEHomeFurnitureNormal;
		if (uEHomeFurnitureNormal != null && !uEHomeFurnitureNormal.isLegal())
		{
			UEGlobal.GetHomeCellMan().DeleteFuriniture(UEGlobal.GetHomeCellMan().PullbackFurniture);
		}
		UEGlobal.GetHomeCellMan().PullbackFurniture = -1;
		UEHomeFurnitureNormal uEHomeFurnitureNormal2 = uEHomeFurnitureObjBase as UEHomeFurnitureNormal;
		if (uEHomeFurnitureNormal2 != null)
		{
			bool flag = false;
			if (DeleteIllegal && !uEHomeFurnitureNormal2.isLegal())
			{
				flag = true;
			}
			if (flag)
			{
				UEC2SCmd.PutFurniture(uEHomeFurnitureObjBase.MID, 0, 0, 0, false, (int)uEHomeFurnitureObjBase.TID);
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_DECORATION_PUT_ERR_POISITION"), fURNITURE_CONFIG.name));
			}
			else
			{
				uEHomeFurnitureNormal2.PutFurniture(true);
				if (uEHomeFurnitureNormal2.IsDelayPut() && UEGlobal.GetFurnitureMan() != null)
				{
					UEGlobal.GetFurnitureMan().AddInDelayPutIndexList(uEHomeFurnitureObjBase.MID);
				}
				if (uEHomeFurnitureNormal2.isDelayDelete() && UEGlobal.GetFurnitureMan() != null)
				{
					UEGlobal.GetFurnitureMan().AddInDelayDeleteList(uEHomeFurnitureObjBase.MID);
				}
			}
		}
		UEHomeFurnitureSingleFixed uEHomeFurnitureSingleFixed = uEHomeFurnitureObjBase as UEHomeFurnitureSingleFixed;
		if (uEHomeFurnitureSingleFixed != null)
		{
			ChangeSingleFixedFurniture(uEHomeFurnitureSingleFixed);
		}
	}

	public UEHomeFurnitureSingleFixed GetSingleFixedFurnitureByType(UEHomeFurnitureType type)
	{
		if (mSingleFixedFurnitureDic.ContainsKey(type) && mSingleFixedFurnitureDic[type] != null)
		{
			return GetFurnitureObj(mSingleFixedFurnitureDic[type].curentShowId) as UEHomeFurnitureSingleFixed;
		}
		return null;
	}

	public UEHomeFurnitureSingleFixed ResetSingleFixedFurniture(UEHomeFurnitureType type)
	{
		if (mSingleFixedFurnitureDic.ContainsKey(type))
		{
			AddBuyFurniture(mSingleFixedFurnitureDic[type].lastUseAndHaveBuyInfo);
		}
		return null;
	}

	private void ChangeSingleFixedFurniture(UEHomeFurnitureSingleFixed Obj)
	{
		if (Obj != null)
		{
			SingleFixedDic value;
			if (!mSingleFixedFurnitureDic.TryGetValue(Obj.type, out value))
			{
				value = new SingleFixedDic();
				value.cacheFurnitureId = -1;
				value.curentShowId = -1;
				value.lastUseAndHaveBuyInfo = null;
				mSingleFixedFurnitureDic.Add(Obj.type, value);
			}
			int cacheFurnitureId = mSingleFixedFurnitureDic[Obj.type].cacheFurnitureId;
			if (cacheFurnitureId != Obj.MID)
			{
				DeleteFurnitureByIndex(cacheFurnitureId);
				mSingleFixedFurnitureDic[Obj.type].cacheFurnitureId = Obj.MID;
			}
		}
	}

	private void ChangeFurnitureInTick()
	{
		Dictionary<UEHomeFurnitureType, SingleFixedDic>.Enumerator enumerator = mSingleFixedFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			int cacheFurnitureId = enumerator.Current.Value.cacheFurnitureId;
			UEHomeFurnitureSingleFixed uEHomeFurnitureSingleFixed = GetFurnitureObj(cacheFurnitureId) as UEHomeFurnitureSingleFixed;
			if (uEHomeFurnitureSingleFixed != null && uEHomeFurnitureSingleFixed.mModelInited && uEHomeFurnitureSingleFixed.GetActiveEntity() != null && uEHomeFurnitureSingleFixed.mModelLoadAll && mSingleFixedFurnitureDic != null && mSingleFixedFurnitureDic[uEHomeFurnitureSingleFixed.type] != null)
			{
				if (uEHomeFurnitureSingleFixed.isBuy)
				{
					mSingleFixedFurnitureDic[uEHomeFurnitureSingleFixed.type].lastUseAndHaveBuyInfo = uEHomeFurnitureSingleFixed.GetFurnitureInitInfo();
				}
				int curentShowId = mSingleFixedFurnitureDic[uEHomeFurnitureSingleFixed.type].curentShowId;
				if (cacheFurnitureId != curentShowId)
				{
					DeleteFurnitureByIndex(curentShowId);
				}
				mSingleFixedFurnitureDic[uEHomeFurnitureSingleFixed.type].cacheFurnitureId = -1;
				mSingleFixedFurnitureDic[uEHomeFurnitureSingleFixed.type].curentShowId = uEHomeFurnitureSingleFixed.MID;
			}
		}
	}

	public void ReleasePreviewHomeFurniture(bool leaveWorld = false)
	{
		List<int> list = new List<int>();
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mPreviewHomeFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			bool flag = false;
			UEHomeFurnitureType type = UEHomeFurnitureType.ERROR;
			if (!leaveWorld)
			{
				UEHomeFurnitureSingleFixed uEHomeFurnitureSingleFixed = enumerator.Current.Value as UEHomeFurnitureSingleFixed;
				if (uEHomeFurnitureSingleFixed != null)
				{
					flag = true;
					type = uEHomeFurnitureSingleFixed.type;
				}
			}
			if (flag)
			{
				ResetSingleFixedFurniture(type);
				continue;
			}
			enumerator.Current.Value.Release();
			list.Add(enumerator.Current.Value.MID);
		}
		for (int i = 0; i < list.Count; i++)
		{
			mPreviewHomeFurnitureDic.Remove(list[i]);
		}
	}

	public void ReleaseBuyHomeFurniture()
	{
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mBuyHomeFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Value.Release();
		}
		mBuyHomeFurnitureDic.Clear();
	}

	private int CreateTemFurnitureIndex()
	{
		return PreviewHomeFurnitureIndex++;
	}

	public UEHomeFurnitureObjBase CreateFurnitureObj(FurnitureInitInfo info)
	{
		UEHomeFurnitureObjBase uEHomeFurnitureObjBase = null;
		if (UEGlobal.GetDataMan() != null && info != null)
		{
			DATA_TYPE dt;
			FURNITURE_CONFIG fURNITURE_CONFIG = UEGlobal.GetDataMan().GetData(info.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
			if (fURNITURE_CONFIG != null)
			{
				UEHomeFurnitureType furniture_type = (UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type;
				switch (GetLogicType(furniture_type))
				{
				case FurnitureLogicType.Normal:
					uEHomeFurnitureObjBase = new UEHomeFurnitureNormal(this);
					break;
				case FurnitureLogicType.SingleFixed:
					uEHomeFurnitureObjBase = new UEHomeFurnitureSingleFixed(this);
					break;
				default:
					UELogMan.LogError("Wrong UEHomeFurnitureObj type: " + (UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type);
					break;
				}
				if (uEHomeFurnitureObjBase == null)
				{
					return null;
				}
				uEHomeFurnitureObjBase.SetParent(base.ManObj.transform);
				uEHomeFurnitureObjBase.BornStamp = base.masterWorld.GetBornStamp();
				if (!uEHomeFurnitureObjBase.Init(info))
				{
					UELogMan.LogError("UEHomeFurnitureMan::CreateFurnitureObj Error!");
					return null;
				}
			}
		}
		return uEHomeFurnitureObjBase;
	}

	public override void Tick(uint deltime)
	{
		if (!UEGlobal.isInHomeHouseInstance())
		{
			return;
		}
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mBuyHomeFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				enumerator.Current.Value.Tick(deltime);
			}
		}
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator2 = mPreviewHomeFurnitureDic.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			if (enumerator2.Current.Value != null)
			{
				enumerator2.Current.Value.Tick(deltime);
			}
		}
		ChangeFurnitureInTick();
		base.Tick(deltime);
	}

	public static FurnitureLogicType GetLogicType(UEHomeFurnitureType type)
	{
		switch (type)
		{
		case UEHomeFurnitureType.NORMAL:
		case UEHomeFurnitureType.MURAL:
		case UEHomeFurnitureType.CARPET:
			return FurnitureLogicType.Normal;
		case UEHomeFurnitureType.DROPLIGHT:
		case UEHomeFurnitureType.FIREPLACE:
		case UEHomeFurnitureType.WALL:
		case UEHomeFurnitureType.CEILING:
		case UEHomeFurnitureType.FLOOR:
		case UEHomeFurnitureType.WINDOW:
		case UEHomeFurnitureType.DOOR:
			return FurnitureLogicType.SingleFixed;
		default:
			return FurnitureLogicType.Error;
		}
	}

	public List<UEGSC2SBuyFurniture.BuyInfo> GetBuyAllCmdInfo(out List<int> preivewLst)
	{
		preivewLst = new List<int>();
		List<UEGSC2SBuyFurniture.BuyInfo> list = new List<UEGSC2SBuyFurniture.BuyInfo>();
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mPreviewHomeFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEHomeFurnitureObjBase value = enumerator.Current.Value;
			if (value == null)
			{
				continue;
			}
			FURNITURE_CONFIG mFurnitureConfig = value.mFurnitureConfig;
			if (mFurnitureConfig == null || (mFurnitureConfig.buy_type != 0 && mFurnitureConfig.buy_type != 1 && mFurnitureConfig.buy_type != 2))
			{
				continue;
			}
			UEGSC2SBuyFurniture.BuyInfo buyInfo = new UEGSC2SBuyFurniture.BuyInfo();
			buyInfo.statu = 1;
			buyInfo.tid = (int)value.TID;
			UEHomeFurnitureNormal uEHomeFurnitureNormal = value as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null)
			{
				if (uEHomeFurnitureNormal.CanOneKeyBuy())
				{
					buyInfo.cellX = uEHomeFurnitureNormal.CellX;
					buyInfo.cellZ = uEHomeFurnitureNormal.CellZ;
					buyInfo.dir = (int)uEHomeFurnitureNormal.dirType;
					buyInfo.previewId = uEHomeFurnitureNormal.MID;
					preivewLst.Add(uEHomeFurnitureNormal.MID);
					list.Add(buyInfo);
				}
			}
			else
			{
				list.Add(buyInfo);
			}
		}
		return list;
	}

	public List<int> GetPreviewHomeFurnitureList()
	{
		if (mPreviewHomeFurnitureDic != null && mPreviewHomeFurnitureDic.Keys != null)
		{
			return mPreviewHomeFurnitureDic.Keys.ToList();
		}
		return null;
	}

	public void DelayFurniturePutOutByList(List<int> DelayList)
	{
		for (int i = 0; i < DelayList.Count; i++)
		{
			UEHomeFurnitureNormal uEHomeFurnitureNormal = GetFurnitureObj(DelayList[i]) as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null)
			{
				uEHomeFurnitureNormal.PutFurniture(false);
			}
		}
	}

	public void DelayFurniturePutInByList(List<int> DelayList)
	{
		List<UEGSC2SPutFurniture.PutFurniture> list = new List<UEGSC2SPutFurniture.PutFurniture>();
		for (int i = 0; i < DelayList.Count; i++)
		{
			UEHomeFurnitureNormal uEHomeFurnitureNormal = GetFurnitureObj(DelayList[i]) as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null)
			{
				if (uEHomeFurnitureNormal.isBuy)
				{
					UEGSC2SPutFurniture.PutFurniture putFurniture = new UEGSC2SPutFurniture.PutFurniture();
					putFurniture.index = uEHomeFurnitureNormal.MID;
					putFurniture.dir = (int)uEHomeFurnitureNormal.dirType;
					putFurniture.cellX = uEHomeFurnitureNormal.CellX;
					putFurniture.cellZ = uEHomeFurnitureNormal.CellZ;
					putFurniture.statu = 1;
					putFurniture.tid = (int)uEHomeFurnitureNormal.TID;
					list.Add(putFurniture);
				}
				else
				{
					uEHomeFurnitureNormal.PutFurniture(true);
				}
			}
		}
		UEC2SCmd.PutFurnitureLst(list);
	}

	public void AddInDelayPutIndexList(int id)
	{
		DelayPutIndexList.Add(id);
	}

	public void DelayFurniturePutOut()
	{
		for (int i = 0; i < DelayPutIndexList.Count; i++)
		{
			UEHomeFurnitureNormal uEHomeFurnitureNormal = GetFurnitureObj(DelayPutIndexList[i]) as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null)
			{
				uEHomeFurnitureNormal.PutFurniture(false);
			}
		}
	}

	public void DelayFurniturePutIn()
	{
		List<UEGSC2SPutFurniture.PutFurniture> list = new List<UEGSC2SPutFurniture.PutFurniture>();
		for (int i = 0; i < DelayPutIndexList.Count; i++)
		{
			UEHomeFurnitureNormal uEHomeFurnitureNormal = GetFurnitureObj(DelayPutIndexList[i]) as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null)
			{
				if (uEHomeFurnitureNormal.isBuy)
				{
					UEGSC2SPutFurniture.PutFurniture putFurniture = new UEGSC2SPutFurniture.PutFurniture();
					putFurniture.index = uEHomeFurnitureNormal.MID;
					putFurniture.dir = (int)uEHomeFurnitureNormal.dirType;
					putFurniture.cellX = uEHomeFurnitureNormal.CellX;
					putFurniture.cellZ = uEHomeFurnitureNormal.CellZ;
					putFurniture.statu = 1;
					putFurniture.tid = (int)uEHomeFurnitureNormal.TID;
					list.Add(putFurniture);
				}
				else
				{
					uEHomeFurnitureNormal.PutFurniture(true);
				}
			}
		}
		UEC2SCmd.PutFurnitureLst(list);
		DelayPutIndexList.Clear();
	}

	public void AddInDelayDeleteList(int id)
	{
		DelayDeleteList.Add(id);
	}

	public void RemoveInDelayDeleteList(int id)
	{
		DelayDeleteList.Remove(id);
	}

	public void DeleteDelayFurniture()
	{
		List<UEGSC2SPutFurniture.PutFurniture> list = new List<UEGSC2SPutFurniture.PutFurniture>();
		for (int i = 0; i < DelayDeleteList.Count; i++)
		{
			UEHomeFurnitureNormal uEHomeFurnitureNormal = GetFurnitureObj(DelayDeleteList[i]) as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null && uEHomeFurnitureNormal.isBuy)
			{
				DeleteFurnitureByIndex(DelayDeleteList[i]);
				UEGSC2SPutFurniture.PutFurniture putFurniture = new UEGSC2SPutFurniture.PutFurniture();
				putFurniture.index = uEHomeFurnitureNormal.MID;
				putFurniture.dir = (int)uEHomeFurnitureNormal.dirType;
				putFurniture.cellX = uEHomeFurnitureNormal.CellX;
				putFurniture.cellZ = uEHomeFurnitureNormal.CellZ;
				putFurniture.statu = 0;
				putFurniture.tid = (int)uEHomeFurnitureNormal.TID;
				list.Add(putFurniture);
			}
		}
		UEC2SCmd.PutFurnitureLst(list);
		DelayDeleteList.Clear();
	}

	public List<uint> GetHaveBuyFurnitureTid()
	{
		List<uint> list = new List<uint>();
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mBuyHomeFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null && enumerator.Current.Value.mFurnitureConfig != null)
			{
				list.Add(enumerator.Current.Value.TID);
			}
		}
		return list;
	}

	public void DebugRender(bool bdebug)
	{
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mBuyHomeFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				enumerator.Current.Value.DebugRender(bdebug);
			}
		}
		enumerator = mPreviewHomeFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				enumerator.Current.Value.DebugRender(bdebug);
			}
		}
	}

	public void ResetIllLegalFurniture()
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan == null)
		{
			return;
		}
		Dictionary<int, UEHomeFurnitureObjBase>.Enumerator enumerator = mBuyHomeFurnitureDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				UEHomeFurnitureNormal uEHomeFurnitureNormal = enumerator.Current.Value as UEHomeFurnitureNormal;
				if (uEHomeFurnitureNormal != null && !uEHomeFurnitureNormal.isLegal())
				{
					UEGlobal.GetFurnitureMan().DeleteFurnitureByIndex(uEHomeFurnitureNormal.MID);
					UEC2SCmd.PutFurniture(uEHomeFurnitureNormal.MID, 0, 0, 0, false, (int)uEHomeFurnitureNormal.TID);
				}
			}
		}
	}
}
