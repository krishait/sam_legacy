using System;
using GNET.Rpcdata;
using UEWelfare;

public class UEWelfareUtil
{
	public static bool IsNeedPopWelfarePackage
	{
		get
		{
			if (UEGlobal.GetWelfareMan().IsPoppedWelPackThisLogin)
			{
				return false;
			}
			return IsAlwaysPopWelfarePackage();
		}
		set
		{
			if (UEGlobal.GetWelfareMan() != null)
			{
				UEGlobal.GetWelfareMan().SetPopWelfarePackage(value);
			}
		}
	}

	public static DateTime GetServerOpenDateTime()
	{
		DateTime result = default(DateTime);
		if (UEGlobal.GetGame() != null)
		{
			return UEGlobal.GetGame().GetServDateTime(UEGlobal.GetGame().GetServOpenStampTime());
		}
		return result;
	}

	public static DateTime GetRoleCreateDateTime()
	{
		DateTime result = default(DateTime);
		NetRoleInfo roleInfo = UELogin.Get().GetRoleInfo(UEGlobal.GetHostPlayerID());
		if (roleInfo != null && UEGlobal.GetGame() != null)
		{
			return UEGlobal.GetGame().GetServDateTime(roleInfo.create_time);
		}
		return result;
	}

	public static DateTime GetServerMerageDateTime()
	{
		DateTime result = default(DateTime);
		if (UEGlobal.GetGame() != null)
		{
			return UEGlobal.GetGame().GetServDateTime(UEGlobal.GetGame().GetServerMerageStampTime());
		}
		return result;
	}

	public static bool IsAlwaysPopWelfarePackage()
	{
		if (UEGlobal.GetWelfareMan() == null || UEGlobal.GetGame() == null)
		{
			return false;
		}
		int servStamp;
		bool flag = UEGlobal.GetWelfareMan().IsPopWelfarePackage(out servStamp);
		int curServStampTime = UEGlobal.GetGame().GetCurServStampTime();
		bool flag2 = UETimeUtil.InSameDay(servStamp, curServStampTime, true);
		if (!flag2)
		{
			UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
			if (clientSpecialConf != null)
			{
				bool isDefaultAlwaysPopWelPack = clientSpecialConf.IsDefaultAlwaysPopWelPack;
				UEGlobal.GetWelfareMan().SetPopWelfarePackage(isDefaultAlwaysPopWelPack);
			}
		}
		return !flag2 || flag;
	}

	public static void PopDlgWelfarePackage()
	{
		if (IsNeedPopWelfarePackage && UEGlobal.GetWelfareMan().IsValidWelfarePackage())
		{
			UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
			if (!UEPlayerUtil.IsHostInInstance() && !UEPlayerUtil.IsHostInChaosMazeMap() && UEGlobal.GetHostPlayerLevel() >= clientSpecialConf.NeedMinimumLevelPopWelPack)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgWelfarePackage>();
				UEGlobal.GetWelfareMan().IsPoppedWelPackThisLogin = true;
			}
		}
	}

	public static UEWelfareBase CreateWelfare(WelfareType type, UIDataWelfare uidata, UIDataActivityAwardTempl temp = null)
	{
		UEWelfareBase result = null;
		switch (type)
		{
		case WelfareType.WELFARE_ACTIVITY:
			if (temp != null)
			{
				result = new UEWelfareActivity(uidata, temp);
			}
			break;
		case WelfareType.WELFARE_RETURNHONOR:
			if (uidata != null)
			{
				result = new UEWelfareReturnHonor(uidata);
			}
			break;
		case WelfareType.WELFARE_WONDERFUL:
			if (uidata != null)
			{
				result = new UEWelfareActivityWonderful(uidata);
			}
			break;
		case WelfareType.WELFARE_BUYBACK:
			if (uidata != null)
			{
				result = new UEWelfareActivityBuyBack(uidata);
			}
			break;
		case WelfareType.WELFARE_GIFT_CARD:
			if (uidata != null)
			{
				result = new UEWelfareGiftCard(uidata);
			}
			break;
		case WelfareType.WELFARE_DAYTASK:
			if (uidata != null)
			{
				result = new UEWelfareDayTask(uidata);
			}
			break;
		case WelfareType.WELFARE_LUCKYWHEEL:
			if (temp != null)
			{
				result = new UEWelfareLuckyWheel(uidata, temp);
			}
			break;
		case WelfareType.WELFARE_MULTI_WELFARE:
			if (uidata != null)
			{
				result = new UEWelfareMultiWelfare(uidata);
			}
			break;
		}
		return result;
	}
}
