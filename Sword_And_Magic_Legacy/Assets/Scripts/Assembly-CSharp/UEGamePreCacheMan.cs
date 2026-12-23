using System;
using System.Collections.Generic;

public class UEGamePreCacheMan
{
	public Action OnPreCached { get; set; }

	public Dictionary<int, PreCacheInfo> DicCacheInfo { get; set; }

	private int Count { get; set; }

	public bool IsMonsterInLst(int tid)
	{
		if (DicCacheInfo == null)
		{
			return false;
		}
		PreCacheInfo value = null;
		if (DicCacheInfo.TryGetValue(1, out value))
		{
			for (int i = 0; i < value.LstCache.Count; i++)
			{
				if (value.LstCache[i].IsMonsterInLst(tid))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void Reset()
	{
		if (DicCacheInfo != null)
		{
			DicCacheInfo.Clear();
		}
		Count = 0;
	}

	public void PreCache(GAME_PRECACHE_DEFINE define)
	{
		Count = 0;
		PreCacheInfo value = null;
		if (DicCacheInfo.TryGetValue((int)define, out value))
		{
			for (int i = 0; i < value.LstCache.Count; i++)
			{
				value.LstCache[i].BeginCache();
			}
		}
	}

	public void Release()
	{
		Dictionary<int, PreCacheInfo>.Enumerator enumerator = DicCacheInfo.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Key != 1)
			{
				PreCacheInfo value = enumerator.Current.Value;
				for (int i = 0; i < value.LstCache.Count; i++)
				{
					value.LstCache[i].Reset();
				}
			}
		}
	}
}
