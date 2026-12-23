using System.Collections.Generic;
using UEEngine;

public class UEHomeFunitureUpgradeMan
{
	private Dictionary<uint, List<uint>> allUpgradeDic = new Dictionary<uint, List<uint>>();

	public bool Init()
	{
		ResetAllUpgradeDic();
		return true;
	}

	public void ResetAllUpgradeDic()
	{
		allUpgradeDic.Clear();
		List<UIDataHomeFurnitureUpgrade> lstHomeFurnitureUpgrade = UIDataUtil.GetLstHomeFurnitureUpgrade();
		if (lstHomeFurnitureUpgrade == null)
		{
			return;
		}
		for (int i = 0; i < lstHomeFurnitureUpgrade.Count; i++)
		{
			uint upgradeTid = lstHomeFurnitureUpgrade[i].upgradeTid;
			List<uint> list = new List<uint>();
			FURNITURE_UPGRADE_CONFIG homeFurnitureUpGradeConfig = UEDataUtil.GetHomeFurnitureUpGradeConfig(upgradeTid);
			if (homeFurnitureUpGradeConfig != null && homeFurnitureUpGradeConfig.mconfig != null)
			{
				for (int j = 0; j < homeFurnitureUpGradeConfig.mconfig.Length; j++)
				{
					DATA_TYPE dt;
					FURNITURE_CONFIG fURNITURE_CONFIG = UEGlobal.GetDataMan().GetData(homeFurnitureUpGradeConfig.mconfig[j].furniture, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
					if (fURNITURE_CONFIG != null)
					{
						if ((UEGlobal.GetHomelandMan().GetHouseTypeMask((UEHouseType)j) & fURNITURE_CONFIG.home_type) > 0)
						{
							list.Add(homeFurnitureUpGradeConfig.mconfig[j].furniture);
							continue;
						}
						UELogMan.LogError("家具Tid:" + homeFurnitureUpGradeConfig.mconfig[j].furniture + "不支持升级模板Tid:" + homeFurnitureUpGradeConfig.id + "的" + (j + 1) + "档房屋");
					}
				}
			}
			allUpgradeDic.Add(upgradeTid, list);
		}
	}

	public FURNITURE_UPGRADE_CONFIG GetUpgradeConfigByFurnitureTid(uint FurnitureTid)
	{
		Dictionary<uint, List<uint>>.Enumerator enumerator = allUpgradeDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			uint key = enumerator.Current.Key;
			List<uint> value = enumerator.Current.Value;
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i] == FurnitureTid)
				{
					return UEDataUtil.GetHomeFurnitureUpGradeConfig(key);
				}
			}
		}
		return null;
	}

	public uint GetOldFurnitureId(uint Furniture)
	{
		uint result = 0u;
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		FURNITURE_UPGRADE_CONFIG upgradeConfigByFurnitureTid = GetUpgradeConfigByFurnitureTid(Furniture);
		if (homelandMan != null && homelandMan.Furnitures != null && upgradeConfigByFurnitureTid != null && upgradeConfigByFurnitureTid.mconfig != null)
		{
			for (int i = 0; i < upgradeConfigByFurnitureTid.mconfig.Length; i++)
			{
				for (int j = 0; j < homelandMan.Furnitures.Count; j++)
				{
					if (upgradeConfigByFurnitureTid.mconfig[i].furniture == (uint)homelandMan.Furnitures[j].tid)
					{
						result = upgradeConfigByFurnitureTid.mconfig[i].furniture;
					}
				}
			}
		}
		return result;
	}

	public int GetFurnitureUpgradeLevel(uint Furniture)
	{
		int result = -1;
		FURNITURE_UPGRADE_CONFIG upgradeConfigByFurnitureTid = GetUpgradeConfigByFurnitureTid(Furniture);
		if (upgradeConfigByFurnitureTid != null && upgradeConfigByFurnitureTid.mconfig != null)
		{
			for (int i = 0; i < upgradeConfigByFurnitureTid.mconfig.Length; i++)
			{
				if (upgradeConfigByFurnitureTid.mconfig[i].furniture == Furniture)
				{
					result = i;
				}
			}
		}
		return result;
	}

	public FURNITURE_UPGRADE_CONFIG.UpgradeConfig GetUpgradeInfoByTid(uint Furniture)
	{
		FURNITURE_UPGRADE_CONFIG upgradeConfigByFurnitureTid = GetUpgradeConfigByFurnitureTid(Furniture);
		if (upgradeConfigByFurnitureTid != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null)
			{
				UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
				if (currentHouseXML != null && currentHouseXML.type < upgradeConfigByFurnitureTid.mconfig.Length && upgradeConfigByFurnitureTid.mconfig[currentHouseXML.type] != null)
				{
					return upgradeConfigByFurnitureTid.mconfig[currentHouseXML.type];
				}
			}
		}
		return null;
	}

	public uint GetUpgradeFurnitureIdByTid(uint Furniture)
	{
		uint result = 0u;
		FURNITURE_UPGRADE_CONFIG.UpgradeConfig upgradeInfoByTid = GetUpgradeInfoByTid(Furniture);
		if (upgradeInfoByTid != null)
		{
			result = upgradeInfoByTid.furniture;
		}
		return result;
	}

	private FURNITURE_UPGRADE_CONFIG.UpgradeConfig.FurnitureCost GetUpgradeCostByOldTid(uint oldFurniture)
	{
		FURNITURE_UPGRADE_CONFIG upgradeConfigByFurnitureTid = GetUpgradeConfigByFurnitureTid(oldFurniture);
		if (upgradeConfigByFurnitureTid != null && upgradeConfigByFurnitureTid.mconfig != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null)
			{
				UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
				if (currentHouseXML != null && currentHouseXML.type > 0 && currentHouseXML.type < upgradeConfigByFurnitureTid.mconfig.Length && upgradeConfigByFurnitureTid.mconfig[currentHouseXML.type] != null)
				{
					int furnitureUpgradeLevel = GetFurnitureUpgradeLevel(oldFurniture);
					if (furnitureUpgradeLevel >= 0 && upgradeConfigByFurnitureTid.mconfig[currentHouseXML.type].costLst.Length > furnitureUpgradeLevel)
					{
						return upgradeConfigByFurnitureTid.mconfig[currentHouseXML.type].costLst[furnitureUpgradeLevel];
					}
				}
			}
		}
		return null;
	}

	public FURNITURE_UPGRADE_CONFIG.UpgradeConfig.FurnitureCost GetUpgradeCost(uint newFurniture)
	{
		uint oldFurnitureId = GetOldFurnitureId(newFurniture);
		return GetUpgradeCostByOldTid(oldFurnitureId);
	}

	public bool isAnyOneCanUpgrade()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			Dictionary<int, Dictionary<int, List<uint>>> shopList = homelandMan.GetShopList(true);
			Dictionary<int, Dictionary<int, List<uint>>>.Enumerator enumerator = shopList.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value == null)
				{
					continue;
				}
				Dictionary<int, List<uint>> value = enumerator.Current.Value;
				Dictionary<int, List<uint>>.Enumerator enumerator2 = value.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.Value == null)
					{
						continue;
					}
					List<uint> value2 = enumerator2.Current.Value;
					for (int i = 0; i < value2.Count; i++)
					{
						if (CanUpgrade(value2[i]))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public bool CanUpgradeBase(uint Furniture)
	{
		uint oldFurnitureId = GetOldFurnitureId(Furniture);
		if (oldFurnitureId != 0)
		{
			int furnitureUpgradeLevel = GetFurnitureUpgradeLevel(oldFurnitureId);
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null)
			{
				UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
				if (currentHouseXML != null && currentHouseXML.type > 0 && currentHouseXML.type > furnitureUpgradeLevel && furnitureUpgradeLevel >= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CanUpgrade(uint furnitureTid, bool notify = false)
	{
		if (CanUpgradeBase(furnitureTid))
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (homelandMan == null || furnitureMan == null || homelandMan.GetCurrentHouseXML() == null || hostTreasure == null)
			{
				return false;
			}
			uint upgradeFurnitureIdByTid = GetUpgradeFurnitureIdByTid(furnitureTid);
			DataMan dataMan = UEGlobal.GetDataMan();
			if (dataMan != null)
			{
				DATA_TYPE dt;
				FURNITURE_CONFIG fURNITURE_CONFIG = dataMan.GetData(upgradeFurnitureIdByTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
				if (fURNITURE_CONFIG != null)
				{
					if ((homelandMan.GetCurrentHouseTypeMask() & fURNITURE_CONFIG.home_type) <= 0)
					{
						if (notify)
						{
							UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_UPGRADE_FORBID_HOUSE"));
						}
						return false;
					}
					if (UEHomeFurnitureMan.GetLogicType((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type) == FurnitureLogicType.SingleFixed && homelandMan.GetFurnitureNumByTid(upgradeFurnitureIdByTid)[0] > 0)
					{
						return false;
					}
					FURNITURE_UPGRADE_CONFIG.UpgradeConfig.FurnitureCost upgradeCost = GetUpgradeCost(upgradeFurnitureIdByTid);
					if (upgradeCost != null && upgradeCost.cost != null && UEGlobal.GetHostPackSet() != null)
					{
						for (int i = 0; i < upgradeCost.cost.Length; i++)
						{
							if (upgradeCost.cost[i].tid == 0)
							{
								continue;
							}
							int itemNum = UEGlobal.GetHostPackSet().GetItemNum(upgradeCost.cost[i].tid);
							if (itemNum < upgradeCost.cost[i].count)
							{
								if (notify)
								{
									UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_UPGRADE_ERR_ITEM"));
								}
								return false;
							}
						}
						return true;
					}
				}
			}
		}
		if (notify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_UPGRADE_ERR"));
		}
		return false;
	}
}
