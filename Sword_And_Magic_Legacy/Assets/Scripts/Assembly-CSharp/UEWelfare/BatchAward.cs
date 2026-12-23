using System.Collections.Generic;

namespace UEWelfare
{
	public class BatchAward
	{
		private UEWelfareBase mWelfare;

		private int mIndex;

		private int mDoubleVip;

		private int mWelfareCardParam;

		private int mThreshold;

		private int mLimitVip;

		private int mNum;

		private int mPrice;

		private int mOriPrice;

		private int mWeight;

		private string mChargeID;

		private int mMinLevel = int.MinValue;

		private int mMaxLevel = int.MaxValue;

		private UIDataBuyBack mUIDataBuyBackTempl;

		private int mTaskDataIds;

		private AwardData mAwardData;

		private List<Award> mProfAwards;

		public List<Award> ProfAwards
		{
			get
			{
				if (mProfAwards == null && mAwardData != null)
				{
					mProfAwards = mAwardData.GetProfAwards(UEGlobal.GetHostPlayer().Profession);
				}
				return mProfAwards;
			}
		}

		public BatchAward(UEWelfareBase welfare, int index, int doubleVip, int welfareCardParam, int threshold, string itemID, int limitVip, int num, int price, int oriPrice, int weight)
		{
			mWelfare = welfare;
			mIndex = index;
			mDoubleVip = doubleVip;
			mWelfareCardParam = welfareCardParam;
			mThreshold = threshold;
			mChargeID = itemID;
			mLimitVip = limitVip;
			mNum = num;
			mPrice = price;
			mOriPrice = oriPrice;
			mWeight = weight;
		}

		public string GetName()
		{
			if (mAwardData != null)
			{
				return mAwardData.GetName();
			}
			return null;
		}

		public int GetID()
		{
			if (mAwardData != null)
			{
				return mAwardData.GetID();
			}
			return -1;
		}

		public string GetIcon()
		{
			if (mAwardData != null)
			{
				return mAwardData.GetIcon();
			}
			return string.Empty;
		}

		public int GetAwardCountByType(AwardType awardType)
		{
			if (mAwardData != null)
			{
				return mAwardData.GetAwardCountByType(awardType);
			}
			return 0;
		}

		public void InitAward(int id)
		{
			mAwardData = new AwardData();
			mAwardData.InitAward(id);
		}

		public int GetTaskDataId()
		{
			return mTaskDataIds;
		}

		public BatchAwardState GetState()
		{
			if (mWelfare != null)
			{
				return mWelfare.GetAwardStateByIndex(mIndex);
			}
			return BatchAwardState.Unfinished;
		}

		public UEWelfareBase GetActivity()
		{
			return mWelfare;
		}

		public int GetDoubleVipLevel()
		{
			return mDoubleVip;
		}

		public int GetWelfCardParam()
		{
			return mWelfareCardParam;
		}

		public int GetThreshold()
		{
			return mThreshold;
		}

		public int GetPrice()
		{
			return mPrice;
		}

		public int GetOriPrice()
		{
			return mOriPrice;
		}

		public string GetChargeID()
		{
			return UEUITools.GetTextByPlatfrom(mChargeID);
		}

		public int GetCondNeedValue()
		{
			if (mWelfare != null)
			{
				if (mWelfare.GetCondition() == WelfareCondition.COND_CONT_CHARGE)
				{
					return mPrice - mWelfare.GetCurValue();
				}
				return mThreshold - mWelfare.GetCurValue();
			}
			return 0;
		}

		private bool VipLvValid()
		{
			int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
			return num >= mLimitVip;
		}

		public bool CanShow()
		{
			if (!VipLvValid())
			{
				return false;
			}
			if (!UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_SHOW_6YUAN_WELFARE) && UEGlobal.GetClientSpecialConf() != null && mWelfare != null && UEGlobal.GetClientSpecialConf().Welfare6YuanConfID == mWelfare.GetID() && UEGlobal.GetClientSpecialConf().Welfare6YuanConfChargeID == mChargeID)
			{
				return false;
			}
			if (mWelfare != null)
			{
				if (mWelfare.IsBuyBackActivity())
				{
					if (UEGlobal.GetPlayerLevel() < mMinLevel || UEGlobal.GetPlayerLevel() >= mMaxLevel)
					{
						return false;
					}
					if (GetNumber() <= 0)
					{
						return false;
					}
				}
				else if (mWelfare.IsOpenServerActivity())
				{
					return mWelfare.IsOpenServerAwardIndex(mIndex) && mWelfare.GetState() == UEWelfareBase.ActivityState.Doing;
				}
			}
			return true;
		}

		public int GetNumber()
		{
			if (mWelfare != null && mWelfare.IsBuyBackActivity())
			{
				return ((UEWelfareActivityBuyBack)mWelfare).GetLeftTimes(GetBuyBackID());
			}
			int serverNumber = mWelfare.GetServerNumber(mIndex);
			if (serverNumber >= 0)
			{
				return mNum - serverNumber;
			}
			return mNum;
		}

		public int GetCurVip()
		{
			return GetThreshold();
		}

		public void SetBuyBackTempl(UIDataBuyBack uiDataBuyBackTempl)
		{
			mUIDataBuyBackTempl = uiDataBuyBackTempl;
		}

		public uint GetBuyBackID()
		{
			if (mUIDataBuyBackTempl != null)
			{
				return (uint)mUIDataBuyBackTempl.id;
			}
			return 0u;
		}

		public void SetLevelLimit(int minLevel, int maxLevel)
		{
			mMinLevel = minLevel;
			mMaxLevel = maxLevel;
		}
	}
}
