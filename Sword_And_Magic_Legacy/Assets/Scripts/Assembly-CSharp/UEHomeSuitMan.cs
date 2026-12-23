using System.Collections.Generic;
using System.Linq;

public class UEHomeSuitMan
{
	public class HomeSuitShowInfo
	{
		public uint Tid;

		public string SuitName;

		public int currentUsingCount;

		public int AllCount;

		public int livableNum;
	}

	private Dictionary<uint, Dictionary<uint, bool>> allSuits = new Dictionary<uint, Dictionary<uint, bool>>();

	public bool Init()
	{
		ResetSetSuitList();
		return true;
	}

	public void Tick(uint delTime)
	{
	}

	public void ResetSetSuitList()
	{
		List<UIDataHomeFurnitureSuit> lstHomeFurnitureSuit = UIDataUtil.GetLstHomeFurnitureSuit();
		if (lstHomeFurnitureSuit == null)
		{
			return;
		}
		allSuits.Clear();
		for (int i = 0; i < lstHomeFurnitureSuit.Count; i++)
		{
			uint suitTid = lstHomeFurnitureSuit[i].suitTid;
			FURNITURE_SUITE_CONFIG homeFurnitureSuitConfig = UEDataUtil.GetHomeFurnitureSuitConfig(suitTid);
			if (homeFurnitureSuitConfig == null)
			{
				continue;
			}
			Dictionary<uint, bool> dictionary = new Dictionary<uint, bool>();
			for (int j = 0; j < homeFurnitureSuitConfig.furniture_id.Length; j++)
			{
				uint num = homeFurnitureSuitConfig.furniture_id[j];
				if (num != 0)
				{
					dictionary.Add(num, false);
				}
			}
			allSuits.Add(suitTid, dictionary);
		}
	}

	public void SetAllFurnitureNotInUse()
	{
		if (allSuits == null)
		{
			return;
		}
		List<UIDataHomeFurnitureSuit> lstHomeFurnitureSuit = UIDataUtil.GetLstHomeFurnitureSuit();
		if (lstHomeFurnitureSuit == null)
		{
			return;
		}
		for (int i = 0; i < lstHomeFurnitureSuit.Count; i++)
		{
			uint suitTid = lstHomeFurnitureSuit[i].suitTid;
			if (!allSuits.ContainsKey(suitTid) || allSuits[suitTid] == null)
			{
				continue;
			}
			FURNITURE_SUITE_CONFIG homeFurnitureSuitConfig = UEDataUtil.GetHomeFurnitureSuitConfig(suitTid);
			if (homeFurnitureSuitConfig == null)
			{
				continue;
			}
			for (int j = 0; j < homeFurnitureSuitConfig.furniture_id.Length; j++)
			{
				uint num = homeFurnitureSuitConfig.furniture_id[j];
				if (num != 0 && allSuits[suitTid].ContainsKey(num))
				{
					allSuits[suitTid][num] = false;
				}
			}
		}
	}

	public void SetSuitListWithAllFurnitureInUse()
	{
		SetAllFurnitureNotInUse();
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan == null)
		{
			return;
		}
		List<uint> haveBuyFurnitureTid = furnitureMan.GetHaveBuyFurnitureTid();
		for (int i = 0; i < haveBuyFurnitureTid.Count; i++)
		{
			Dictionary<uint, Dictionary<uint, bool>>.Enumerator enumerator = allSuits.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Dictionary<uint, bool> value = enumerator.Current.Value;
				if (value != null && value.ContainsKey(haveBuyFurnitureTid[i]))
				{
					value[haveBuyFurnitureTid[i]] = true;
				}
			}
		}
	}

	public uint GetSuitTidByFurnitureId(uint FurnitureId)
	{
		Dictionary<uint, Dictionary<uint, bool>>.Enumerator enumerator = allSuits.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Dictionary<uint, bool> value = enumerator.Current.Value;
			if (value != null && value.ContainsKey(FurnitureId) && value[FurnitureId])
			{
				return enumerator.Current.Key;
			}
		}
		return 0u;
	}

	public string GetSuitStyleNameByFurnitureId(uint FurnitureId)
	{
		string result = string.Empty;
		uint suitTidByFurnitureId = GetSuitTidByFurnitureId(FurnitureId);
		FURNITURE_SUITE_CONFIG homeFurnitureSuitConfig = UEDataUtil.GetHomeFurnitureSuitConfig(suitTidByFurnitureId);
		if (homeFurnitureSuitConfig != null && UEGlobal.GetDataMan() != null)
		{
			result = UEGlobal.GetDataMan().GetTextByID((uint)homeFurnitureSuitConfig.suite_name);
		}
		return result;
	}

	private HomeSuitShowInfo GetSuitInfoBySuitId(uint suitTid)
	{
		HomeSuitShowInfo homeSuitShowInfo = new HomeSuitShowInfo();
		FURNITURE_SUITE_CONFIG homeFurnitureSuitConfig = UEDataUtil.GetHomeFurnitureSuitConfig(suitTid);
		if (UEGlobal.GetDataMan() == null || homeFurnitureSuitConfig == null)
		{
			return homeSuitShowInfo;
		}
		homeSuitShowInfo.Tid = suitTid;
		homeSuitShowInfo.SuitName = UEGlobal.GetDataMan().GetTextByID((uint)homeFurnitureSuitConfig.style_name);
		if (allSuits.ContainsKey(suitTid))
		{
			Dictionary<uint, bool> dictionary = allSuits[suitTid];
			if (dictionary != null)
			{
				homeSuitShowInfo.AllCount = dictionary.Count;
				int num = 0;
				Dictionary<uint, bool>.Enumerator enumerator = dictionary.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value)
					{
						num++;
					}
				}
				homeSuitShowInfo.currentUsingCount = num;
				if (num >= 1)
				{
					homeSuitShowInfo.livableNum = (int)homeFurnitureSuitConfig.addon_livable[num - 1];
				}
			}
		}
		return homeSuitShowInfo;
	}

	public List<HomeSuitShowInfo> GetHomelivableShowList()
	{
		List<HomeSuitShowInfo> list = new List<HomeSuitShowInfo>();
		List<uint> list2 = allSuits.Keys.ToList();
		for (int i = 0; i < allSuits.Count; i++)
		{
			if (list2[i] != 0)
			{
				HomeSuitShowInfo suitInfoBySuitId = GetSuitInfoBySuitId(list2[i]);
				if (suitInfoBySuitId.livableNum > 0)
				{
					list.Add(suitInfoBySuitId);
				}
			}
		}
		return list;
	}
}
