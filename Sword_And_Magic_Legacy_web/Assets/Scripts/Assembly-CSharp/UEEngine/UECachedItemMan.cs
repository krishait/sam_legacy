using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UECachedItemMan
	{
		protected Dictionary<long, UECachedItem> mCachedItemMap = new Dictionary<long, UECachedItem>();

		protected List<UECachedItem> mCachedLst = new List<UECachedItem>();

		public float AccessTime { get; set; }

		public Dictionary<long, UECachedItem> CachedItemMap
		{
			get
			{
				return mCachedItemMap;
			}
		}

		public string DataName { get; set; }

		public List<UECachedItem> CachedLst
		{
			get
			{
				return mCachedLst;
			}
		}

		public UECachedItemMan(string name)
		{
			DataName = name;
		}

		public int GetCount()
		{
			return mCachedItemMap.Count;
		}

		public void PreCacheItem()
		{
		}

		public void AddItem(UECachedItem item)
		{
			SetSceneStayIfHasGameStay(item);
			item.InUse = true;
			item.LastAccess++;
			long key = item.AddUseMask();
			mCachedItemMap.Add(key, item);
			mCachedLst.Add(item);
			AccessTime = Time.realtimeSinceStartup;
		}

		public void AddItem<T>(string name, T itemdata)
		{
			UECachedItem uECachedItem = new UECachedItem();
			uECachedItem.SetData(itemdata);
			uECachedItem.DataName = name;
			SetSceneStayIfHasGameStay(uECachedItem);
			uECachedItem.InUse = true;
			uECachedItem.LastAccess++;
			long key = uECachedItem.AddUseMask();
			mCachedItemMap.Add(key, uECachedItem);
			mCachedLst.Add(uECachedItem);
			AccessTime = Time.realtimeSinceStartup;
		}

		public UEEffect GetItemData()
		{
			if (mCachedLst.Count == 0)
			{
				return null;
			}
			return mCachedLst[0].GetData();
		}

		public UEEffect TouchItemData()
		{
			UECachedItem uECachedItem = null;
			Dictionary<long, UECachedItem>.Enumerator enumerator = mCachedItemMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.Value.InUse)
				{
					uECachedItem = enumerator.Current.Value;
					break;
				}
			}
			if (uECachedItem != null)
			{
				mCachedItemMap.Remove(uECachedItem.GetUseMask());
				uECachedItem.InUse = true;
				long key = uECachedItem.AddUseMask();
				AccessTime = Time.realtimeSinceStartup;
				mCachedItemMap.Add(key, uECachedItem);
				return uECachedItem.GetData();
			}
			return null;
		}

		public UECachedItem ReleaseItemData()
		{
			if (mCachedLst.Count == 0)
			{
				return null;
			}
			mCachedLst.Sort(UECachedItem.SortByNum);
			UECachedItem uECachedItem = null;
			for (int i = 0; i < mCachedLst.Count; i++)
			{
				if (mCachedLst[i].CanRelease())
				{
					uECachedItem = mCachedLst[i];
					mCachedLst.RemoveAt(i);
					break;
				}
			}
			if (uECachedItem != null)
			{
				uECachedItem.ReleaseAccess();
				mCachedItemMap.Remove(uECachedItem.GetUseMask());
			}
			return uECachedItem;
		}

		public int OnLeaveScene()
		{
			int num = 0;
			if (mCachedLst.Count == 0)
			{
				return num;
			}
			int num2 = 0;
			long num3 = -1L;
			for (int num4 = mCachedLst.Count - 1; num4 >= 0; num4--)
			{
				if (!mCachedLst[num4].OnLeaveScene())
				{
					if (num2 >= 1 && mCachedLst[num4].CanRelease())
					{
						num3 = mCachedLst[num4].GetUseMask();
						mCachedLst[num4].ReleaseItem();
						mCachedItemMap.Remove(num3);
						mCachedLst.RemoveAt(num4);
					}
					else
					{
						num2++;
						num++;
					}
				}
			}
			return num;
		}

		public int CleaningUpMemory(bool CleanAll = false)
		{
			int num = 0;
			for (int num2 = mCachedLst.Count - 1; num2 >= 0; num2--)
			{
				if (mCachedLst[num2].InUse)
				{
					num++;
				}
				else if (CleanAll)
				{
					mCachedLst[num2].ReleaseItem();
					mCachedItemMap.Remove(mCachedLst[num2].GetUseMask());
					mCachedLst.RemoveAt(num2);
				}
				else if (mCachedLst[num2].CanRelease())
				{
					mCachedLst[num2].ReleaseItem();
					mCachedItemMap.Remove(mCachedLst[num2].GetUseMask());
					mCachedLst.RemoveAt(num2);
				}
				else
				{
					num++;
				}
			}
			return num;
		}

		public UECachedItem GetCachedItem(long usemask)
		{
			UECachedItem value;
			mCachedItemMap.TryGetValue(usemask, out value);
			return value;
		}

		public void Update()
		{
			Dictionary<long, UECachedItem>.Enumerator enumerator = mCachedItemMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEEffect data = enumerator.Current.Value.GetData();
				if (data != null)
				{
					data.Update();
				}
			}
		}

		private void SetSceneStayIfHasGameStay(UECachedItem item)
		{
			if (item != null && item.Effect != null && item.Effect.StayType == ASSET_STAY_TYPE.GAME_LIFE && HasCachedItemInGameStay())
			{
				item.Effect.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
			}
		}

		private bool HasCachedItemInGameStay()
		{
			for (int i = 0; i < mCachedLst.Count; i++)
			{
				if (mCachedLst[i].IsGameStay())
				{
					return true;
				}
			}
			return false;
		}

		public static int SortByTime(UECachedItemMan left, UECachedItemMan right)
		{
			if (left.AccessTime < right.AccessTime)
			{
				return -1;
			}
			if (left.AccessTime == right.AccessTime)
			{
				return 0;
			}
			return 1;
		}
	}
}
