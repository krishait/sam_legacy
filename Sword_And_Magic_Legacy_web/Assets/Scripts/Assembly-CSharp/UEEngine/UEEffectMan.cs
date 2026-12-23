using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEEffectMan
	{
		public const int NORMAL_MAX_EFFECT_CACHE_COUNT = 120;

		public const int SLOW_MAX_EFFECT_CACHE_COUNT = 80;

		public const int MAX_SINGLE_CACHED_COUNT = 1;

		protected Dictionary<string, UECachedItemMan> mItemMan = new Dictionary<string, UECachedItemMan>();

		protected List<UECachedItemMan> mCachedItemLst = new List<UECachedItemMan>();

		protected List<UECachedItem> mReleaseLst = new List<UECachedItem>();

		protected List<UEEffect> mEffectLst = new List<UEEffect>();

		private float mDestroyTime;

		public GameObject PoolManObj { get; set; }

		public int MaxCachCount { get; set; }

		public int CachedCount { get; set; }

		public float ReleaseDelayTime { get; set; }

		public UEEffectMan()
		{
			MaxCachCount = 120;
			ReleaseDelayTime = 0.2f;
			PoolManObj = UEGameObjectUtil.NewGameObject("EffectPool");
			if (Application.isPlaying)
			{
				Object.DontDestroyOnLoad(PoolManObj);
			}
		}

		public void PreCacheEffect(string name, LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			if (!string.IsNullOrEmpty(name) && !IsEffectCached(name))
			{
				UEEffect uEEffect = LoadEffect(name, EffectLV.NORMAL, priority, staytype);
				if (uEEffect != null)
				{
					uEEffect.Visible = false;
					CacheEffect(name, uEEffect.UseMask);
				}
			}
		}

		public UEEffect LoadEffect(string name, EffectLV lv = EffectLV.NORMAL, LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			UEEffect uEEffect = null;
			UECachedItemMan uECachedItemMan = GetCachedItemMan(name);
			if (uECachedItemMan != null)
			{
				uEEffect = uECachedItemMan.TouchItemData();
				if (uEEffect != null)
				{
					uEEffect.SetStayType(staytype);
					uEEffect.EffectLv = lv;
					uEEffect.Begin();
					return uEEffect;
				}
			}
			if (CachedCount >= MaxCachCount)
			{
				RemoveUnUsedItem();
			}
			uEEffect = LoadFromReleaseCache(name, lv, uECachedItemMan);
			if (uEEffect != null)
			{
				return uEEffect;
			}
			uEEffect = new UEEffect(name);
			uEEffect.EffectLv = lv;
			uEEffect.Priority = priority;
			uEEffect.StayType = staytype;
			if (!uEEffect.Load())
			{
				uEEffect.Destroy();
				return null;
			}
			if (CachedCount >= MaxCachCount)
			{
				AddEffect(uEEffect);
				return uEEffect;
			}
			if (uECachedItemMan == null)
			{
				uECachedItemMan = new UECachedItemMan(name);
				mItemMan.Add(name, uECachedItemMan);
				mCachedItemLst.Add(uECachedItemMan);
			}
			uECachedItemMan.AddItem(name, uEEffect);
			CachedCount++;
			if (CachedCount >= MaxCachCount)
			{
				RemoveEmptyCache();
			}
			return uEEffect;
		}

		private bool IsEffectCached(string name)
		{
			UECachedItemMan cachedItemMan = GetCachedItemMan(name);
			if (cachedItemMan != null)
			{
				UEEffect itemData = cachedItemMan.GetItemData();
				if (itemData != null)
				{
					return true;
				}
			}
			return false;
		}

		private UEEffect LoadFromReleaseCache(string name, EffectLV lv, UECachedItemMan man)
		{
			UEEffect result = null;
			UECachedItem releaseItem = GetReleaseItem(name);
			if (releaseItem == null)
			{
				return result;
			}
			result = releaseItem.GetData();
			if (result == null)
			{
				return result;
			}
			result.EffectLv = lv;
			result.Begin();
			if (CachedCount < MaxCachCount)
			{
				if (man == null)
				{
					man = new UECachedItemMan(name);
					mItemMan.Add(name, man);
					mCachedItemLst.Add(man);
				}
				man.AddItem(releaseItem);
				CachedCount++;
			}
			else
			{
				AddEffect(result);
			}
			return result;
		}

		public void CacheEffect(string name, long usemask)
		{
			bool flag = false;
			UECachedItemMan cachedItemMan = GetCachedItemMan(name);
			if (cachedItemMan != null)
			{
				UECachedItem cachedItem = cachedItemMan.GetCachedItem(usemask);
				if (cachedItem != null && cachedItem.InUse)
				{
					UEEffect data = cachedItem.GetData();
					if (data != null)
					{
						Transform parent = ((!(null == UEEngineRoot.EffectMan.PoolManObj)) ? UEEngineRoot.EffectMan.PoolManObj.transform : null);
						data.Reset(parent);
					}
					cachedItem.InUse = false;
					flag = true;
				}
			}
			if (!flag)
			{
				DelEffect(usemask);
			}
		}

		public void OnLeaveScene()
		{
			int num = 0;
			for (int i = 0; i < mCachedItemLst.Count; i++)
			{
				num += mCachedItemLst[i].OnLeaveScene();
			}
			CachedCount = num;
		}

		public void CleaningUpMemory(bool CleanAll = false)
		{
			for (int i = 0; i < mEffectLst.Count; i++)
			{
				mEffectLst[i].Destroy();
			}
			mEffectLst.Clear();
			for (int j = 0; j < mReleaseLst.Count; j++)
			{
				UEEffect data = mReleaseLst[j].GetData();
				if (data != null)
				{
					data.Destroy();
				}
			}
			mReleaseLst.Clear();
			int num = 0;
			for (int k = 0; k < mCachedItemLst.Count; k++)
			{
				num += mCachedItemLst[k].CleaningUpMemory(CleanAll);
			}
			CachedCount = num;
		}

		public void Destroy()
		{
			Release();
			if (null != PoolManObj)
			{
				if (UEEngineRoot.IsEditor)
				{
					UEGameObjectUtil.Destroy(PoolManObj);
				}
				else
				{
					UEGameObjectUtil.Destroy(PoolManObj);
				}
			}
			PoolManObj = null;
		}

		public void Release()
		{
			CachedCount = 0;
			for (int i = 0; i < mEffectLst.Count; i++)
			{
				mEffectLst[i].Destroy();
			}
			mEffectLst.Clear();
			for (int j = 0; j < mReleaseLst.Count; j++)
			{
				UEEffect data = mReleaseLst[j].GetData();
				if (data != null)
				{
					data.Destroy();
				}
			}
			mReleaseLst.Clear();
			mCachedItemLst.Clear();
			Dictionary<string, UECachedItemMan>.Enumerator enumerator = mItemMan.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Dictionary<long, UECachedItem> cachedItemMap = enumerator.Current.Value.CachedItemMap;
				Dictionary<long, UECachedItem>.Enumerator enumerator2 = cachedItemMap.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					UEEffect data2 = enumerator2.Current.Value.GetData();
					if (data2 != null)
					{
						data2.Destroy();
					}
				}
				cachedItemMap.Clear();
			}
			mItemMan.Clear();
		}

		public void Update()
		{
			Dictionary<string, UECachedItemMan>.Enumerator enumerator = mItemMan.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Update();
			}
			DestroyCachedItem();
		}

		public void AddEffect(object res)
		{
			UEEffect uEEffect = res as UEEffect;
			if (uEEffect != null)
			{
				uEEffect.AddUseMask();
				if (!mEffectLst.Contains(uEEffect))
				{
					mEffectLst.Add(uEEffect);
				}
			}
		}

		public bool DelEffect(long usemask)
		{
			for (int num = mEffectLst.Count - 1; num >= 0; num--)
			{
				if (mEffectLst[num].UseMask == usemask)
				{
					mEffectLst[num].Destroy();
					mEffectLst.RemoveAt(num);
					return true;
				}
			}
			return false;
		}

		public bool RemoveUnUsedItem()
		{
			if (mCachedItemLst.Count == 0)
			{
				return false;
			}
			mCachedItemLst.Sort(UECachedItemMan.SortByTime);
			UECachedItem uECachedItem = null;
			for (int i = 0; i < mCachedItemLst.Count; i++)
			{
				uECachedItem = mCachedItemLst[i].ReleaseItemData();
				if (uECachedItem != null)
				{
					break;
				}
			}
			if (uECachedItem != null)
			{
				CachedCount--;
				mReleaseLst.Add(uECachedItem);
				return true;
			}
			return false;
		}

		private void RemoveEmptyCache()
		{
			for (int num = mCachedItemLst.Count - 1; num >= 0; num--)
			{
				if (mCachedItemLst[num].GetCount() == 0)
				{
					mItemMan.Remove(mCachedItemLst[num].DataName);
					mCachedItemLst.RemoveAt(num);
				}
			}
		}

		protected UECachedItem GetReleaseItem(string name)
		{
			UECachedItem result = null;
			for (int i = 0; i < mReleaseLst.Count; i++)
			{
				if (name == mReleaseLst[i].DataName)
				{
					result = mReleaseLst[i];
					mReleaseLst.RemoveAt(i);
					break;
				}
			}
			return result;
		}

		protected void DestroyCachedItem()
		{
			if (mDestroyTime == 0f)
			{
				mDestroyTime = Time.realtimeSinceStartup;
			}
			if (Time.realtimeSinceStartup - mDestroyTime < ReleaseDelayTime)
			{
				return;
			}
			mDestroyTime = Time.realtimeSinceStartup;
			if (mReleaseLst.Count != 0)
			{
				UEEffect data = mReleaseLst[0].GetData();
				if (data != null)
				{
					data.Destroy();
				}
				mReleaseLst.RemoveAt(0);
			}
		}

		public int GetCount()
		{
			int num = 0;
			Dictionary<string, UECachedItemMan>.Enumerator enumerator = mItemMan.GetEnumerator();
			while (enumerator.MoveNext())
			{
				num += enumerator.Current.Value.GetCount();
			}
			return num;
		}

		protected UECachedItemMan GetCachedItemMan(string name)
		{
			UECachedItemMan value = null;
			mItemMan.TryGetValue(name, out value);
			return value;
		}

		internal void SaveItem(UETextFile fs)
		{
			if (fs == null)
			{
				return;
			}
			for (int i = 0; i < mCachedItemLst.Count; i++)
			{
				string text = "id: " + i + "---";
				text += mCachedItemLst[i].DataName;
				for (int j = 0; j < mCachedItemLst[i].CachedLst.Count; j++)
				{
					string text2 = ((mCachedItemLst[i].CachedLst[j].Effect == null) ? "null" : mCachedItemLst[i].CachedLst[j].Effect.GUID.ToString());
					string text3 = text;
					text = text3 + " " + j.ToString() + " : " + text2 + " inuse: " + mCachedItemLst[i].CachedLst[j].InUse;
				}
				fs.WriteLine(text);
			}
		}
	}
}
