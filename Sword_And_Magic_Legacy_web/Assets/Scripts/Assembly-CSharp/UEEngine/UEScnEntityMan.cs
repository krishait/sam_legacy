using System.Collections.Generic;
using UEPlatform;
using UnityEngine;

namespace UEEngine
{
	public class UEScnEntityMan
	{
		public static float DELTA_CREATE_TIME = 0.1f;

		private Dictionary<long, UEEntity> mEntityDic = new Dictionary<long, UEEntity>();

		private List<UEEntity> mEntityLst = new List<UEEntity>();

		private List<UEEntity> mAddLst = new List<UEEntity>();

		private List<UEEntity> mDelLst = new List<UEEntity>();

		private List<UEEntity> mPreCacheLst = new List<UEEntity>();

		private UEScene mScene;

		private float mLoadTime;

		private float mDelayTime;

		public UEScnEntityMan(UEScene scn)
		{
			mScene = scn;
			mDelayTime = DELTA_CREATE_TIME;
			if (Platform.DelayTimeToCreate > 0f)
			{
				mDelayTime = Platform.DelayTimeToCreate;
			}
		}

		public Dictionary<long, UEEntity> GetEntityDic()
		{
			return mEntityDic;
		}

		public List<UEEntity> GetAddlst()
		{
			return mAddLst;
		}

		public List<UEEntity> GetDelLst()
		{
			return mDelLst;
		}

		public List<UEEntity> GetPreCacheLst()
		{
			return mPreCacheLst;
		}

		internal bool IsInAddLst(long id)
		{
			for (int i = 0; i < mAddLst.Count; i++)
			{
				if (mAddLst[i].ID == id)
				{
					return true;
				}
			}
			return false;
		}

		internal bool IsInPreCacheLst(long id)
		{
			for (int i = 0; i < mPreCacheLst.Count; i++)
			{
				if (mPreCacheLst[i].ID == id)
				{
					return true;
				}
			}
			return false;
		}

		internal bool IsEntityInContainer(long id)
		{
			if (IsInAddLst(id))
			{
				return true;
			}
			UEEntity value = null;
			mEntityDic.TryGetValue(id, out value);
			if (value == null)
			{
				return false;
			}
			if (value.LoadType == UEENTITY_LOAD_TYPE.WAITING_DELETE)
			{
				return false;
			}
			return true;
		}

		internal void AddEntityToPreCache(UEEntity obj)
		{
			if (obj != null && !IsInPreCacheLst(obj.ID))
			{
				mPreCacheLst.Add(obj);
			}
		}

		internal void AddEntity(UEEntity obj)
		{
			if (obj != null && !IsInAddLst(obj.ID))
			{
				mAddLst.Add(obj);
			}
		}

		internal void RemovePreCacheEntity(long id)
		{
			for (int i = 0; i < mPreCacheLst.Count; i++)
			{
				if (mPreCacheLst[i].ID == id)
				{
					mPreCacheLst[i].Parent = null;
					mPreCacheLst[i].Visible = false;
					mDelLst.Add(mPreCacheLst[i]);
					mPreCacheLst.RemoveAt(i);
					break;
				}
			}
		}

		internal void RemoveEntity(long id)
		{
			if (id == 0)
			{
				return;
			}
			for (int i = 0; i < mAddLst.Count; i++)
			{
				if (mAddLst[i].ID == id)
				{
					mAddLst[i].SetDestroyState();
					mDelLst.Add(mAddLst[i]);
					mAddLst.RemoveAt(i);
					return;
				}
			}
			if (mEntityDic.ContainsKey(id))
			{
				mEntityDic[id].SetDestroyState();
			}
		}

		internal void RemoveEntity(UEEntity entity)
		{
			if (entity != null)
			{
				RemoveEntity(entity.ID);
			}
		}

		internal UEEntity GetEntityByID(long id)
		{
			for (int i = 0; i < mAddLst.Count; i++)
			{
				if (mAddLst[i].ID == id)
				{
					return mAddLst[i];
				}
			}
			UEEntity value;
			mEntityDic.TryGetValue(id, out value);
			if (value != null && value.LoadType == UEENTITY_LOAD_TYPE.WAITING_DELETE)
			{
				return null;
			}
			return value;
		}

		internal void Update()
		{
			if (mPreCacheLst.Count == 0 && mEntityDic.Count == 0 && mAddLst.Count == 0 && mDelLst.Count == 0)
			{
				return;
			}
			for (int i = 0; i < mPreCacheLst.Count; i++)
			{
				mPreCacheLst[i].Update();
			}
			Dictionary<long, UEEntity>.Enumerator enumerator = mEntityDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.LoadType == UEENTITY_LOAD_TYPE.WAITING_DELETE)
				{
					mDelLst.Add(enumerator.Current.Value);
				}
				else
				{
					enumerator.Current.Value.Update();
				}
			}
			LoadEntity();
			for (int j = 0; j < mDelLst.Count; j++)
			{
				if (mDelLst[j].LoadType != UEENTITY_LOAD_TYPE.DELETE)
				{
					mEntityDic.Remove(mDelLst[j].ID);
					mDelLst[j].LoadType = UEENTITY_LOAD_TYPE.DELETE;
				}
			}
			if (mDelLst.Count > 0)
			{
				UEEntity uEEntity = mDelLst[0];
				mDelLst.RemoveAt(0);
				uEEntity.Destroy();
			}
		}

		internal void LateUpdate()
		{
			Dictionary<long, UEEntity>.Enumerator enumerator = mEntityDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.LateUpdate();
			}
		}

		internal void Release()
		{
			for (int i = 0; i < mPreCacheLst.Count; i++)
			{
				mPreCacheLst[i].Destroy();
			}
			mPreCacheLst.Clear();
			for (int j = 0; j < mAddLst.Count; j++)
			{
				mAddLst[j].Destroy();
			}
			mAddLst.Clear();
			Dictionary<long, UEEntity>.Enumerator enumerator = mEntityDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Destroy();
			}
			mEntityDic.Clear();
			for (int k = 0; k < mDelLst.Count; k++)
			{
				mDelLst[k].Destroy();
			}
			mDelLst.Clear();
		}

		internal void ReleaseDelEntity()
		{
			for (int i = 0; i < mPreCacheLst.Count; i++)
			{
				mPreCacheLst[i].Destroy();
			}
			mPreCacheLst.Clear();
			for (int j = 0; j < mDelLst.Count; j++)
			{
				mDelLst[j].Destroy();
			}
			mDelLst.Clear();
		}

		private void LoadEntity()
		{
			if (mLoadTime == 0f)
			{
				mLoadTime = Time.realtimeSinceStartup;
			}
			float num = 0f;
			for (int i = 0; i < mAddLst.Count; i++)
			{
				if (mAddLst[i].LoadType == UEENTITY_LOAD_TYPE.WAITING)
				{
					continue;
				}
				if (mAddLst[i].LoadType == UEENTITY_LOAD_TYPE.LOADING_NO_WAITING)
				{
					UEEntity uEEntity = mAddLst[i];
					mAddLst.RemoveAt(i);
					mEntityDic.Add(uEEntity.ID, uEEntity);
					uEEntity.Load();
					continue;
				}
				num = Time.realtimeSinceStartup - mLoadTime;
				if (num >= mDelayTime)
				{
					UEEntity uEEntity2 = mAddLst[i];
					mAddLst.RemoveAt(i);
					mEntityDic.Add(uEEntity2.ID, uEEntity2);
					uEEntity2.Load();
					mLoadTime = Time.realtimeSinceStartup;
				}
			}
		}
	}
}
