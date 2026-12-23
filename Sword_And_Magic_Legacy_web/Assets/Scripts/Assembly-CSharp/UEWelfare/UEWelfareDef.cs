using System.Collections.Generic;

namespace UEWelfare
{
	public class UEWelfareDef
	{
		public const int ACTIVITY_ID_SEVEN_DAYS = 6;

		public const int ACTIVITY_ID_FIRST_CHARGE = 13;

		public const int ACTIVITY_ID_SIGN_IN = 1;

		public const int ACTIVITY_ID_CONTI_LOGIN = 2;

		public const int ACTIVITY_ID_LEVEL_GIFT = 3;

		public const int ACTIVITY_ID_GIFT_CARD = -1;

		public const int ACTIVITY_ID_BUY_BACK = -2;

		public const int ACTIVITY_ID_WONDERFUL = -3;

		public const int ACTIVITY_ID_DOUBLE_WEEK = -4;

		private static int[] mWelfareCardIds;

		private static int mLuckyWheelId = -1;

		public static int GetWelfareCardId(WelfareCardType cardType)
		{
			if (cardType == WelfareCardType.Invalid || cardType == WelfareCardType.Count)
			{
				return 0;
			}
			if (mWelfareCardIds == null)
			{
				mWelfareCardIds = new int[6];
			}
			if (false || mWelfareCardIds[(int)cardType] == 0)
			{
				mWelfareCardIds[(int)cardType] = GetCardIdData(cardType);
			}
			return mWelfareCardIds[(int)cardType];
		}

		private static int GetCardIdData(WelfareCardType cardType)
		{
			int result = 0;
			List<UIDataActivityAwardTempl> lstActivityAwardTempl = UIDataUtil.GetLstActivityAwardTempl();
			for (int i = 0; i < lstActivityAwardTempl.Count; i++)
			{
				if (lstActivityAwardTempl[i] != null && lstActivityAwardTempl[i].award_cond == 12 && lstActivityAwardTempl[i].award_cond_param1 == (int)cardType)
				{
					result = lstActivityAwardTempl[i].id;
					break;
				}
			}
			return result;
		}

		public static int GetLuckyWheelActivityId()
		{
			if (mLuckyWheelId != -1)
			{
				return mLuckyWheelId;
			}
			if (UEDataUtil.GetSpecialIDConfig() != null)
			{
				return UEDataUtil.GetSpecialIDConfig().lucky_wheel_temple_id;
			}
			return -1;
		}
	}
}
