using System.Collections.Generic;

public class UEDailyExchangeLimitMan
{
	private class limititeminfo
	{
		public int restTime;

		public int totalTime;

		public limititeminfo(int inputresttime, int inputtotaltime)
		{
			restTime = inputresttime;
			totalTime = inputtotaltime;
		}
	}

	private Dictionary<uint, limititeminfo> limitItems;

	public bool Init()
	{
		limitItems = new Dictionary<uint, limititeminfo>();
		return true;
	}

	public bool GetItemRestTimes(uint tid, out int result)
	{
		result = -1;
		limititeminfo value;
		if (limitItems.TryGetValue(tid, out value))
		{
			result = value.restTime;
			return true;
		}
		return false;
	}

	public bool GetItemTotalTimes(uint tid, out int result)
	{
		result = -1;
		limititeminfo value;
		if (limitItems.TryGetValue(tid, out value))
		{
			result = value.totalTime;
			return true;
		}
		return false;
	}

	public void On_GSCmd_Daily_Exchange_Limit_DATA(UEGSS2CExchangeLimitItemInfo cmd)
	{
		if (cmd == null)
		{
			return;
		}
		if (limitItems == null)
		{
			limitItems = new Dictionary<uint, limititeminfo>();
		}
		if (cmd.items == null || cmd.item_count <= 0)
		{
			return;
		}
		for (int i = 0; i < cmd.item_count; i++)
		{
			int num = cmd.items[i].limit - cmd.items[i].count;
			if (limitItems.ContainsKey((uint)cmd.items[i].id))
			{
				limititeminfo limititeminfo2 = limitItems[(uint)cmd.items[i].id];
				limititeminfo2.restTime = num;
			}
			else
			{
				limititeminfo value = new limititeminfo(num, cmd.items[i].limit);
				limitItems.Add((uint)cmd.items[i].id, value);
			}
		}
		DlgExchange dialog = UEGlobal.GetUIMan().GetDialog<DlgExchange>();
		if (dialog != null)
		{
			dialog.UpdateLimitItem();
		}
	}

	private void TryGetSomeLimitItemInfoFromExchangeStore()
	{
		List<UIDataExchange> lstExchange = UIDataUtil.GetLstExchange();
		if (lstExchange == null)
		{
			return;
		}
		for (int i = 0; i < lstExchange.Count; i++)
		{
			DATA_TYPE dt;
			EXCHANGE_STORE_CONFIG eXCHANGE_STORE_CONFIG = UEGlobal.GetDataMan().GetData((uint)lstExchange[i].shop_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as EXCHANGE_STORE_CONFIG;
			if (eXCHANGE_STORE_CONFIG != null)
			{
				DAILY_EXCHANGE_LIMIT_ITEM_CONFIG dAILY_EXCHANGE_LIMIT_ITEM_CONFIG = UEGlobal.GetDataMan().GetData((uint)eXCHANGE_STORE_CONFIG.daily_limit_item_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as DAILY_EXCHANGE_LIMIT_ITEM_CONFIG;
				if (dAILY_EXCHANGE_LIMIT_ITEM_CONFIG != null && dAILY_EXCHANGE_LIMIT_ITEM_CONFIG.item_tid != 0 && !limitItems.ContainsKey((uint)dAILY_EXCHANGE_LIMIT_ITEM_CONFIG.item_tid))
				{
					limitItems.Add((uint)dAILY_EXCHANGE_LIMIT_ITEM_CONFIG.item_tid, new limititeminfo(dAILY_EXCHANGE_LIMIT_ITEM_CONFIG.limit_times, dAILY_EXCHANGE_LIMIT_ITEM_CONFIG.limit_times));
				}
			}
		}
	}
}
