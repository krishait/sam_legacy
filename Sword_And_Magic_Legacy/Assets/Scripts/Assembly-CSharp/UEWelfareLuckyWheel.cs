using System;
using System.Collections.Generic;
using System.Text;
using UEWelfare;

public class UEWelfareLuckyWheel : UEWelfareBase
{
	public class WheelAward
	{
		public int quality;

		public float weight;

		public BatchAward batchAward;

		public BatchAwardState GetAwardState()
		{
			return batchAward.GetState();
		}

		public bool HaveCanGetPrize()
		{
			return GetAwardState() == BatchAwardState.Ungeted;
		}

		public void RequestGetPrize()
		{
			UEWelfareBase activity = batchAward.GetActivity();
			if (batchAward.GetState() == BatchAwardState.Ungeted && batchAward != null && activity != null)
			{
				UEC2SCmd.CmdAcceptActivityAward(UEWelfareDef.GetLuckyWheelActivityId(), activity.GetUngetedAwardsIndex());
			}
		}
	}

	private UIDataActivityAwardTempl mTempl;

	private UEWelfareActivity.ServerDataInfo mServerData;

	private List<WheelAward> mWheelAwards;

	private List<WheelAward> mGotenAwards = new List<WheelAward>();

	private int mMaxTimes;

	private int mPrice;

	private List<int> mRandomAwardsCosts;

	public UEWelfareLuckyWheel(UIDataWelfare uidata, UIDataActivityAwardTempl templ)
		: base(uidata)
	{
		mTempl = templ;
		mUIData = uidata;
		Init();
	}

