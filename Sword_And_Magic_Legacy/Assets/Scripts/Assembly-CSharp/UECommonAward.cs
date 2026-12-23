public class UECommonAward
{
	public AwardType AwardType;

	public int AwardId;

	public int AwardNum;

	public static string GetCommonItemIcon(AwardType itemType, int id = 0)
	{
		string result = string.Empty;
		switch (itemType)
		{
		case AwardType.Money:
			result = "Gold";
			break;
		case AwardType.BindCash:
			result = "Item_Diamond_Blue";
			break;
		case AwardType.Cash:
		case AwardType.OnlyCash:
			result = "Item_Diamond_Gold";
			break;
		case AwardType.Item:
		{
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)id);
			if (ivrtInfo != null)
			{
				result = ivrtInfo.GetIconName();
			}
			break;
		}
		case AwardType.Exp:
			result = "EXP";
			break;
		case AwardType.AchievementPoint:
			result = "Item_Achievementnum";
			break;
		case AwardType.Vitality:
			result = "Item_Strengthpoint";
			break;
		case AwardType.ReturnIntegral:
			result = "Generalize_Point_ico";
			break;
		}
		return result;
	}

	public static long GetCommonItemNum(AwardType itemType, int id = 0)
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		switch (itemType)
		{
		case AwardType.Money:
			if (hostTreasure != null)
			{
				return hostTreasure.Money;
			}
			break;
		case AwardType.BindCash:
			if (hostTreasure != null)
			{
				return hostTreasure.BindCash;
			}
			break;
		case AwardType.OnlyCash:
			if (hostTreasure != null)
			{
				return hostTreasure.Cash;
			}
			break;
		case AwardType.Cash:
			if (hostTreasure != null)
			{
				return hostTreasure.Cash + hostTreasure.BindCash;
			}
			break;
		case AwardType.Item:
		{
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			if (hostPackSet != null)
			{
				return hostPackSet.GetItemNum((uint)id, false);
			}
			break;
		}
		case AwardType.Exp:
			if (hostPlayer != null)
			{
				return hostPlayer.StoreExp;
			}
			break;
		case AwardType.Reputation:
			if (hostPlayer != null && id >= 0 && id < hostPlayer.Reputation.Length)
			{
				return hostPlayer.Reputation[id];
			}
			break;
		case AwardType.ReturnIntegral:
			if (hostTreasure != null)
			{
				return hostTreasure.ReturnIntegral;
			}
			break;
		case AwardType.AchievementPoint:
			if (hostPlayer != null)
			{
				return hostPlayer.Achievement;
			}
			break;
		case AwardType.Vitality:
			if (hostTreasure != null)
			{
				return hostTreasure.CurVital;
			}
			break;
		}
		return 0L;
	}
}
