using System;
using System.Collections.Generic;
using UEWelfare;

public class UEWelfareReturnHonor : UEWelfareBase
{
	private List<UIDataReturnHonor> mReturnHonorLst;

	public UEWelfareReturnHonor(UIDataWelfare uidata)
		: base(uidata)
	{
	}

	public override ActivityState GetState()
	{
		UIDataReturnHonor mainHonorUIData = GetMainHonorUIData();
		if (mainHonorUIData == null)
		{
			return ActivityState.OutofDate;
		}
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (mainHonorUIData.visible_server != 0 && serverListMan != null && ((mainHonorUIData.visible_server == 1 && serverListMan.IsReturnServer) || (mainHonorUIData.visible_server == 2 && !serverListMan.IsReturnServer)))
		{
			return ActivityState.OutofDate;
		}
		List<int> invisibleServer = mainHonorUIData.GetInvisibleServer();
		if (serverListMan != null && serverListMan.SelectInfo != null)
		{
			for (int i = 0; i < invisibleServer.Count; i++)
			{
				if (invisibleServer[i] == serverListMan.SelectInfo.ServerClusterId)
				{
					return ActivityState.OutofDate;
				}
			}
		}
		if (mainHonorUIData.visible_role != 0)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && ((mainHonorUIData.visible_role == 1 && hostPlayer.is_return_role) || (mainHonorUIData.visible_role == 2 && !hostPlayer.is_return_role)))
			{
				return ActivityState.OutofDate;
			}
		}
		return GetStateByTime();
	}

	protected override OpenTimeType GetOpenTimeType()
	{
		UIDataReturnHonor mainHonorUIData = GetMainHonorUIData();
		if (mainHonorUIData != null)
		{
			return (OpenTimeType)mainHonorUIData.open_time_type;
		}
		return OpenTimeType.Unlimited;
	}

	protected override DateTime GetBeginTime()
	{
		DateTime result = default(DateTime);
		UIDataReturnHonor mainHonorUIData = GetMainHonorUIData();
		if (mainHonorUIData != null)
		{
			return GetDateTimeByStr(mainHonorUIData.time_begin);
		}
		return result;
	}

	protected override DateTime GetEndTime()
	{
		DateTime result = default(DateTime);
		UIDataReturnHonor mainHonorUIData = GetMainHonorUIData();
		if (mainHonorUIData != null)
		{
			return GetDateTimeByStr(mainHonorUIData.time_end);
		}
		return result;
	}

	protected override int GetPeriodTime()
	{
		UIDataReturnHonor mainHonorUIData = GetMainHonorUIData();
		if (mainHonorUIData != null)
		{
			return mainHonorUIData.period;
		}
		return 0;
	}

	protected override int GetDelayTime()
	{
		UIDataReturnHonor mainHonorUIData = GetMainHonorUIData();
		if (mainHonorUIData != null)
		{
			return mainHonorUIData.delay;
		}
		return 0;
	}

	public List<UIDataReturnHonor> GetReturnHonorUIData()
	{
		if (mUIData == null)
		{
			return null;
		}
		if (mReturnHonorLst == null)
		{
			mReturnHonorLst = new List<UIDataReturnHonor>();
			List<UIDataReturnHonor> lstReturnHonor = UIDataUtil.GetLstReturnHonor();
			for (int i = 0; i < lstReturnHonor.Count; i++)
			{
				if (lstReturnHonor[i].base_id == mUIData.task_active_id)
				{
					mReturnHonorLst.Add(lstReturnHonor[i]);
				}
			}
		}
		return mReturnHonorLst;
	}

	public UIDataReturnHonor GetMainHonorUIData()
	{
		List<UIDataReturnHonor> returnHonorUIData = GetReturnHonorUIData();
		if (returnHonorUIData == null)
		{
			return null;
		}
		for (int i = 0; i < returnHonorUIData.Count; i++)
		{
			if (returnHonorUIData[i].type == 1)
			{
				return returnHonorUIData[i];
			}
		}
		return null;
	}

	public bool GetCurrencyData(ref int currencyId, ref AwardType currencyType, int returnHonorId = 0)
	{
		currencyId = 0;
		currencyType = AwardType.None;
		List<UIDataReturnHonor> returnHonorUIData = GetReturnHonorUIData();
		if (returnHonorUIData != null)
		{
			UIDataReturnHonor uIDataReturnHonor = null;
			for (int i = 0; i < returnHonorUIData.Count; i++)
			{
				if (returnHonorId == 0)
				{
					if (returnHonorUIData[i].type == 1)
					{
						uIDataReturnHonor = returnHonorUIData[i];
						break;
					}
				}
				else if (returnHonorId == returnHonorUIData[i].id)
				{
					uIDataReturnHonor = returnHonorUIData[i];
					break;
				}
			}
			if (uIDataReturnHonor != null)
			{
				currencyId = uIDataReturnHonor.currency_id;
				currencyType = GetCurrenyType(uIDataReturnHonor.currency_type);
				return true;
			}
		}
		return false;
	}

	public static AwardType GetCurrenyType(int configCurrencyType)
	{
		switch (configCurrencyType)
		{
		case -1:
			return AwardType.Cash;
		case -2:
			return AwardType.Money;
		case 1:
			return AwardType.Item;
		case 2:
			return AwardType.Reputation;
		case 3:
			return AwardType.ReturnIntegral;
		default:
			return AwardType.None;
		}
	}
}
