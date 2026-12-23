using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace UEEngine
{
	public class UEScene
	{
		public const float MAX_WAITING_COUNTDOWN_TIME = 1f;

		protected int mVersion;

		protected uint mDatSet;

		protected string mSceneName = string.Empty;

		protected string mScenePath = string.Empty;

		protected string mBezierDataPath = string.Empty;

		protected string mRegionDataPath = string.Empty;

		protected string mDynDataPath = string.Empty;

		protected string mHeightMapPath = string.Empty;

		protected string mConvexPath = string.Empty;

		protected string mNavMeshPath = string.Empty;

		protected int mLoadFlag;

		protected List<Dictionary<uint, UEScnObject>> mLstObjMap = new List<Dictionary<uint, UEScnObject>>();

		protected List<Dictionary<uint, UEScnData>> mLstDataMap = new List<Dictionary<uint, UEScnData>>();

		protected List<Dictionary<uint, UETerrData>> mLstTerrData = new List<Dictionary<uint, UETerrData>>();

		protected ScnLoadParam mParam;

		public static bool IsDebug;

		private Dictionary<uint, bool> mDictValidDynRegion = new Dictionary<uint, bool>();

		public GameObject TerrainObject { get; set; }

		public UETerrain Terrain { get; private set; }

		public UESky Sky { get; private set; }

		public UEScnGrassMan GrassMan { get; private set; }

		public UECollisioinMan CollisioinMan { get; private set; }

		public UEDetourMan DetourMan { get; private set; }

		public UEScnEntityMan EntityMan { get; private set; }

		public UEScnPreCacheMan PreCacheMan { get; private set; }

		public DebugScnDataMd5 ScnDataMd5 { get; set; }

		public string ScenePath
		{
			get
			{
				return mScenePath;
			}
			set
			{
				mScenePath = value;
			}
		}

		public uint DatSet
		{
			get
			{
				return mDatSet;
			}
			set
			{
				mDatSet = value;
			}
		}

		public Action OnEnterScene { get; set; }

		public Action OnLeaveScene { get; set; }

		public UEScene()
		{
			for (int i = 0; i < 7; i++)
			{
				mLstObjMap.Add(new Dictionary<uint, UEScnObject>());
			}
			for (int j = 0; j < 8; j++)
			{
				mLstDataMap.Add(new Dictionary<uint, UEScnData>());
			}
			for (int k = 0; k < 3; k++)
			{
				mLstTerrData.Add(new Dictionary<uint, UETerrData>());
			}
			Terrain = new UETerrain();
			GrassMan = new UEScnGrassMan();
			CollisioinMan = new UECollisioinMan();
			DetourMan = new UEDetourMan();
			EntityMan = new UEScnEntityMan(this);
			PreCacheMan = new UEScnPreCacheMan(OnPreCacheLoaded);
		}

		internal virtual void OnEnter()
		{
			if (mParam.LoadingState == SCENE_LOAD_STATE.LOADING_TRANSITION)
			{
				SceneCollect();
				return;
			}
			if (mParam.LoadingState == SCENE_LOAD_STATE.LOADING_SCENE)
			{
				if (!UEEngineRoot.ResMgrImp.OnSceneLevelLoaded())
				{
					UELogMan.LogError("OnSceneLevelLoaded error! " + mParam.Path + " load state: " + mParam.LoadingState);
					return;
				}
				mParam.LoadingState = SCENE_LOAD_STATE.LOADING_SCENE_LOADED;
				if (!mParam.SkipGC)
				{
					UEAsset.UnLoadUnUsedAssets();
					GC.Collect();
				}
				UELogMan.LogMsg("LoadScene OnEnter: " + mParam.Path + " load state: " + mParam.LoadingState);
			}
			InitTerrain();
			InitSky();
			InitGrass();
			InitDynamicBuilding();
			if (ScnDataMd5 != null)
			{
				ScnDataMd5.IsInit = true;
			}
			mLoadFlag |= 1;
			SendCallBack();
		}

		internal virtual void OnLeave()
		{
			if (OnLeaveScene != null)
			{
				OnLeaveScene();
			}
			UnLoadScene();
		}

		public void Destroy()
		{
			EntityMan.Release();
			UnLoadScnData();
			UnLoadScnResource();
			mLoadFlag = 0;
			if (null != TerrainObject)
			{
				UEGameObjectUtil.Destroy(TerrainObject);
				TerrainObject = null;
			}
			UELogMan.LogMsg("scene destroy: " + mParam.Path);
		}

		public bool IsTheSameScenePath(string pathname)
		{
			string text = mScenePath + mSceneName;
			if (UEEngineFileUtil.GetPathByName(pathname) == text)
			{
				return true;
			}
			return false;
		}

		internal bool IsInSceneLoading()
		{
			return mParam.LoadingState != SCENE_LOAD_STATE.LOADING_FINISHED;
		}

		private bool NeedWaitingForGC()
		{
			return UEEngineRoot.ResMgrImp.LoadingLevel >= RESOURCE_LOADING_LEVEL.COMMONLY;
		}

		public void LoadScene(ScnLoadParam param)
		{
			UELogMan.LogMsg("begin load scene: " + param.Path);
			mParam = param;
			mSceneName = UEEngineFileUtil.GetFileNameByPathName(param.Path);
			mScenePath = UEEngineFileUtil.GetFileDirByPathName(param.Path);
			mScenePath = mScenePath.Replace("\\", "/").Replace("/", "&") + "&";
			mLoadFlag = 0;
			if (mParam.LoadingState == SCENE_LOAD_STATE.LOADING_BEGIN)
			{
				if (UEEngineRoot.ResMgrImp.LoadingLevel != RESOURCE_LOADING_LEVEL.FASTEST)
				{
					LoadTransitionScene();
					return;
				}
				mParam.LoadingState = SCENE_LOAD_STATE.LOADING_SCENE;
			}
			else if (mParam.LoadingState == SCENE_LOAD_STATE.LOADING_TRANSITION_LOADED)
			{
				mParam.LoadingState = SCENE_LOAD_STATE.LOADING_SCENE;
			}
			LoadScnResource();
			LoadScnDataAndCache(param);
			UELogMan.LogMsg("LoadScene : " + mParam.LoadingState);
		}

		public void UnLoadSceneSimple(bool skiprelease = false)
		{
			UnLoadScnDataAndCache();
			UEEngineRoot.ResMgrImp.OnLeaveScene(skiprelease);
		}

		public void UnLoadScene(bool skiprelease = false)
		{
			if (UEEngineRoot.Root != null)
			{
				UnLoadScnDataAndCache();
				UnLoadScnResource();
				mLoadFlag = 0;
				UEEngineRoot.SoundMan.StopAllMusic();
				UEEngineRoot.UEAttackActionMan.OnLeaveScene();
				UEEngineRoot.EffectMan.OnLeaveScene();
				UEEngineRoot.UECamera.OnLeaveScene();
				UEEngineRoot.ResMgrImp.OnLeaveScene(skiprelease);
				if (null != TerrainObject)
				{
					UEGameObjectUtil.Destroy(TerrainObject);
				}
				TerrainObject = null;
			}
		}

		public void UnLoadCache()
		{
			mLoadFlag &= -129;
			PreCacheMan.Reset();
		}

		public void LoadScnResource()
		{
			UEEngineRoot.ResMgrImp.GetScene(mSceneName);
			mNavMeshPath = mScenePath + "data&navmesh";
			UEEngineRoot.ResMgrImp.GetAsset(mNavMeshPath, OnNavmeshLoaded, LOADPRIORITY.HIGH, ASSET_STAY_TYPE.SCENE_LIEF);
			mHeightMapPath = mScenePath + "data&heightmap";
			UEEngineRoot.ResMgrImp.GetAsset(mHeightMapPath, OnHeightMapLoaded, LOADPRIORITY.HIGH, ASSET_STAY_TYPE.SCENE_LIEF);
			mConvexPath = mScenePath + "data&convexdata";
			UEEngineRoot.ResMgrImp.GetAsset(mConvexPath, OnConvexDataLoaded, LOADPRIORITY.HIGH, ASSET_STAY_TYPE.SCENE_LIEF);
		}

		public void LoadScnDataAndCache(ScnLoadParam param)
		{
			LoadScnData(param.DataSet);
			PreCacheMan.SetLstItem(param.LstCache);
			LoadCache();
		}

		protected void UnLoadScnDataAndCache()
		{
			UnLoadScnData();
			UnLoadCache();
		}

		protected void LoadTransitionScene()
		{
			mParam.LoadingState = SCENE_LOAD_STATE.LOADING_TRANSITION;
			Application.LoadLevelAsync("Transition");
			UELogMan.LogMsg("begin load scene LoadTransitionScene: " + mParam.LoadingState);
		}

		protected void LoadScnData(uint datset)
		{
			UnLoadScnData();
			mDatSet = datset;
			mBezierDataPath = mScenePath + "data&bezier";
			// bezier data is optional: some maps (J14, J15, J16, J19) have none.
			// Skip the request when it is missing so the generic "cant find bundle" error is not logged;
			// OnSceneDataLoaded(path, null) marks the step as done exactly as the failed lookup did before.
			if (UEEngineRoot.ResMgrImp.HasAsset(mBezierDataPath))
			{
				UEEngineRoot.ResMgrImp.GetAsset(mBezierDataPath, OnSceneDataLoaded, LOADPRIORITY.HIGH, ASSET_STAY_TYPE.SCENE_LIEF);
			}
			else
			{
				OnSceneDataLoaded(mBezierDataPath, null);
			}
			mRegionDataPath = mScenePath + "data&region";
			UEEngineRoot.ResMgrImp.GetAsset(mRegionDataPath, OnSceneDataLoaded, LOADPRIORITY.HIGH, ASSET_STAY_TYPE.SCENE_LIEF);
			mDynDataPath = mScenePath + "data&dynobjgen";
			UEEngineRoot.ResMgrImp.GetAsset(mDynDataPath, OnSceneDataLoaded, LOADPRIORITY.HIGH, ASSET_STAY_TYPE.SCENE_LIEF);
		}

		private void OnSceneDataLoaded(string path, object res)
		{
			UEEngineRoot.ResMgrImp.ReleaseAsset(path, true);
			TextAsset textAsset = res as TextAsset;
			if (null == textAsset)
			{
				if (path == mBezierDataPath)
				{
					mLoadFlag |= 16;
				}
				else if (path == mRegionDataPath)
				{
					mLoadFlag |= 32;
				}
				else if (path == mDynDataPath)
				{
					mLoadFlag |= 64;
				}
				SendCallBack();
				return;
			}
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenRead(textAsset.bytes))
			{
				uEBinaryFile.Close();
				textAsset = null;
				return;
			}
			if (path == mBezierDataPath)
			{
				LoadSceneData(uEBinaryFile, ScnDataType.SDT_BEZIER);
				mLoadFlag |= 16;
				if (ScnDataMd5 != null)
				{
					ScnDataMd5.BezierData = textAsset.bytes;
					ScnDataMd5.BezierName = path;
				}
			}
			else if (path == mRegionDataPath)
			{
				LoadSceneData(uEBinaryFile, ScnDataType.SDT_REGION);
				mLoadFlag |= 32;
				if (ScnDataMd5 != null)
				{
					ScnDataMd5.RegionData = textAsset.bytes;
					ScnDataMd5.RegionName = path;
				}
			}
			else if (path == mDynDataPath)
			{
				LoadSceneData(uEBinaryFile, ScnDataType.SDT_DYNOBJ);
				mLoadFlag |= 64;
				if (ScnDataMd5 != null)
				{
					ScnDataMd5.DynData = textAsset.bytes;
					ScnDataMd5.DynName = path;
				}
			}
			uEBinaryFile.Close();
			UELogMan.LogMsg("OnSceneDataLoaded : " + path + " load state: " + mParam.LoadingState);
			SendCallBack();
			textAsset = null;
		}

		private bool SkipSceneData(UEScnData scndata)
		{
			if (scndata == null)
			{
				return true;
			}
			if (scndata.DatType == ScnDataType.SDT_BEZIER)
			{
				UEScnDataBezier uEScnDataBezier = scndata as UEScnDataBezier;
				if (uEScnDataBezier == null)
				{
					return true;
				}
				return uEScnDataBezier.IsSkipInClient();
			}
			return false;
		}

		private void LoadSceneData(UEBinaryFile fs, ScnDataType datType)
		{
			if (fs == null || fs.Reader == null)
			{
				return;
			}
			try
			{
				uint version = fs.Reader.ReadUInt32();
				int num = fs.Reader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					UEScnData uEScnData = null;
					switch (datType)
					{
					case ScnDataType.SDT_BEZIER:
						uEScnData = new UEScnDataBezier();
						break;
					case ScnDataType.SDT_REGION:
						uEScnData = new UEScnDataRegion();
						break;
					case ScnDataType.SDT_DYNOBJ:
						uEScnData = new UEScnDataDynamicObj();
						break;
					}
					if (uEScnData == null)
					{
						break;
					}
					uEScnData.Load(fs, version);
					if (!SkipSceneData(uEScnData) && uEScnData.IsDataSet(DatSet))
					{
						AddScnData(uEScnData);
					}
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
			}
		}

		private void OnConvexDataLoaded(string path, object res)
		{
			bool flag = false;
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			TextAsset textAsset = res as TextAsset;
			if (textAsset == null || !uEBinaryFile.OpenRead(textAsset.bytes))
			{
				uEBinaryFile.Close();
				textAsset = null;
				UEEngineRoot.ResMgrImp.ReleaseAsset(path);
				UELogMan.LogMsg("OnConvexDataLoaded : " + path + " load convex is null:!");
				return;
			}
			if (path == mConvexPath && LoadConvexData(uEBinaryFile, TERRAINDATA_TYPE.CONVEX_HULL))
			{
				flag = true;
			}
			uEBinaryFile.Close();
			CollisioinMan.ResetCollisionMap();
			if (flag)
			{
				mLoadFlag |= 4;
				SendCallBack();
			}
			UELogMan.LogMsg("OnConvexDataLoaded : " + path + " load state: " + mParam.LoadingState);
			if (ScnDataMd5 != null)
			{
				ScnDataMd5.ConvexData = textAsset.bytes;
				ScnDataMd5.ConvexName = path;
			}
			textAsset = null;
			UEEngineRoot.ResMgrImp.ReleaseAsset(path, true);
		}

		private void OnHeightMapLoaded(string path, object res)
		{
			UEEngineRoot.ResMgrImp.ReleaseAsset(path, true);
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			TextAsset textAsset = res as TextAsset;
			if (textAsset == null || !uEBinaryFile.OpenRead(textAsset.bytes))
			{
				uEBinaryFile.Close();
				textAsset = null;
				return;
			}
			if (path == mHeightMapPath && Terrain.Load(uEBinaryFile))
			{
				mLoadFlag |= 2;
				SendCallBack();
			}
			UELogMan.LogMsg("OnHeightMapLoaded : " + path + " load state: " + mParam.LoadingState);
			if (ScnDataMd5 != null)
			{
				ScnDataMd5.HeightMapData = textAsset.bytes;
				ScnDataMd5.HeightMapName = path;
			}
			textAsset = null;
		}

		private void OnNavmeshLoaded(string name, object obj)
		{
			UEEngineRoot.ResMgrImp.ReleaseAsset(name, true);
			TextAsset textAsset = obj as TextAsset;
			if (textAsset != null && !DetourMan.LoadNavMesh(textAsset.bytes))
			{
				UELogMan.LogError("load navmesh error : " + name);
			}
			if (ScnDataMd5 != null)
			{
				ScnDataMd5.NavMeshData = textAsset.bytes;
				ScnDataMd5.NavMeshName = name;
			}
			textAsset = null;
			mLoadFlag |= 8;
			UELogMan.LogMsg("OnNavmeshLoaded : " + name + " load state: " + mParam.LoadingState);
			SendCallBack();
		}

		private bool LoadConvexData(UEBinaryFile fs, TERRAINDATA_TYPE datType)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			bool flag = true;
			try
			{
				uint version = fs.Reader.ReadUInt32();
				int num = fs.Reader.ReadInt32();
				COLLIDE_DATA_FLAG dataFlag = COLLIDE_DATA_FLAG.LOAD_CHF;
				if (datType == TERRAINDATA_TYPE.CONVEX_HULL)
				{
					dataFlag = (COLLIDE_DATA_FLAG)fs.Reader.ReadInt32();
				}
				for (int i = 0; i < num; i++)
				{
					UETerrData uETerrData = UETerrData.CreateTerrData(datType);
					if (uETerrData == null)
					{
						flag = false;
						break;
					}
					if (uETerrData.GetType() == typeof(UECollide))
					{
						(uETerrData as UECollide).DataFlag = dataFlag;
					}
					flag &= uETerrData.Load(fs, version);
					AddTerrData(uETerrData);
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
				flag = false;
			}
			return flag;
		}

		private void LoadCache()
		{
			if (!UEScnPreCacheMan.NeedCache || !UEEngineRoot.LoadFromBundle)
			{
				mLoadFlag |= 128;
				SendCallBack();
			}
			else
			{
				PreCacheMan.PreCache();
			}
		}

		private void OnPreCacheLoaded()
		{
			if (UEEngineRoot.LoadFromBundle)
			{
				mLoadFlag |= 128;
				SendCallBack();
			}
		}

		internal void OnSkillAffectedEvent(UEScnSkillAffectedObjParam param)
		{
			if (GrassMan != null)
			{
				GrassMan.OnEvent(param);
			}
			Dictionary<uint, UEScnObject> scnObjDict = GetScnObjDict(ScnObjType.SOT_DYNBUILDING);
			if (scnObjDict == null)
			{
				return;
			}
			Dictionary<uint, UEScnObject>.Enumerator enumerator = scnObjDict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEScnDynBuilding uEScnDynBuilding = enumerator.Current.Value as UEScnDynBuilding;
				if (uEScnDynBuilding != null)
				{
					uEScnDynBuilding.OnEvent(param);
				}
			}
		}

		private void UnLoadScnData()
		{
			mLoadFlag &= -17;
			mLoadFlag &= -33;
			mLoadFlag &= -65;
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mBezierDataPath, OnSceneDataLoaded);
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mRegionDataPath, OnSceneDataLoaded);
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mDynDataPath, OnSceneDataLoaded);
			for (int i = 0; i < mLstDataMap.Count; i++)
			{
				Dictionary<uint, UEScnData>.Enumerator enumerator = mLstDataMap[i].GetEnumerator();
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.UnLoad();
				}
				mLstDataMap[i].Clear();
			}
		}

		internal void UnLoadScnResource()
		{
			Terrain.UnLoad();
			CollisioinMan.UnLoad();
			if (Sky != null)
			{
				Sky.UnLoadSky();
				Sky = null;
			}
			GrassMan.Unload();
			DetourMan.UnLoadNavMesh();
			EntityMan.ReleaseDelEntity();
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mNavMeshPath, OnNavmeshLoaded);
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mHeightMapPath, OnHeightMapLoaded);
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mConvexPath, OnConvexDataLoaded);
			for (int i = 0; i < mLstTerrData.Count; i++)
			{
				Dictionary<uint, UETerrData>.Enumerator enumerator = mLstTerrData[i].GetEnumerator();
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.UnLoad();
				}
				mLstTerrData[i].Clear();
			}
			for (int j = 0; j < mLstObjMap.Count; j++)
			{
				Dictionary<uint, UEScnObject>.Enumerator enumerator2 = mLstObjMap[j].GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.Value != null)
					{
						enumerator2.Current.Value.BeforeUnLoad();
						enumerator2.Current.Value.UnLoad();
					}
				}
				mLstObjMap[j].Clear();
			}
		}

		internal virtual void Update()
		{
			if (CollisioinMan != null)
			{
				CollisioinMan.Update();
			}
			if (EntityMan != null)
			{
				EntityMan.Update();
			}
			if (Sky != null && Sky.IsInitOver())
			{
				Sky.Update();
			}
			if (Terrain != null && IsDebug)
			{
				Terrain.Update();
			}
			if (GrassMan != null)
			{
				GrassMan.Update();
			}
			UpdateScnObject();
			UpdateTerrData();
			if (mParam.LoadingState == SCENE_LOAD_STATE.LOADING_SCENE_WAITINGFORGC)
			{
				float num = Time.realtimeSinceStartup - mParam.BeginTime;
				if (num >= 1f)
				{
					mParam.LoadingState = SCENE_LOAD_STATE.LOADING_SCENE_LOADED;
					mParam.BeginTime = 0f;
					UELogMan.LogMsg("on wait finished : " + mParam.Path + " load state: " + mParam.LoadingState);
					SendCallBack();
				}
			}
		}

		internal virtual void LateUpdate()
		{
			if (EntityMan != null)
			{
				EntityMan.LateUpdate();
			}
		}

		private void UpdateScnObject()
		{
			for (int i = 0; i < mLstObjMap.Count; i++)
			{
				Dictionary<uint, UEScnObject>.Enumerator enumerator = mLstObjMap[i].GetEnumerator();
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.Update();
				}
			}
		}

		private void UpdateTerrData()
		{
			if (!IsDebug)
			{
				return;
			}
			for (int i = 0; i < mLstTerrData.Count; i++)
			{
				Dictionary<uint, UETerrData>.Enumerator enumerator = mLstTerrData[i].GetEnumerator();
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.Update();
				}
			}
		}

		private GameObject FindTerrain()
		{
			return GameObject.Find("Terrain");
		}

		private void InitSky()
		{
			GameObject gameObject = GameObject.Find("Sky");
			if (gameObject != null)
			{
				UEGameObjectUtil.FixObjectShaders(gameObject);
				Transform transform = gameObject.transform.Find("SurroundSky");
				Transform surroundFront = transform.Find("SurroundFront");
				Transform surroundBack = transform.Find("SurroundBack");
				Transform cap = gameObject.transform.Find("cap");
				Sky = new UESky();
				Sky.Init(transform, surroundFront, surroundBack, cap);
			}
		}

		private void InitTerrain()
		{
			TerrainObject = FindTerrain();
			if (TerrainObject == null)
			{
				UELogMan.LogWarning("can not find terrain");
			}
			else
			{
				UEGameObjectUtil.FixObjectShaders(TerrainObject);
				StaticBatchingUtility.Combine(TerrainObject);
			}
		}

		private void InitGrass()
		{
			GameObject gameObject = GameObject.Find("Grass");
			if (!(null == gameObject))
			{
				UEGameObjectUtil.FixObjectShaders(gameObject);
				for (int i = 0; i < gameObject.transform.childCount; i++)
				{
					UEScnGrass uEScnGrass = UEScnObject.CreateScnObject(ScnObjType.SOT_GRASS) as UEScnGrass;
					uEScnGrass.ID = (uint)i;
					uEScnGrass.Load(gameObject.transform.GetChild(i).gameObject);
					AddScnObject(uEScnGrass);
				}
				GrassMan.Load(GetScnObjDict(ScnObjType.SOT_GRASS));
			}
		}

		private void InitDynamicBuilding()
		{
			GameObject gameObject = GameObject.Find("DynamicBuilding");
			if (!(null == gameObject))
			{
				for (int i = 0; i < gameObject.transform.childCount; i++)
				{
					UEScnDynBuilding uEScnDynBuilding = UEScnObject.CreateScnObject(ScnObjType.SOT_DYNBUILDING) as UEScnDynBuilding;
					uEScnDynBuilding.Load(gameObject.transform.GetChild(i).gameObject);
					AddScnObject(uEScnDynBuilding);
				}
			}
		}

		private void SceneCollect()
		{
			mParam.LoadingState = SCENE_LOAD_STATE.LOADING_TRANSITION_LOADED;
			LoadScene(mParam);
		}

		private void SendCallBack()
		{
			if (IsDataLoaded() && OnEnterScene != null && mParam.LoadingState != SCENE_LOAD_STATE.LOADING_SCENE_WAITINGFORGC)
			{
				mParam.LoadingState = SCENE_LOAD_STATE.LOADING_FINISHED;
				UELogMan.LogMsg("SendCallBack : " + mParam.Path + " load state: " + mParam.LoadingState);
				OnEnterScene();
			}
		}

		private bool IsDataLoaded()
		{
			bool result = true;
			for (int i = 0; i < 8; i++)
			{
				if ((UEEngineRoot.LoadFromBundle || i != 7) && !TestFlag(mLoadFlag, i))
				{
					result = false;
					break;
				}
			}
			return result;
		}

		private string GetFlagLogStr(SceneLoadFlag flag)
		{
			string result = string.Empty;
			switch (flag)
			{
			case SceneLoadFlag.TLF_SCENE:
				result = "ScenePath--" + mScenePath;
				break;
			case SceneLoadFlag.TLF_HEIGHTMAP:
				result = "HeightMapPath--" + mHeightMapPath;
				break;
			case SceneLoadFlag.TLF_CONVEX:
				result = "ConvexPath--" + mConvexPath;
				break;
			case SceneLoadFlag.TLF_NAVMESH:
				result = "NavMeshPath--" + mNavMeshPath;
				break;
			case SceneLoadFlag.TLF_BEZIER:
				result = "BezierDataPath--" + mBezierDataPath;
				break;
			case SceneLoadFlag.TLF_REGION:
				result = "RegionDataPath--" + mRegionDataPath;
				break;
			case SceneLoadFlag.TLF_DYNOBJ:
				result = "RegionDataPath--" + mDynDataPath;
				break;
			}
			return result;
		}

		private bool TestFlag(int flag, int flagtype)
		{
			return (flag & (1 << flagtype)) != 0;
		}

		internal Dictionary<uint, UEScnObject> GetScnObjDict(ScnObjType type)
		{
			if (type < ScnObjType.SOT_TERRAIN || (int)type >= mLstObjMap.Count)
			{
				return null;
			}
			return mLstObjMap[(int)type];
		}

		internal Dictionary<uint, UETerrData> GetTerrDataDict(TERRAINDATA_TYPE type)
		{
			if (type < TERRAINDATA_TYPE.CONVEX_HULL || (int)type >= mLstTerrData.Count)
			{
				return null;
			}
			return mLstTerrData[(int)type];
		}

		internal Dictionary<uint, UEScnData> GetScnDataDict(ScnDataType type)
		{
			if (type < ScnDataType.SDT_CONTROL || (int)type >= mLstDataMap.Count)
			{
				return null;
			}
			return mLstDataMap[(int)type];
		}

		public bool DissolveDynBuilding(string buildname, DissolveParam param)
		{
			UEScnDynBuilding dynamicBuildingByName = GetDynamicBuildingByName(buildname);
			if (dynamicBuildingByName == null)
			{
				UELogMan.LogError("Get Dynamic building error: " + buildname);
				return false;
			}
			return dynamicBuildingByName.DissolveDynBuild(param);
		}

		public bool FadeDynBuilding(string buildname, FadeParam param)
		{
			UEScnDynBuilding dynamicBuildingByName = GetDynamicBuildingByName(buildname);
			if (dynamicBuildingByName == null)
			{
				UELogMan.LogError("Get Dynamic building error: " + buildname);
				return false;
			}
			return dynamicBuildingByName.FadeDynBuild(param);
		}

		public bool PlayDynamicBuildAnim(string buildname, string animname)
		{
			UEScnDynBuilding dynamicBuildingByName = GetDynamicBuildingByName(buildname);
			if (dynamicBuildingByName == null)
			{
				UELogMan.LogError("Get Dynamic building error: " + buildname);
				return false;
			}
			return dynamicBuildingByName.PlayAnimation(animname);
		}

		public UEScnDynBuilding GetDynamicBuildingByName(string name)
		{
			Dictionary<uint, UEScnObject> scnObjDict = GetScnObjDict(ScnObjType.SOT_DYNBUILDING);
			if (scnObjDict == null)
			{
				return null;
			}
			Dictionary<uint, UEScnObject>.Enumerator enumerator = scnObjDict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.Name.ToLower() == name.ToLower())
				{
					return enumerator.Current.Value as UEScnDynBuilding;
				}
			}
			return null;
		}

		internal UEScnObject GetScnObject(ScnObjType type, uint id)
		{
			Dictionary<uint, UEScnObject> scnObjDict = GetScnObjDict(type);
			if (scnObjDict == null)
			{
				return null;
			}
			UEScnObject value;
			scnObjDict.TryGetValue(id, out value);
			return value;
		}

		internal void RemoveScnObject(ScnObjType type, uint id)
		{
			Dictionary<uint, UEScnObject> scnObjDict = GetScnObjDict(type);
			if (scnObjDict != null && scnObjDict.ContainsKey(id))
			{
				scnObjDict[id].BeforeUnLoad();
				scnObjDict[id].UnLoad();
				scnObjDict.Remove(id);
			}
		}

		private void AddScnObject(UEScnObject obj)
		{
			if (obj == null)
			{
				return;
			}
			Dictionary<uint, UEScnObject> scnObjDict = GetScnObjDict(obj.ObjType);
			if (scnObjDict != null)
			{
				if (!scnObjDict.ContainsKey(obj.ID))
				{
					scnObjDict.Add(obj.ID, obj);
				}
				else
				{
					UELogMan.LogMsg(string.Concat("Scene object id conflict: ", obj.ObjType, obj.ID));
				}
			}
		}

		private void AddScnData(UEScnData dat)
		{
			if (dat == null)
			{
				return;
			}
			Dictionary<uint, UEScnData> scnDataDict = GetScnDataDict(dat.DatType);
			if (scnDataDict != null)
			{
				if (!scnDataDict.ContainsKey(dat.ID))
				{
					scnDataDict.Add(dat.ID, dat);
				}
				else
				{
					UELogMan.LogMsg(string.Concat("Scene data id conflict: ", dat.DatType, dat.ID));
				}
			}
		}

		public UEScnData GetScnData(ScnDataType type, uint id)
		{
			Dictionary<uint, UEScnData> scnDataDict = GetScnDataDict(type);
			if (scnDataDict == null)
			{
				return null;
			}
			UEScnData value;
			scnDataDict.TryGetValue(id, out value);
			return value;
		}

		internal void RemoveScnData(ScnDataType type, uint id)
		{
			Dictionary<uint, UEScnData> scnDataDict = GetScnDataDict(type);
			if (scnDataDict != null && scnDataDict.ContainsKey(id))
			{
				scnDataDict.Remove(id);
			}
		}

		internal void AddTerrData(UETerrData dat)
		{
			if (dat == null)
			{
				return;
			}
			Dictionary<uint, UETerrData> terrDataDict = GetTerrDataDict(dat.TDatType);
			if (terrDataDict != null)
			{
				if (!terrDataDict.ContainsKey(dat.ID))
				{
					terrDataDict.Add(dat.ID, dat);
				}
				else
				{
					UELogMan.LogMsg(string.Concat("terr data id conflict: ", dat.TDatType, dat.ID));
				}
			}
		}

		internal UETerrData GetTerrData(uint key, TERRAINDATA_TYPE type)
		{
			Dictionary<uint, UETerrData> terrDataDict = GetTerrDataDict(type);
			if (terrDataDict == null)
			{
				return null;
			}
			UETerrData value = null;
			terrDataDict.TryGetValue(key, out value);
			return value;
		}

		internal void RemoveTerrData(TERRAINDATA_TYPE type, uint id)
		{
			Dictionary<uint, UETerrData> terrDataDict = GetTerrDataDict(type);
			if (terrDataDict != null && terrDataDict.ContainsKey(id))
			{
				terrDataDict[id].UnLoad();
				terrDataDict.Remove(id);
			}
		}

		public UEEntity GetEntityByID(long id)
		{
			return EntityMan.GetEntityByID(id);
		}

		public bool IsEntityInScene(long id)
		{
			return EntityMan.IsEntityInContainer(id);
		}

		public float GetGroundHeight(Vector3 pos)
		{
			float result = pos.y;
			Vector3 nor = Vector3.zero;
			if (Terrain != null)
			{
				result = Terrain.GetPosHeight(pos, out nor);
			}
			return result;
		}

		public float GetGroundHeight(Vector3 pos, out Vector3 normal)
		{
			float result = pos.y;
			normal = Vector3.up;
			if (Terrain != null)
			{
				result = Terrain.GetPosHeight(pos, out normal);
			}
			return result;
		}

		public bool RayTraceTerrain(UERayTrace trace)
		{
			if (Terrain.RayTraceTerrain(trace.ray.origin, trace.ray.direction * trace.traceDist, 1f, ref trace))
			{
				trace.traceRt.hitEntity = 1u;
				return true;
			}
			return false;
		}

		public bool RayTraceSceneObj(UERayTrace trace)
		{
			if (CollisioinMan.RayTrace(trace.ray.origin, trace.ray.direction * trace.traceDist, trace))
			{
				trace.traceRt.hitEntity = 2u;
				return true;
			}
			return false;
		}

		public UEEntity AddEntity(string pathname)
		{
			return AddEntity<UEEntity>(pathname);
		}

		public UEActorEntity AddActor(string pathname)
		{
			return AddEntity<UEActorEntity>(pathname);
		}

		public UEEntity AddEntity()
		{
			return AddEntity<UEEntity>();
		}

		public UEActorEntity AddActor()
		{
			return AddEntity<UEActorEntity>();
		}

		public void AddEntity(UEEntity obj)
		{
			obj.Scene = this;
			EntityMan.AddEntity(obj);
		}

		internal T AddEntity<T>() where T : UEEntity, new()
		{
			T val = new T();
			AddEntity(val);
			return val;
		}

		internal T AddEntity<T>(string pathname) where T : UEEntity, new()
		{
			T result = AddEntity<T>();
			result.PathName = pathname;
			return result;
		}

		public void DelEntity(long id)
		{
			EntityMan.RemoveEntity(id);
		}

		public void DelEntity(UEEntity obj)
		{
			EntityMan.RemoveEntity(obj);
		}

		public void ResetValidDynRegion()
		{
			mDictValidDynRegion.Clear();
		}

		private bool IsDynRegionValid(uint id)
		{
			return mDictValidDynRegion.ContainsKey(id);
		}

		public void SetDynRegionValid(uint id, bool valid)
		{
			if (valid)
			{
				if (!mDictValidDynRegion.ContainsKey(id))
				{
					mDictValidDynRegion.Add(id, true);
				}
			}
			else if (mDictValidDynRegion.ContainsKey(id))
			{
				mDictValidDynRegion.Remove(id);
			}
		}

		public void BuildPosInRegions(Vector3 pos, List<UEScnDataRegion> lstregions, UEScnDataRegion.RegionEventReqCheck eventreq)
		{
			if (lstregions == null)
			{
				return;
			}
			lstregions.Clear();
			Dictionary<uint, UEScnData> scnDataDict = GetScnDataDict(ScnDataType.SDT_REGION);
			if (scnDataDict == null)
			{
				return;
			}
			Dictionary<uint, UEScnData>.Enumerator enumerator = scnDataDict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEScnDataRegion uEScnDataRegion = enumerator.Current.Value as UEScnDataRegion;
				if (uEScnDataRegion != null && (uEScnDataRegion.ControllerID == 0 || IsDynRegionValid(uEScnDataRegion.ID)) && uEScnDataRegion.IsPointIn(pos) && (eventreq == null || eventreq(uEScnDataRegion)))
				{
					lstregions.Add(uEScnDataRegion);
				}
			}
		}

		public bool FindStraightPath(IDetourSender sender, Vector3 start, Vector3 end, out List<Vector3> path)
		{
			int num = DetourMan.FindStraightPath(sender, start, end, out path);
			return num == 0;
		}

		public bool CheckPass(IDetourSender sender, Vector3 start, Vector3 end)
		{
			return DetourMan.CheckPass(sender, start, end);
		}

		public static UEEffect AddSceneEffect(EffectParam param)
		{
			return param.AddSceneEffect();
		}

		public static void RemoveSceneEffect(UEEffect effect)
		{
			if (effect == null)
			{
				UELogMan.LogError("RemoveSceneEffect error: effect is null");
			}
			else
			{
				UEEngineRoot.EffectMan.CacheEffect(effect.PathName, effect.UseMask);
			}
		}
	}
}
