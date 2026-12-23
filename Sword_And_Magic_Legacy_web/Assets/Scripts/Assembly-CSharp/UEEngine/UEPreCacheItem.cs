using System.Collections.Generic;

namespace UEEngine
{
	public class UEPreCacheItem
	{
		private UEModelData mModelData;

		public UEScnPreCacheMan ScnParent { get; set; }

		public PRECACHETYPE PreCacheType { get; set; }

		public string PathName { get; set; }

		public ASSET_STAY_TYPE StayType { get; set; }

		public LOADPRIORITY Priority { get; set; }

		public List<int> NpcTid { get; set; }

		public PRE_CACHE_STATE State { get; set; }

		public bool Cached { get; set; }

		public UEPreCacheItem(string pathname, PRECACHETYPE ctype, ASSET_STAY_TYPE stype, LOADPRIORITY priority)
		{
			PreCacheType = ctype;
			PathName = pathname;
			StayType = stype;
			Priority = priority;
			State = PRE_CACHE_STATE.INIT_DATA;
			mModelData = new UEModelData();
			mModelData.LoadPriority = priority;
			mModelData.StayType = stype;
			mModelData.OnFinishedCallBack = OnModelFinished;
		}

		public bool IsMonsterInLst(int tid)
		{
			if (NpcTid == null)
			{
				return false;
			}
			return NpcTid.Contains(tid);
		}

		public bool IsLoaded()
		{
			return State == PRE_CACHE_STATE.LOADED;
		}

		public void Reset()
		{
			Cached = false;
			OnLeaveScene();
		}

		public bool BeginCache()
		{
			if (string.IsNullOrEmpty(PathName))
			{
				State = PRE_CACHE_STATE.FAILED;
				Cached = true;
				return true;
			}
			Reset();
			bool flag = true;
			flag = ((!PathName.EndsWith(".mod")) ? UEEngineRoot.ResMgrImp.PreloadAsset(PathName, OnCacheLoaded, Priority, StayType) : mModelData.LoadModel(PathName));
			if (PreCacheType == PRECACHETYPE.UNBLOCK)
			{
				State = PRE_CACHE_STATE.LOADED;
				Cached = true;
				return true;
			}
			State = PRE_CACHE_STATE.LOADING;
			return !flag;
		}

		private void OnModelFinished()
		{
			State = PRE_CACHE_STATE.LOADED;
			Cached = true;
			if (PreCacheType == PRECACHETYPE.BLOCK && ScnParent != null)
			{
				ScnParent.DecCount();
			}
		}

		private void OnCacheLoaded(string name, object obj)
		{
			State = PRE_CACHE_STATE.LOADED;
			Cached = true;
			UEEngineRoot.ResMgrImp.ReleaseAsset(name);
			if (PreCacheType == PRECACHETYPE.BLOCK && ScnParent != null)
			{
				ScnParent.DecCount();
			}
		}

		public void OnLeaveScene()
		{
			if (!PathName.EndsWith(".mod") && State >= PRE_CACHE_STATE.LOADING)
			{
				UEEngineRoot.ResMgrImp.ReleaseAssetCallback(PathName, OnCacheLoaded);
			}
			if (mModelData != null)
			{
				mModelData.Release();
			}
		}
	}
}
