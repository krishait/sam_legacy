using System.Collections.Generic;

public class UECommonCultivate
{
	public bool IsOpen;

	public bool IsOpenSort;

	private UECommonCultivateDef.CultivateStorageType mCultivateStorageType;

	private UIDataCommonCultivateStorage mUIDataCommonCultivateStorage;

	private List<UECultivateInfo> mCultivateInfos;

	private UECommonCultivateMan mCommonCultivateMan;

	private COMMON_CULTIVATE_STORAGE_CONFIG mCommonCultivateStorageConfig;

	private List<UIDataCommonCultivatePackage> mCultivatePackageLst;

	public UECommonCultivate(UECommonCultivateMan commonCultivateMan, COMMON_CULTIVATE_STORAGE_CONFIG storageConfig, UECommonCultivateDef.CultivateStorageType storageId, UIDataCommonCultivateStorage uidata)
	{
		mCommonCultivateMan = commonCultivateMan;
		mCommonCultivateStorageConfig = storageConfig;
		mUIDataCommonCultivateStorage = uidata;
		mCultivateStorageType = storageId;
		if (commonCultivateMan != null && mUIDataCommonCultivateStorage != null)
		{
			IsOpen = mUIDataCommonCultivateStorage.isOpen;
			IsOpenSort = mUIDataCommonCultivateStorage.isOpenSort;
			InitCultivateInfos();
		}
	}

	private void InitCultivateInfos()
	{
		mCultivateInfos = new List<UECultivateInfo>();
		mCultivatePackageLst = mCommonCultivateMan.GetCultivatePacageLst(mCultivateStorageType);
		for (int i = 0; i < mCultivatePackageLst.Count; i++)
		{
			UECultivateInfo item = new UECultivateInfo(mCultivatePackageLst[i], mCultivateStorageType);
			mCultivateInfos.Add(item);
		}
	}

	public List<UECultivateInfo> GetCultivateInfos(int displayType = 0)
	{
		List<UECultivateInfo> list = new List<UECultivateInfo>();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.Profession == 0 || hostPlayer.Level == 0)
		{
			return list;
		}
		for (int i = 0; i < mCultivatePackageLst.Count; i++)
		{
			if (mCultivatePackageLst[i] != null && (mCultivatePackageLst[i].profMask & (1 << hostPlayer.Profession)) != 0 && (mCultivatePackageLst[i].gender == 2 || mCultivatePackageLst[i].gender == hostPlayer.Gender) && mCultivatePackageLst[i].packageId != 0 && mCultivatePackageLst[i].displayType == displayType)
			{
				list.Add(mCultivateInfos[i]);
			}
		}
		if (IsOpenSort)
		{
			list.Sort(SortInfoList);
		}
		return list;
	}

	private int SortInfoList(UECultivateInfo i, UECultivateInfo j)
	{
		if (i == null || j == null)
		{
			return 0;
		}
		if (i.StateType > UECultivateInfo.CultivateState.Lock && j.StateType <= UECultivateInfo.CultivateState.Lock)
		{
			return -1;
		}
		if (i.StateType <= UECultivateInfo.CultivateState.Lock && j.StateType > UECultivateInfo.CultivateState.Lock)
		{
			return 1;
		}
		if (i.CultivateId < j.CultivateId)
		{
			return -1;
		}
		if (i.CultivateId > j.CultivateId)
		{
			return 1;
		}
		return 0;
	}

	public void OnReceiveServerInfo(UEGSS2CGeneralGrowthInfo.Lib lib)
	{
		if (lib == null || lib.pack_num <= 0)
		{
			return;
		}
		for (int i = 0; i < lib.pack_num; i++)
		{
			for (int j = 0; j < mCultivateInfos.Count; j++)
			{
				if (mCultivateInfos[j] != null && mCultivateInfos[j].CultivateId == lib.packs[i].pack_id)
				{
					mCultivateInfos[j].Init(lib.packs[i].level, lib.packs[i].blessing, lib.packs[i].train);
				}
			}
		}
	}

	public void OnReceiveServerInfo(uint cultivateId, byte stage, short blessing, short[] train)
	{
		if (cultivateId == 0)
		{
			return;
		}
		for (int i = 0; i < mCultivateInfos.Count; i++)
		{
			if (mCultivateInfos[i] != null && mCultivateInfos[i].CultivateId == cultivateId)
			{
				mCultivateInfos[i].Init(stage, blessing, train);
			}
		}
	}

	public void Release()
	{
		mCultivateInfos = null;
	}
}
