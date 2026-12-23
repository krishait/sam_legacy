using System;
using System.Collections.Generic;
using System.IO;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class UEWorld
{
	private UEGameRun mGameRun;

	private WorldType mWorldType;

	private uint mBornStamp;

	private UEScene mScene;

	private UECounter mCntRegionQuickCheck;

	private UECounter mCntRegionSlowCheck;

	private List<UEScnDataRegion> mCurInRegions = new List<UEScnDataRegion>();

	private List<UEScnDataRegion> mNewInRegions = new List<UEScnDataRegion>();

	private List<UEScnDataRegion> mTmpEnterRegions = new List<UEScnDataRegion>();

	private List<UEScnDataRegion> mTmpLeaveRegions = new List<UEScnDataRegion>();

	public LineRenderer lineRender;

	private UEWorldEvent mWorldEventHandler;

	private int _IsDebug;

	private float mLoadTime;

	public Dictionary<int, int> sceneVarInfo = new Dictionary<int, int>();

	protected UEManager[] mLstManagers;

	public int InstanceID { get; set; }

	public InstanceInfo InstInfo { get; private set; }

	public bool WorldLoaded { get; private set; }

	public UEDebugRender DebugRect { get; set; }

	public UEWorld(WorldType worldType, UEGameRun gameRun)
	{
		mWorldType = worldType;
		mGameRun = gameRun;
		mLstManagers = new UEManager[8];
		mCntRegionQuickCheck = new UECounter();
		mCntRegionQuickCheck.period = 1000u;
		mCntRegionQuickCheck.Reset();
		mCntRegionSlowCheck = new UECounter();
		mCntRegionSlowCheck.period = 3000u;
		mCntRegionSlowCheck.Reset();
		mCurInRegions.Clear();
		mNewInRegions.Clear();
		mWorldEventHandler = new UEWorldEvent(this);
		InstanceID = -1;
		WorldLoaded = false;
	}

	public uint GetBornStamp()
	{
		return mBornStamp++;
	}

	public UECollideHMap GetCollideHMap()
	{
		if (mScene == null)
		{
			return null;
		}
		return mScene.Terrain.CollideHMap;
	}

	public bool Init(int instid)
	{
		InstanceID = instid;
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		InstInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(InstanceID));
		if (InstInfo == null)
		{
			return false;
		}
		UEEngineRoot.Scene.OnEnterScene = AfterLoad;
		CreateManagers();
		return true;
	}

	public bool LoadWorld(bool resetdata)
	{
		if (WorldLoaded)
		{
			UELogMan.LogError("scene couldn't be loaded twice!");
			return false;
		}
		if (InstInfo == null)
		{
			return false;
		}
		mLoadTime = Time.realtimeSinceStartup;
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("begin LoadWorld: " + InstInfo.Path + " time: " + Time.realtimeSinceStartup);
		}
		mScene = UEEngineRoot.Scene;
		if (UEGlobal.GetGame() != null)
		{
			UEGlobal.GetGame().LocalInfo.SetCalocPingState(false);
		}
		ScnLoadParam param = new ScnLoadParam(InstInfo.Path);
		param.DataSet = InstInfo.DataSet;
		param.SkipGC = UEGlobal.GetGame().LoadType == UEGame.LOADING_TYPE.FIRST_LOGIN;
		if (resetdata)
		{
			mScene.LoadScnDataAndCache(param);
		}
		else
		{
			mScene.LoadScene(param);
		}
		return true;
	}

	public void Release(bool resetdata)
	{
		UEShadowManager.GetInstance().OnLeaveScene();
		UEChaorsWarMan.DestorylineRender();
		ShaderDef.ResetHomeShaderProperties();
		RegionEventOnLeave();
		ReleaseManagers();
		LeaveRegions(mCurInRegions);
		UEEngineRoot.Scene.OnEnterScene = null;
		bool skiprelease = UEGlobal.GetGame().LoadType == UEGame.LOADING_TYPE.START_GAME;
		if (resetdata)
		{
			if (UEMainFrame.GetResourceLoadLevel() == RESOURCE_LOADING_LEVEL.FASTEST)
			{
				skiprelease = true;
			}
			UEEngineRoot.Scene.UnLoadSceneSimple(skiprelease);
		}
		else
		{
			UEEngineRoot.Scene.UnLoadScene(skiprelease);
		}
		if (UEGlobal.GetHomelandMan() != null)
		{
			UEGlobal.GetHomelandMan().SetHomeActionAnimation(false);
		}
	}

	public void DebugTerrainColliderLine(float size)
	{
		if (mScene != null)
		{
			bool flag = false;
			if (UEDebugRender.IsDebug(_IsDebug, DEBUG_FLAG.HEIGHT_MAP))
			{
				_IsDebug &= -2;
				flag = false;
			}
			else
			{
				_IsDebug |= 1;
				flag = true;
			}
			if (mScene.Terrain != null)
			{
				UEScene.IsDebug = flag;
				mScene.Terrain.DebugParam.Size = size;
				mScene.Terrain.DebugColliderLine(flag, Vector3.zero);
			}
		}
	}

	public void DebugConvexCollision()
	{
		if (mScene == null)
		{
			return;
		}
		bool flag = false;
		if (UEDebugRender.IsDebug(_IsDebug, DEBUG_FLAG.CONVEX_DATA))
		{
			_IsDebug &= -3;
			flag = false;
		}
		else
		{
			_IsDebug |= 2;
			flag = true;
		}
		if (mScene.Terrain == null)
		{
			return;
		}
		Dictionary<uint, UETerrData> terrDataDict = mScene.GetTerrDataDict(TERRAINDATA_TYPE.CONVEX_HULL);
		if (terrDataDict != null)
		{
			Dictionary<uint, UETerrData>.Enumerator enumerator = terrDataDict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UECollide uECollide = enumerator.Current.Value as UECollide;
				if (uECollide != null)
				{
					uECollide.DebugRender(flag);
				}
			}
		}
		terrDataDict = mScene.GetTerrDataDict(TERRAINDATA_TYPE.DYN_CONVEX_DATA);
		if (terrDataDict != null)
		{
			Dictionary<uint, UETerrData>.Enumerator enumerator = terrDataDict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEDynCollideData uEDynCollideData = enumerator.Current.Value as UEDynCollideData;
				if (uEDynCollideData != null)
				{
					uEDynCollideData.DebugRender(flag);
				}
			}
		}
		mScene.CollisioinMan.DebugRender = flag;
		UEHomeFurnitureMan uEHomeFurnitureMan = GetManager(6) as UEHomeFurnitureMan;
		if (uEHomeFurnitureMan != null)
		{
			uEHomeFurnitureMan.DebugRender(flag);
		}
	}

	public void AfterLoad()
	{
		if (Platform.ShowLoadDebugLog)
		{
			UELogMan.LogMsg("after LoadWorld: " + InstInfo.Path + " cost time: " + (Time.realtimeSinceStartup - mLoadTime));
		}
		UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();
		if (curImageEffect != null)
		{
			curImageEffect.ResetAllEffect();
		}
		WorldLoaded = true;
		UEGlobal.GetGame().OnLoadingFinished();
		InitEnvironment();
		UEShadowManager.GetInstance().OnEnterScene(InstInfo.shadowRotationX, InstInfo.shadowRotationY, InstInfo.shadowEnable);
		DlgMainTask dialog = UEGlobal.GetUIMan().GetDialog<DlgMainTask>();
		if (dialog != null)
		{
			dialog.OnWorldChanged();
		}
		if (UEGlobal.GetGame() != null)
		{
			UEGlobal.GetGame().LocalInfo.SetCalocPingState(true);
		}
		if (UEGlobal.GetHomelandMan() != null)
		{
			UEGlobal.GetHomelandMan().SetHomeActionAnimation(true);
		}
	}

	public void ResetRegionCheckCnt()
	{
		if (mCntRegionQuickCheck != null)
		{
			mCntRegionQuickCheck.Reset(true);
		}
		ResetRegionSlowCheck(true);
	}

	public void ResetRegionSlowCheck(bool isFull)
	{
		if (mCntRegionSlowCheck != null)
		{
			mCntRegionSlowCheck.Reset(isFull);
		}
	}

	private void InitEnvironment()
	{
		if (InstInfo != null)
		{
			UEEngineRoot.SoundMan.PlayBackGroundSound(InstInfo.BackMusic, 0f, 0f);
		}
	}

	private void CreateManagers()
	{
		UEPlayerMan uEPlayerMan = new UEPlayerMan(this);
		mLstManagers[0] = uEPlayerMan;
		UENPCMan uENPCMan = new UENPCMan(this);
		mLstManagers[1] = uENPCMan;
		UESubObjMan uESubObjMan = new UESubObjMan(this);
		mLstManagers[3] = uESubObjMan;
		UEMatterMan uEMatterMan = new UEMatterMan(this);
		mLstManagers[2] = uEMatterMan;
		UEWeddingCarMan uEWeddingCarMan = new UEWeddingCarMan(this);
		mLstManagers[4] = uEWeddingCarMan;
		UEHomeLandObjMan uEHomeLandObjMan = new UEHomeLandObjMan(this);
		mLstManagers[5] = uEHomeLandObjMan;
		UEHomeFurnitureMan uEHomeFurnitureMan = new UEHomeFurnitureMan(this);
		mLstManagers[6] = uEHomeFurnitureMan;
		UEMaidObjMan uEMaidObjMan = new UEMaidObjMan(this);
		mLstManagers[7] = uEMaidObjMan;
	}

	private void ReleaseManagers()
	{
		for (int i = 0; i < 8; i++)
		{
			if (mLstManagers[i] != null)
			{
				mLstManagers[i].OnLeaveWorld();
				mLstManagers[i] = null;
			}
		}
	}

	public void ResetManagers()
	{
		for (int i = 0; i < 8; i++)
		{
			if (mLstManagers[i] != null)
			{
				mLstManagers[i].OnLeaveWorld();
			}
		}
		for (int j = 0; j < 8; j++)
		{
			if (mLstManagers[j] != null)
			{
				mLstManagers[j].OnEnterWorld(this);
			}
		}
	}

	public UEManager GetManager(int n)
	{
		return (n < 0 || n >= 8) ? null : mLstManagers[n];
	}

	public void ResetDynRegionInfo()
	{
		if (mScene != null)
		{
			mScene.ResetValidDynRegion();
		}
	}

	public void SetDynRegionValid(uint region, bool valid)
	{
		if (mScene != null)
		{
			mScene.SetDynRegionValid(region, valid);
		}
	}

	private bool CalcCurRegionDiff(List<UEScnDataRegion> enter, List<UEScnDataRegion> leave)
	{
		enter.Clear();
		leave.Clear();
		bool flag = false;
		Vector3 iNVALID_POS = UEGlobal.INVALID_POS;
		iNVALID_POS = ((UEGlobal.GetHostPlayer() == null) ? UEGlobal.GetCamera().MainPosition : UEGlobal.GetHostPlayer().GetPos());
		if (iNVALID_POS == UEGlobal.INVALID_POS)
		{
			mCurInRegions.Clear();
			return false;
		}
		if (mScene != null && mWorldEventHandler != null)
		{
			mScene.BuildPosInRegions(iNVALID_POS, mNewInRegions, mWorldEventHandler.CheckRegionEventReq);
		}
		if (mNewInRegions == null || mNewInRegions.Count == 0)
		{
			if (mCurInRegions.Count > 0)
			{
				leave.AddRange(mCurInRegions);
				flag = true;
			}
		}
		else if (mCurInRegions.Count == 0)
		{
			enter.AddRange(mNewInRegions);
			flag = true;
		}
		else
		{
			int i;
			for (i = 0; i < mCurInRegions.Count; i++)
			{
				if (mNewInRegions.Find((UEScnDataRegion rg) => rg.ID == mCurInRegions[i].ID) == null)
				{
					leave.Add(mCurInRegions[i]);
					flag = true;
				}
			}
			int i2;
			for (i2 = 0; i2 < mNewInRegions.Count; i2++)
			{
				if (mCurInRegions.Find((UEScnDataRegion rg) => rg.ID == mNewInRegions[i2].ID) == null)
				{
					enter.Add(mNewInRegions[i2]);
					flag = true;
				}
			}
		}
		if (flag)
		{
			mCurInRegions.Clear();
			if (mNewInRegions != null)
			{
				mCurInRegions.AddRange(mNewInRegions);
			}
		}
		return flag;
	}

	private void LeaveRegions(List<UEScnDataRegion> LeaveRegions)
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		for (int i = 0; i < LeaveRegions.Count; i++)
		{
			if (LeaveRegions[i] == null)
			{
				continue;
			}
			List<UEScnRegionEvent> lstLeaveRegionEvent = LeaveRegions[i].LstLeaveRegionEvent;
			uint iD = LeaveRegions[i].ID;
			if (lstLeaveRegionEvent != null)
			{
				for (int j = 0; j < lstLeaveRegionEvent.Count; j++)
				{
					mWorldEventHandler.ExcuteRegionEvent(lstLeaveRegionEvent[j], iD);
				}
			}
			if (taskMan != null && hostTaskMan != null)
			{
				List<uint> regionRequestTask = taskMan.GetRegionRequestTask(LeaveRegions[i].ID);
				if (regionRequestTask != null)
				{
					for (int k = 0; k < regionRequestTask.Count; k++)
					{
						DlgNewTaskNotify dialog = UEGlobal.GetUIMan().GetDialog<DlgNewTaskNotify>();
						if (dialog != null)
						{
							dialog.RemoveNewTask(regionRequestTask[k]);
						}
					}
				}
			}
			if (LeaveRegions[i].RegionPKType == REGION_PKTYPE.TRADE_UNIONS)
			{
				LEAGUE_ACTIVITY_CONFIG leagueActivityConfig = UEDataUtil.GetLeagueActivityConfig();
				if (leagueActivityConfig != null)
				{
					DlgNewTaskNotify dlgNewTaskNotify = UEGlobal.GetUIMan().OpenDialog<DlgNewTaskNotify>();
					if (dlgNewTaskNotify != null)
					{
						dlgNewTaskNotify.RemoveNewTask((uint)leagueActivityConfig.freewar_buff_task_id);
					}
				}
				if (UEGlobal.GetLeagueActivityMan() != null)
				{
					UEGlobal.GetLeagueActivityMan().OnLeaveLeagueRegion(UELeagueActivityMan.LeagueActivityType.War);
				}
			}
			else if (LeaveRegions[i].RegionPKType == REGION_PKTYPE.TRADE_DINNER && UEGlobal.GetLeagueActivityMan() != null)
			{
				UEGlobal.GetLeagueActivityMan().OnLeaveLeagueRegion(UELeagueActivityMan.LeagueActivityType.Dinner);
			}
		}
	}

	private void LeaveRegionsTaskCheck(List<UEScnDataRegion> LeaveRegions)
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		for (int i = 0; i < LeaveRegions.Count; i++)
		{
			if (LeaveRegions[i] == null || taskMan == null || hostTaskMan == null)
			{
				continue;
			}
			List<uint> regionRequestTask = taskMan.GetRegionRequestTask(LeaveRegions[i].ID);
			if (regionRequestTask == null)
			{
				continue;
			}
			for (int j = 0; j < regionRequestTask.Count; j++)
			{
				DlgNewTaskNotify dialog = UEGlobal.GetUIMan().GetDialog<DlgNewTaskNotify>();
				if (dialog != null)
				{
					dialog.RemoveNewTask(regionRequestTask[j]);
				}
			}
		}
	}

	private void EnterRegions(List<UEScnDataRegion> EnterRegions)
	{
		for (int i = 0; i < EnterRegions.Count; i++)
		{
			if (EnterRegions[i] == null)
			{
				continue;
			}
			List<UEScnRegionEvent> lstEnterRegionEvent = EnterRegions[i].LstEnterRegionEvent;
			uint iD = EnterRegions[i].ID;
			if (lstEnterRegionEvent != null)
			{
				for (int j = 0; j < lstEnterRegionEvent.Count; j++)
				{
					mWorldEventHandler.ExcuteRegionEvent(lstEnterRegionEvent[j], iD);
				}
			}
			if (EnterRegions[i].RegionPKType == REGION_PKTYPE.TRADE_UNIONS)
			{
				UEPlayerUtil.CheckCanReceiveLeagueWarTask();
				if (UEGlobal.GetLeagueActivityMan() != null)
				{
					UEGlobal.GetLeagueActivityMan().OnEnterLeagueRegion(UELeagueActivityMan.LeagueActivityType.War);
				}
			}
			else if (EnterRegions[i].RegionPKType == REGION_PKTYPE.TRADE_DINNER && UEGlobal.GetLeagueActivityMan() != null)
			{
				UEGlobal.GetLeagueActivityMan().OnEnterLeagueRegion(UELeagueActivityMan.LeagueActivityType.Dinner);
			}
		}
	}

	private void EnterRegionTaskCheck(List<UEScnDataRegion> EnterRegions)
	{
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		for (int i = 0; i < EnterRegions.Count; i++)
		{
			if (EnterRegions[i] == null || taskMan == null || hostTaskMan == null)
			{
				continue;
			}
			List<uint> regionRequestTask = taskMan.GetRegionRequestTask(EnterRegions[i].ID);
			if (regionRequestTask == null)
			{
				continue;
			}
			for (int j = 0; j < regionRequestTask.Count; j++)
			{
				if (hostTaskMan.CheckCanReceiveTaskMannually(regionRequestTask[j]))
				{
					DlgNewTaskNotify dlgNewTaskNotify = UEGlobal.GetUIMan().OpenDialog<DlgNewTaskNotify>();
					if (dlgNewTaskNotify != null)
					{
						dlgNewTaskNotify.AddNewTask(regionRequestTask[j]);
					}
				}
			}
		}
	}

	public void TickRegionInfo(uint deltime)
	{
		if (!UEWorldEvent.EventRecord.DataReady)
		{
			return;
		}
		if (mCntRegionSlowCheck.IncCounter(deltime))
		{
			mCntRegionSlowCheck.Reset();
			EnterRegionTaskCheck(mCurInRegions);
		}
		if (!mCntRegionQuickCheck.IncCounter(deltime))
		{
			return;
		}
		mCntRegionQuickCheck.Reset();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (CalcCurRegionDiff(mTmpEnterRegions, mTmpLeaveRegions))
		{
			LeaveRegions(mTmpLeaveRegions);
			LeaveRegionsTaskCheck(mTmpLeaveRegions);
			EnterRegions(mTmpEnterRegions);
			EnterRegionTaskCheck(mTmpEnterRegions);
		}
		if (taskMan == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		DlgNewTaskNotify dlgNewTaskNotify = UEGlobal.GetUIMan().GetDialog<DlgNewTaskNotify>();
		if (hostPlayer == null)
		{
			return;
		}
		Dictionary<UETaskDef.UETask.MapZone, uint>.Enumerator enumerator = taskMan._zoneRequestTaskData.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UETaskDef.UETask.MapZone key = enumerator.Current.Key;
			if (!key.isValidMap)
			{
				continue;
			}
			if (InstanceID == key.mapID)
			{
				if (UEMathUtil.SqrMagnitudeH(hostPlayer.GetPos() - key.pos.pos) > key.radius * key.radius)
				{
					if (dlgNewTaskNotify != null)
					{
						dlgNewTaskNotify.RemoveNewTask(enumerator.Current.Value);
					}
				}
				else if (hostTaskMan.CheckCanReceiveTaskMannually(enumerator.Current.Value))
				{
					if (dlgNewTaskNotify == null)
					{
						dlgNewTaskNotify = UEGlobal.GetUIMan().OpenDialog<DlgNewTaskNotify>();
					}
					if (dlgNewTaskNotify != null)
					{
						dlgNewTaskNotify.AddNewTask(enumerator.Current.Value);
					}
				}
			}
			else if (dlgNewTaskNotify != null)
			{
				dlgNewTaskNotify.RemoveNewTask(enumerator.Current.Value);
			}
		}
	}

	private void RegionEventOnLeave()
	{
		UEWorldEvent.EventRecord.ResetWorldOnceEventRecords();
	}

	public void Tick(uint deltime)
	{
		if (!WorldLoaded)
		{
			return;
		}
		TickRegionInfo(deltime);
		for (int i = 0; i < mLstManagers.Length; i++)
		{
			if (mLstManagers[i] != null)
			{
				mLstManagers[i].Tick(deltime);
			}
		}
		UEShadowManager.GetInstance().Tick((UEGlobal.GetHostPlayer() == null) ? UEGlobal.INVALID_POS : UEGlobal.GetHostPlayer().GetPos(), UEGlobal.GetConfig().SysSet.ShadowLevel);
		if (UEDebugRender.IsDebug(_IsDebug, DEBUG_FLAG.HEIGHT_MAP) && mScene != null && mScene.Terrain != null && UEGlobal.GetHostPlayer() != null)
		{
			mScene.Terrain.DebugColliderLine(true, UEGlobal.GetHostPlayer().GetPos());
		}
		if (DebugRect != null)
		{
			DebugRect.Update();
		}
	}

	public float GetGroundHeight(Vector3 pos)
	{
		if (mScene != null)
		{
			return mScene.GetGroundHeight(pos);
		}
		return pos.y;
	}

	public float GetGroundHeight(Vector3 pos, out Vector3 normal)
	{
		if (mScene != null)
		{
			return mScene.GetGroundHeight(pos, out normal);
		}
		normal = Vector3.up;
		return pos.y;
	}

	public void GetWaterHeight(Vector3 pos, out float height)
	{
		height = 0f;
	}

	public bool IsUnderWater(Vector3 pos)
	{
		float height = 0f;
		GetWaterHeight(pos, out height);
		return !(height < pos.y);
	}

	public UEObject GetObject(long idObj, uint bornStamp = 0u, bool onlyAlive = false)
	{
		if (idObj <= 0)
		{
			return null;
		}
		UEObject result = null;
		if (UENetDef.IsNPCID(idObj))
		{
			result = UEGlobal.GetNPC(idObj, bornStamp, onlyAlive);
		}
		else if (UENetDef.IsPlayerID(idObj))
		{
			result = UEGlobal.GetPlayer(idObj, bornStamp, onlyAlive);
		}
		else if (UENetDef.IsMatterID(idObj))
		{
			result = UEGlobal.GetMatter(idObj, bornStamp);
		}
		else if (UENetDef.IsSubObjID(idObj))
		{
			result = UEGlobal.GetSubObj(idObj, bornStamp);
		}
		return result;
	}

	public bool RayTrace(UERayTrace trace, uint purpose)
	{
		uint num = 0u;
		uint manMask = 0u;
		bool flag = false;
		if (mScene == null)
		{
			return flag;
		}
		switch (purpose)
		{
		case 0u:
			num = 17u;
			manMask = UEManager.MAN_TYPE.GetTypeMask(0) | UEManager.MAN_TYPE.GetTypeMask(1) | UEManager.MAN_TYPE.GetTypeMask(2);
			break;
		case 1u:
			num = 3u;
			manMask = UEManager.MAN_TYPE.GetTypeMask(2);
			break;
		case 2u:
			num = 1u;
			manMask = UEManager.MAN_TYPE.GetTypeMask(0) | UEManager.MAN_TYPE.GetTypeMask(1) | UEManager.MAN_TYPE.GetTypeMask(2);
			break;
		case 3u:
			num = 16u;
			manMask = UEManager.MAN_TYPE.GetTypeMask(6);
			break;
		}
		if ((num & 1) != 0)
		{
			flag |= mScene.RayTraceTerrain(trace);
		}
		if ((num & 2) != 0)
		{
			flag |= mScene.RayTraceSceneObj(trace);
		}
		if ((num & 0x10) != 0)
		{
			flag |= RayTraceInManagers(trace, manMask);
		}
		return flag;
	}

	protected bool RayTraceInManagers(UERayTrace traceInfo, uint manMask)
	{
		bool result = false;
		for (int i = 0; i < 8; i++)
		{
			if ((UEManager.MAN_TYPE.GetTypeMask(i) & manMask) != 0)
			{
				UEManager manager = GetManager(i);
				if (manager != null && manager.RayTrace(traceInfo))
				{
					result = true;
				}
			}
		}
		return result;
	}

	public bool BrushTrace(BrushTraceInfo info)
	{
		bool result = false;
		if (GetManager(6) != null && GetManager(6).BrushTrace(info))
		{
			result = true;
		}
		return result;
	}

	public void ProcessMessage(UEMsg msg)
	{
		throw new NotImplementedException();
	}

	public UEObject GetUEObjByTid(uint tid)
	{
		UENPCMan nPCMan = GetNPCMan();
		return nPCMan.GetNPCByTid(tid);
	}

	public UEPlayerMan GetPlayerMan()
	{
		return mLstManagers[0] as UEPlayerMan;
	}

	public UENPCMan GetNPCMan()
	{
		return mLstManagers[1] as UENPCMan;
	}

	public UEMatterMan GetMatterMan()
	{
		return mLstManagers[2] as UEMatterMan;
	}

	public UESubObjMan GetSubObjMan()
	{
		return mLstManagers[3] as UESubObjMan;
	}

	public UEWeddingCarMan GetWeddingCarMan()
	{
		return mLstManagers[4] as UEWeddingCarMan;
	}

	public UEHomeLandObjMan GetHomeLandObjMan()
	{
		return mLstManagers[5] as UEHomeLandObjMan;
	}

	public UEHomeFurnitureMan GetHomeFurnitureMan()
	{
		return mLstManagers[6] as UEHomeFurnitureMan;
	}

	public UEMaidObjMan GetMaidMan()
	{
		return mLstManagers[7] as UEMaidObjMan;
	}

	public List<Vector3> GetPathListBetweenTwoPosForHost(Vector3 toPos)
	{
		toPos.x = (float)(int)(toPos.x * 100f) / 100f;
		toPos.y = (float)(int)(toPos.y * 100f) / 100f;
		toPos.z = (float)(int)(toPos.z * 100f) / 100f;
		List<Vector3> path = new List<Vector3>();
		if (mScene == null)
		{
			return path;
		}
		Vector3 pos = UEGlobal.GetHostPlayer().GetPos();
		mScene.FindStraightPath(UEGlobal.GetHostPlayer().PlayerEntity, pos, toPos, out path);
		return path;
	}

	public void PlayBackMusic(string path, float transsec)
	{
		UEEngineRoot.SoundMan.PlayBackGroundSound(path, transsec, transsec);
	}

	public bool CameraLookAt(uint tid, Vector3 pos, string buildname, float timesec = 1f)
	{
		if (timesec == 0f)
		{
			timesec = 9000000f;
		}
		if (tid != 0)
		{
			return LookAtTIDObject(tid, timesec);
		}
		if (pos != UEGlobal.INVALID_POS)
		{
			return LookAtPos(pos, timesec);
		}
		return LookAtDynamicBuilding(buildname, timesec);
	}

	protected bool LookAtDynamicBuilding(string buildname, float timesec)
	{
		if (mScene == null || string.IsNullOrEmpty(buildname))
		{
			return false;
		}
		UEScnDynBuilding dynamicBuildingByName = mScene.GetDynamicBuildingByName(buildname);
		if (dynamicBuildingByName != null)
		{
			Transform lookAtTrans = dynamicBuildingByName.GetLookAtTrans();
			if (lookAtTrans != null)
			{
				UEGameCamCtrl gameCamCtrl = UEGlobal.GetGameRun().CamCtrlMan.GetGameCamCtrl();
				if (gameCamCtrl != null)
				{
					gameCamCtrl.LockFaceToPos((uint)(timesec * 1000f), lookAtTrans.position);
				}
			}
		}
		return true;
	}

	protected bool LookAtTIDObject(uint tid, float timesec)
	{
		UEObject uEObject = null;
		DATA_TYPE dt;
		DATA_BASE data = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt);
		switch (dt)
		{
		case DATA_TYPE.DT_MONSTER_CONFIG:
		case DATA_TYPE.DT_NPC_CONFIG:
		{
			List<uint> list = new List<uint>();
			list.Add(tid);
			UENPC uENPC = ((GetNPCMan() == null) ? null : GetNPCMan().FindNearestNPC(list));
			if (uENPC != null)
			{
				uEObject = uENPC;
			}
			break;
		}
		case DATA_TYPE.DT_MINE_CONFIG:
		{
			UEMatterMine uEMatterMine = ((GetMatterMan() == null) ? null : GetMatterMan().FindNearestMine(tid));
			if (uEMatterMine != null)
			{
				uEObject = uEMatterMine;
			}
			break;
		}
		}
		if (uEObject == null || uEObject.GetActiveEntity() == null || uEObject.GetActiveEntity().Model == null)
		{
			UELogMan.LogError("Cannot find the object to look at: TID" + tid);
			return false;
		}
		UEGameCamCtrl gameCamCtrl = UEGlobal.GetGameRun().CamCtrlMan.GetGameCamCtrl();
		if (gameCamCtrl != null)
		{
			gameCamCtrl.LockFaceToPos((uint)(timesec * 1000f), UEGlobal.INVALID_POS, uEObject);
		}
		else
		{
			UELogMan.LogError("LookAtTIDObject error: get look point error no Look point!");
		}
		return false;
	}

	protected bool LookAtPos(Vector3 pos, float timesec)
	{
		if (pos == UEGlobal.INVALID_POS)
		{
			return false;
		}
		UEGameCamCtrl gameCamCtrl = UEGlobal.GetGameRun().CamCtrlMan.GetGameCamCtrl();
		if (gameCamCtrl != null)
		{
			gameCamCtrl.LockFaceToPos((uint)(timesec * 1000f), pos);
			return true;
		}
		return false;
	}

	public bool DissolveDynBuilding(string buildname, DissolveParam param)
	{
		if (mScene == null || param == null)
		{
			return false;
		}
		return mScene.DissolveDynBuilding(buildname, param);
	}

	public bool FadeDynBuilding(string buildname, FadeParam param)
	{
		if (mScene == null)
		{
			return false;
		}
		return mScene.FadeDynBuilding(buildname, param);
	}

	public bool PlayDynamicBuildAnim(string buildname, string animname)
	{
		if (mScene == null || string.IsNullOrEmpty(animname))
		{
			return false;
		}
		return mScene.PlayDynamicBuildAnim(buildname, animname);
	}

	public UEScnData GetScnData(ScnDataType type, uint id)
	{
		if (mScene == null)
		{
			return null;
		}
		return mScene.GetScnData(type, id);
	}

	public List<Vector3> GetRectPointLstOnTerrain(Vector3 pos, float xlen, float zlen)
	{
		if (mScene != null && mScene.Terrain != null)
		{
			return mScene.Terrain.GetRectPointLstOnTerrain(pos, xlen / 2f, zlen / 2f);
		}
		return null;
	}

	public bool GetTerrainMesh(Vector3 pos, float size, ref List<Vector3> vlist, ref List<int> trilist, ref List<Vector2> uvList)
	{
		if (mScene != null && mScene.Terrain != null)
		{
			return mScene.Terrain.GetTerrainMesh(pos, size, ref vlist, ref trilist, ref uvList);
		}
		return false;
	}

	public bool IsInRegion(uint regionID)
	{
		if (mCurInRegions != null && mCurInRegions.Count > 0)
		{
			for (int i = 0; i < mCurInRegions.Count; i++)
			{
				if (mCurInRegions[i].ID == regionID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsInLeagueWarRegion()
	{
		if (mCurInRegions != null && mCurInRegions.Count > 0)
		{
			for (int i = 0; i < mCurInRegions.Count; i++)
			{
				if (mCurInRegions[i].RegionPKType == REGION_PKTYPE.TRADE_UNIONS)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void SetShadowLv(int lv)
	{
		UEShadowManager.GetInstance().SetShadowLv((UEShadowManager.ShadowLv)lv);
	}

	public bool CheckInRegionById(uint regionId)
	{
		bool result = false;
		if (mCurInRegions != null)
		{
			for (int i = 0; i < mCurInRegions.Count; i++)
			{
				if (mCurInRegions[i].ID == regionId)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal string GetScnDataMd5()
	{
		string text = string.Empty;
		if (UEEngineRoot.LoadFromBundle)
		{
			if (mScene != null && mScene.ScnDataMd5 == null)
			{
				mScene.ScnDataMd5 = new DebugScnDataMd5();
			}
			if (mScene.ScnDataMd5 != null)
			{
				text = (mScene.ScnDataMd5.IsInit ? mScene.ScnDataMd5.GetScnDataMd5() : "从包中加载的资源需要跳一次图才能显示");
			}
		}
		else
		{
			if (mScene == null)
			{
				return text;
			}
			string text2 = Application.dataPath + "/Resources/" + UEEngineFileUtil.GetPathByName(mScene.ScenePath) + "data";
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.GetFullPath(text2));
			if (!directoryInfo.Exists)
			{
				text = "not find data in " + text2;
			}
			else
			{
				FileInfo[] files = directoryInfo.GetFiles("*.bytes");
				if (files != null)
				{
					for (int i = 0; i < files.Length; i++)
					{
						files[i].Attributes = FileAttributes.Normal;
						text += files[i].Name;
						FileStream fileStream = new FileStream(files[i].FullName, FileMode.Open);
						if (fileStream != null)
						{
							string mD5Str = UESysUtil.GetMD5Str(fileStream);
							text = text + " md5: \n" + mD5Str;
							fileStream.Close();
							fileStream = null;
						}
						text += "\n";
					}
				}
			}
		}
		return text;
	}
}
