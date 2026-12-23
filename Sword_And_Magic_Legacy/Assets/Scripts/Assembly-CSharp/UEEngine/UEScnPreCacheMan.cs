using System;
using System.Collections.Generic;

namespace UEEngine
{
	public class UEScnPreCacheMan
	{
		public static bool NeedCache;

		private List<UEActorEntity> mLstEntity = new List<UEActorEntity>();

		public Action OnPreCached { get; set; }

		public List<UEPreCacheItem> LstCacheItem { get; set; }

		private int Count { get; set; }

		public UEScnPreCacheMan(Action OnLoaded)
		{
			LstCacheItem = new List<UEPreCacheItem>();
			OnPreCached = OnLoaded;
		}

		public void Reset()
		{
			for (int i = 0; i < LstCacheItem.Count; i++)
			{
				LstCacheItem[i].Reset();
			}
			LstCacheItem.Clear();
			Count = 0;
		}

		public void SetLstItem(List<UEPreCacheItem> lst)
		{
			Reset();
			if (lst != null)
			{
				for (int i = 0; i < lst.Count; i++)
				{
					UEPreCacheItem uEPreCacheItem = new UEPreCacheItem(lst[i].PathName, lst[i].PreCacheType, lst[i].StayType, lst[i].Priority);
					uEPreCacheItem.ScnParent = this;
					LstCacheItem.Add(uEPreCacheItem);
				}
			}
		}

		public void PreCache()
		{
			Count = 0;
			for (int i = 0; i < LstCacheItem.Count; i++)
			{
				if (!LstCacheItem[i].BeginCache())
				{
					Count++;
				}
			}
			if (Count == 0 && OnPreCached != null)
			{
				OnPreCached();
			}
		}

		public void DecCount()
		{
			Count--;
			if (0 >= Count && OnPreCached != null)
			{
				OnPreCached();
			}
		}
	}
}
