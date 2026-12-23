using System.Collections.Generic;

public class UECommonCultivateUtil
{
	public static UECommonCultivateMan msCommonCultivateMan;

	public static bool GetCultivateCanShowRed(UECommonCultivateDef.CultivateStorageType storageType)
	{
		List<UECultivateInfo> cultivateInfos = GetCultivateInfos(storageType);
		if (cultivateInfos == null)
		{
			return false;
		}
		for (int i = 0; i < cultivateInfos.Count; i++)
		{
			if (cultivateInfos[i].CheckUnlock() || cultivateInfos[i].CheckBreak() || cultivateInfos[i].CheckUpgrade())
			{
				return true;
			}
		}
		return false;
	}

	public static bool GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType storageType, uint cultivateId, int displayType = 0)
	{
		List<UECultivateInfo> cultivateInfos = GetCultivateInfos(storageType);
		if (cultivateInfos == null)
		{
			return false;
		}
		for (int i = 0; i < cultivateInfos.Count; i++)
		{
			if (cultivateInfos[i].CultivateId == cultivateId && cultivateInfos[i].GetDisplayType() == displayType && (cultivateInfos[i].CheckUnlock() || cultivateInfos[i].CheckBreak() || cultivateInfos[i].CheckUpgrade()))
			{
				return true;
			}
		}
		return false;
	}

	public static List<UECultivateInfo> GetCultivateInfos(UECommonCultivateDef.CultivateStorageType storageType)
	{
		if (msCommonCultivateMan == null)
		{
			msCommonCultivateMan = UEGlobal.GetCommonCultivateMan();
		}
		if (msCommonCultivateMan == null)
		{
			return null;
		}
		UECommonCultivate commonCultivate = msCommonCultivateMan.GetCommonCultivate(storageType);
		if (commonCultivate == null)
		{
			return null;
		}
		if (!commonCultivate.IsOpen)
		{
			return null;
		}
		return commonCultivate.GetCultivateInfos();
	}

	public static UECultivateInfo GetCultivateInfo(uint cultivateId)
	{
		List<UECultivateInfo> list = null;
		for (int i = 0; i < 11; i++)
		{
			list = GetCultivateInfos((UECommonCultivateDef.CultivateStorageType)i);
			if (list == null)
			{
				continue;
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].CultivateId == cultivateId)
				{
					return list[j];
				}
			}
		}
		return null;
	}
}