	protected override void InitAwards()
	{
		if (mTempl == null || string.IsNullOrEmpty(mTempl.award_content_id_list))
		{
			return;
		}
		string[] array = mTempl.award_content_id_list.Split(',');
		string[] array2 = mTempl.threshold_list.Split(',');
		string[] array3 = mTempl.award_price_list.Split(',');
		string[] array4 = mTempl.award_weight_list.Split(',');
		mMaxTimes = array3.Length;
		int doubleVip = 0;
		int welfareCardParam = 0;
		string itemID = null;
		int limitVip = 0;
		int num = 0;
		int oriPrice = 0;
		int num2 = 0;
		if (array != null && array.Length > 0)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				int result;
				if (int.TryParse(array[i], out result))
				{
					list.Add(result);
				}
			}
			for (int j = 0; j < array4.Length; j++)
			{
				int result2 = 0;
				if (int.TryParse(array4[j], out result2))
				{
					num2 += result2;
				}
			}
			if (list != null && list.Count > 0)
			{
				mWheelAwards = new List<WheelAward>();
				mAwards = new BatchAward[list.Count];
				for (int k = 0; k < list.Count; k++)
				{
					int result3 = 0;
					if (k >= 0 && k < array2.Length && !string.IsNullOrEmpty(array2[k]))
					{
						int.TryParse(array2[k], out result3);
					}
					int result4 = 0;
					if (k >= 0 && k < array3.Length && !string.IsNullOrEmpty(array3[k]))
					{
						int.TryParse(array3[k], out result4);
					}
					int result5 = 0;
					if (k >= 0 && k < array4.Length && !string.IsNullOrEmpty(array4[k]))
					{
						int.TryParse(array4[k], out result5);
					}
					WheelAward wheelAward = new WheelAward();
					wheelAward.batchAward = new BatchAward(this, k, doubleVip, welfareCardParam, result3, itemID, limitVip, num, result4, oriPrice, result5);
					wheelAward.batchAward.InitAward(list[k]);
					mAwards[k] = wheelAward.batchAward;
					wheelAward.weight = (float)result5 / (float)num2;
					switch (k)
					{
					case 0:
						wheelAward.quality = 6;
						break;
					case 1:
						wheelAward.quality = 5;
						break;
					case 2:
					case 3:
					case 4:
						wheelAward.quality = 4;
						break;
					case 5:
					case 6:
					case 7:
						wheelAward.quality = 3;
						break;
					case 8:
					case 9:
					case 10:
						wheelAward.quality = 2;
						break;
					}
					mWheelAwards.Add(wheelAward);
				}
			}
		}
		mRandomAwardsCosts = new List<int>();
		if (array3 == null || array3.Length <= 0)
		{
			return;
		}
		for (int l = 0; l < array3.Length; l++)
		{
			int result6 = 0;
			if (l >= 0 && l < array3.Length && !string.IsNullOrEmpty(array3[l]))
			{
				int.TryParse(array3[l], out result6);
			}
			mRandomAwardsCosts.Add(result6);
		}
	}

	public override ActivityState GetState()
	{
		ActivityState activityState = GetStateByTime();
		if (activityState == ActivityState.Doing && IsHideIfAllAwardsGeted() && activityState != ActivityState.Delay)
		{
			if (mServerData == null)
			{
				activityState = ActivityState.NotBuy;
			}
			else if (GetAwardCountByState(BatchAwardState.Geted) == mWheelAwards.Count)
			{
				activityState = ActivityState.OutofDate;
			}
		}
		return activityState;
	}

	protected override OpenTimeType GetOpenTimeType()
	{
		if (mTempl != null)
		{
			return (OpenTimeType)mTempl.open_time_type;
		}
		return base.GetOpenTimeType();
	}

	protected override DateTime GetBeginTime()
	{
		if (mTempl != null)
		{
			return GetDateTimeByStr(mTempl.time_begin);
		}
		return base.GetBeginTime();
	}

	protected override DateTime GetEndTime()
	{
		if (mTempl != null)
		{
			return GetDateTimeByStr(mTempl.time_end);
		}
		return base.GetEndTime();
	}

	public List<WheelAward> GetWheelAwards()
	{
		return mWheelAwards;
	}

	public int GetMaxTimes()
	{
		return mMaxTimes;
	}

	public int GetLeftTimes()
	{
		int num = 0;
		if (mServerData != null)
		{
			num = mServerData.award_value;
		}
		return mMaxTimes - num;
	}

	public override WelfareType GetWelfareType()
	{
		return WelfareType.WELFARE_LUCKYWHEEL;
	}

	public void SetServerData(UEWelfareActivity.ServerDataInfo info)
	{
		bool flag = !object.Equals(mServerData, info);
		mServerData = info;
		if (flag && mOnInfoChanged != null)
		{
			mOnInfoChanged();
		}
	}

	public bool CanDivination(bool notify = true)
	{
		if (GetLeftTimes() <= 0)
		{
			return false;
		}
		// Cash/BindCash stay -1 until the server sends them; the main UI (and this
		// red-point check) runs earlier, on WORLD_STATUS. Skip until they arrive:
		// DlgWelfareBtn re-checks on its slow tick.
		UEHostTreasure treasure = UEGlobal.GetHostTreasure();
		if (treasure == null || treasure.Cash < 0 || treasure.BindCash < 0)
		{
			return false;
		}
		int price = GetPrice();
		uint costItemId = 0u;
		UEWelfareActivity.CostType costType = GetCostType(ref costItemId);
		return CheckMaterial(costType, price, costItemId, notify);
	}

	public bool CheckMaterial(UEWelfareActivity.CostType costType, int costCash, uint costItemId, bool notify = true)
	{
		switch (costType)
		{
		case UEWelfareActivity.CostType.Default:
		case UEWelfareActivity.CostType.Cash:
		{
			long unbindcost2 = 0L;
			if (!UEGlobal.GetHostTreasure().CheckCash(costCash, ref unbindcost2, costType == UEWelfareActivity.CostType.BindCash, notify))
			{
				return false;
			}
			break;
		}
		case UEWelfareActivity.CostType.BindCash:
		{
			long unbindcost = 0L;
			if (!UEGlobal.GetHostTreasure().CheckCash(costCash, ref unbindcost, costType == UEWelfareActivity.CostType.BindCash, notify))
			{
				return false;
			}
			break;
		}
		case UEWelfareActivity.CostType.OnlyBindCash:
			if (!UEGlobal.GetHostTreasure().CheckBindCash(costCash))
			{
				return false;
			}
			break;
		case UEWelfareActivity.CostType.Item:
		{
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			if (hostPackSet.GetItemNum(costItemId, false) < costCash)
			{
				if (notify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("WELFARE_BUY_NO_ITEM"));
				}
				return false;
			}
			break;
		}
		}
		return true;
	}

	public UEWelfareActivity.CostType GetCostType(ref uint costItemId)
	{
		switch (GetParam2())
		{
		case 0:
			return UEWelfareActivity.CostType.BindCash;
		case 1:
			return UEWelfareActivity.CostType.Cash;
		case 2:
			return UEWelfareActivity.CostType.OnlyBindCash;
		case 3:
			costItemId = (uint)GetParam3();
			return UEWelfareActivity.CostType.Item;
		default:
			return UEWelfareActivity.CostType.Default;
		}
	}

	public override int GetParam2()
	{
		if (mTempl != null)
		{
			return mTempl.award_cond_param2;
		}
		return base.GetParam2();
	}

	public override int GetParam3()
	{
		if (mTempl != null)
		{
			return mTempl.award_cond_param3;
		}
		return base.GetParam3();
	}

	public override int GetPrice()
	{
		if (mRandomAwardsCosts != null)
		{
			int randomBuyTimes = GetRandomBuyTimes();
			if (randomBuyTimes >= 0 && randomBuyTimes < mRandomAwardsCosts.Count)
			{
				return mRandomAwardsCosts[randomBuyTimes];
			}
		}
		return 0;
	}

	public override int GetID()
	{
		return UEWelfareDef.GetLuckyWheelActivityId();
	}

	public override WelfareCondition GetCondition()
	{
		if (mTempl != null)
		{
			return (WelfareCondition)mTempl.award_cond;
		}
		return base.GetCondition();
	}

	public WheelAward GetFirstUngetedAward()
	{
		if (mWheelAwards != null)
		{
			int firstUngetedAwardIndex = GetFirstUngetedAwardIndex();
			if (firstUngetedAwardIndex >= 0 && firstUngetedAwardIndex < mWheelAwards.Count)
			{
				return mWheelAwards[firstUngetedAwardIndex];
			}
		}
		return null;
	}

	public override int GetFirstUngetedAwardIndex()
	{
		if (mServerData != null)
		{
			for (int i = 0; i <= mServerData.award_idx; i++)
			{
				if (i < GetAwardCount() && GetAwardStateByIndex(i) == BatchAwardState.Ungeted)
				{
					return i;
				}
			}
		}
		return base.GetFirstUngetedAwardIndex();
	}

	public override BatchAwardState GetAwardStateByIndex(int index)
	{
		if (mServerData != null)
		{
			if (index > mServerData.award_idx)
			{
				return BatchAwardState.Unfinished;
			}
			if (((1 << index) & mServerData.award_mask) != 0)
			{
				return BatchAwardState.Ungeted;
			}
			return BatchAwardState.Geted;
		}
		return base.GetAwardStateByIndex(index);
	}

	public override int[] GetUngetedAwardsIndex()
	{
		List<int> list = new List<int>();
		if (mServerData != null)
		{
			for (int i = 0; i <= mServerData.award_idx; i++)
			{
				if (GetAwardStateByIndex(i) == BatchAwardState.Ungeted)
				{
					list.Add(i);
				}
			}
		}
		return list.ToArray();
	}

	public void TryRequestPrize()
	{
		WheelAward firstUngetedAward = GetFirstUngetedAward();
		if (firstUngetedAward != null)
		{
			mGotenAwards.Add(firstUngetedAward);
			firstUngetedAward.RequestGetPrize();
		}
	}

	public WheelAward GetLastAward()
	{
		if (mGotenAwards != null && mGotenAwards.Count > 0)
		{
			return mGotenAwards[mGotenAwards.Count - 1];
		}
		return null;
	}

	public string GetGotenAwardListDesc()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (mGotenAwards != null)
		{
			for (int num = mGotenAwards.Count - 1; num >= 0; num--)
			{
				if (mGotenAwards[num].batchAward != null)
				{
					stringBuilder.Append(string.Format(UEGlobal.GetString("LUCKYWHEEL_GOTEN_AWARD"), mGotenAwards[num].batchAward.GetName()));
					if (num != 0)
					{
						stringBuilder.AppendLine();
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	private int GetRandomBuyTimes()
	{
		if (mRandomAwardsCosts != null && mServerData != null)
		{
			return mServerData.award_value;
		}
		return 0;
	}

	public override bool IsServerDataFormGS()
	{
		return GetCondition() > WelfareCondition.COND_INST_CHARGE || GetCondition() == WelfareCondition.COND_NULL;
	}
}
