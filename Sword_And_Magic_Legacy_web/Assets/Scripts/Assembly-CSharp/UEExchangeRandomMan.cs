using System.Collections.Generic;

public class UEExchangeRandomMan
{
	private EXCHANGE_STORE_CONFIG mStoreConfig;

	private UEGSS2CRandomStoreData mServerData;

	public bool Init()
	{
		DATA_TYPE dt;
		mStoreConfig = UEGlobal.GetDataMan().GetData((uint)GetRandomStroeID(), ID_SPACE.ID_SPACE_CONFIG, out dt) as EXCHANGE_STORE_CONFIG;
		return true;
	}

	public void Tick(uint deltime)
	{
	}

	public int GetRefreshCostCash()
	{
		if (mStoreConfig != null)
		{
			return mStoreConfig.mannual_reset_privce;
		}
		return 0;
	}

	public int GetRandomStroeID()
	{
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			return UEGlobal.GetClientSpecialConf().RandomStoreID;
		}
		return 0;
	}

	public void On_GSCmd_RANDOM_STORE_DATA(UEGSS2CRandomStoreData cmd)
	{
		mServerData = cmd;
		List<int> randomStoreItems = GetRandomStoreItems();
		if (randomStoreItems != null && randomStoreItems.Count > 0 && mServerData.isTimeUpRefresh == 0 && UEGlobal.GetRedPointMan() != null)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.RandomShop, true);
		}
	}

	public List<int> GetRandomStoreItems()
	{
		List<int> list = new List<int>();
		if (mServerData != null && mServerData.stores != null)
		{
			for (int i = 0; i < mServerData.stores.Length; i++)
			{
				if (mServerData.stores[i] != null && mServerData.stores[i].store_id == GetRandomStroeID() && mServerData.stores[i].store_items != null)
				{
					for (int j = 0; j < mServerData.stores[i].store_items.Length; j++)
					{
						list.Add((int)mServerData.stores[i].store_items[j]);
					}
					break;
				}
			}
		}
		return list;
	}

	public int GetLeftSecond(int index)
	{
		int todayPassSeconds = UETimeUtil.GetTodayPassSeconds(true);
		int num = GetRefreshInternal() * index;
		return num - todayPassSeconds;
	}

	public int GetRefreshInternal()
	{
		if (UEDataUtil.GetSpecialIDConfig() != null)
		{
			return UEDataUtil.GetSpecialIDConfig().random_store_refresh_interval;
		}
		return 0;
	}
}
