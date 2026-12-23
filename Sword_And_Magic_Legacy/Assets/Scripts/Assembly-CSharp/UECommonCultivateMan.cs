using System.Collections.Generic;

public class UECommonCultivateMan
{
	private Dictionary<int, UECommonCultivate> mCommonCultivateDic;

	private List<UIDataCommonCultivateStorage> mCommonCultivateStroageLst;

	private List<UIDataCommonCultivatePackage> mCommonCultivatePackageLst;

	// Claude: Animus (general growth library 23201) activation, see UEC2SCmd.ActiveGeneralGrowth
	public const uint ANIMUS_STORAGE_ID = 23201u;

	public uint HostActiveLib { get; private set; }

	public uint HostActivePack { get; private set; }

	public void SetHostActive(uint libId, uint packId)
	{
		HostActiveLib = ((packId != 0) ? libId : 0u);
		HostActivePack = packId;
	}

	// weapon essence shown for an Animus package (0 if none)
	public static uint GetAnimusWeaponId(uint packId)
	{
		if (packId == 0)
		{
			return 0u;
		}
		List<UIDataCommonCultivatePackage> lstCommonCultivatePackage = UIDataUtil.GetLstCommonCultivatePackage();
		if (lstCommonCultivatePackage == null)
		{
			return 0u;
		}
		for (int i = 0; i < lstCommonCultivatePackage.Count; i++)
		{
			UIDataCommonCultivatePackage uIDataCommonCultivatePackage = lstCommonCultivatePackage[i];
			if (uIDataCommonCultivatePackage != null && uIDataCommonCultivatePackage.packageId == packId && uIDataCommonCultivatePackage.storageId == ANIMUS_STORAGE_ID)
			{
				return (uint)uIDataCommonCultivatePackage.weaponId;
			}
		}
		return 0u;
	}

	public bool Init()
	{
		mCommonCultivateStroageLst = UIDataUtil.GetLstCommonCultivateStorage();
		mCommonCultivatePackageLst = UIDataUtil.GetLstCommonCultivatePackage();
		InitCultivateDic();
		return true;
	}

	private void InitCultivateDic()
	{
		mCommonCultivateDic = new Dictionary<int, UECommonCultivate>();
		if (mCommonCultivateStroageLst == null)
		{
			return;
		}
		for (int i = 0; i < 11; i++)
		{
			if (i < mCommonCultivateStroageLst.Count && mCommonCultivateStroageLst[i] != null && mCommonCultivateStroageLst[i].storageConfigId != 0)
			{
				COMMON_CULTIVATE_STORAGE_CONFIG commonCultivateStorageConfig = UEDataUtil.GetCommonCultivateStorageConfig(mCommonCultivateStroageLst[i].storageConfigId);
				if (commonCultivateStorageConfig != null)
				{
					UECommonCultivate value = new UECommonCultivate(this, commonCultivateStorageConfig, (UECommonCultivateDef.CultivateStorageType)i, mCommonCultivateStroageLst[i]);
					mCommonCultivateDic.Add(i, value);
				}
			}
		}
	}

	public UECommonCultivate GetCommonCultivate(UECommonCultivateDef.CultivateStorageType storageType)
	{
		if (mCommonCultivateDic == null)
		{
			return null;
		}
		UECommonCultivate value = null;
		mCommonCultivateDic.TryGetValue((int)storageType, out value);
		return value;
	}

	public uint GetCommonCultivateStorageId(UECommonCultivateDef.CultivateStorageType storageType)
	{
		if (mCommonCultivateStroageLst == null)
		{
			return 0u;
		}
		if (storageType > UECommonCultivateDef.CultivateStorageType.COUNT)
		{
			return 0u;
		}
		if (mCommonCultivateStroageLst[(int)storageType] != null)
		{
			return mCommonCultivateStroageLst[(int)storageType].storageConfigId;
		}
		return 0u;
	}

	public List<UIDataCommonCultivatePackage> GetCultivatePacageLst(UECommonCultivateDef.CultivateStorageType storageType)
	{
		List<UIDataCommonCultivatePackage> list = new List<UIDataCommonCultivatePackage>();
		for (int i = 0; i < mCommonCultivatePackageLst.Count; i++)
		{
			if (mCommonCultivatePackageLst[i].storageId == mCommonCultivateStroageLst[(int)storageType].storageConfigId)
			{
				list.Add(mCommonCultivatePackageLst[i]);
			}
		}
		return list;
	}

	public UECommonCultivate GetCommonCultivate(uint tid)
	{
		if (tid == 0)
		{
			return null;
		}
		if (mCommonCultivateStroageLst == null)
		{
			return null;
		}
		for (int i = 0; i < mCommonCultivateStroageLst.Count; i++)
		{
			if (mCommonCultivateStroageLst[i].storageConfigId == tid)
			{
				return GetCommonCultivate((UECommonCultivateDef.CultivateStorageType)i);
			}
		}
		return null;
	}

	public void OnReceiveServerInfo(UEGSS2CGeneralGrowthInfo info)
	{
		if (info == null || info.lib_num <= 0)
		{
			return;
		}
		for (int i = 0; i < info.lib_num; i++)
		{
			UECommonCultivate commonCultivate = GetCommonCultivate(info.libs[i].lib_id);
			if (commonCultivate != null)
			{
				commonCultivate.OnReceiveServerInfo(info.libs[i]);
			}
		}
	}

	public void OnReceiveServerInfo(uint storageId, uint cultivateId, byte stage, short blessing, short[] train)
	{
		if (storageId != 0 && cultivateId != 0)
		{
			UECommonCultivate commonCultivate = GetCommonCultivate(storageId);
			if (commonCultivate != null)
			{
				commonCultivate.OnReceiveServerInfo(cultivateId, stage, blessing, train);
			}
		}
	}

	public void Release()
	{
		mCommonCultivateDic = null;
	}
}
