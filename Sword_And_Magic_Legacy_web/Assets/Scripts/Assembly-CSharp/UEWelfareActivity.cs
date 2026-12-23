using System;
using System.Collections.Generic;
using UEWelfare;

public class UEWelfareActivity : UEWelfareBase
{
	public enum CostType
	{
		Default = 0,
		BindCash = 1,
		Cash = 2,
		OnlyBindCash = 3,
		Item = 4
	}

	public class ServerDataInfo
	{
		public class IndexInfo
		{
			public int idx;

			public int number;

			public override bool Equals(object obj)
			{
				IndexInfo indexInfo = obj as IndexInfo;
				if (indexInfo == null)
				{
					return false;
				}
				if (idx != indexInfo.idx)
				{
					return false;
				}
				if (number != indexInfo.number)
				{
					return false;
				}
				return true;
			}
		}

		public uint tid;

		public byte award_qualification;

		public int award_value;

		public int award_idx;

		public int award_mask;

		public int last_award_time;

		public int award_cur_finish_state;

		public IndexInfo[] idxInfos;

		public override bool Equals(object obj)
		{
			ServerDataInfo serverDataInfo = obj as ServerDataInfo;
			if (serverDataInfo == null)
			{
				return false;
			}
			if (tid != serverDataInfo.tid)
			{
				return false;
			}
			if (award_qualification != serverDataInfo.award_qualification)
			{
				return false;
			}
			if (award_idx != serverDataInfo.award_idx)
			{
				return false;
			}
			if (award_mask != serverDataInfo.award_mask)
			{
				return false;
			}
			if (award_value != serverDataInfo.award_value)
			{
				return false;
			}
			if (last_award_time != serverDataInfo.last_award_time)
			{
				return false;
			}
			if (idxInfos == null && serverDataInfo.idxInfos != null)
			{
				return false;
			}
			if (idxInfos != null && serverDataInfo.idxInfos == null)
			{
				return false;
			}
			if (idxInfos != null && serverDataInfo.idxInfos != null)
			{
				if (idxInfos.Length != serverDataInfo.idxInfos.Length)
				{
					return false;
				}
				for (int i = 0; i < idxInfos.Length; i++)
				{
					if (!object.Equals(idxInfos[i], serverDataInfo.idxInfos[i]))
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	protected UIDataActivityAwardTempl mTempl;

	private ServerDataInfo mServerData;

	private List<int> mRandomAwardsCosts;

	public UEWelfareActivity(UIDataWelfare uidata, UIDataActivityAwardTempl templ)
	{
		mTempl = templ;
		mUIData = uidata;
		Init();
	}

	protected override void InitRandomWelfare()
	{
		if (mTempl == null || string.IsNullOrEmpty(mTempl.award_price_list))
		{
			return;
		}
		mRandomAwardsCosts = new List<int>();
		string[] array = mTempl.award_price_list.Split(',');
		if (array == null || array.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			int result = 0;
			if (i >= 0 && i < array.Length && !string.IsNullOrEmpty(array[i]))
			{
				int.TryParse(array[i], out result);
			}
			mRandomAwardsCosts.Add(result);
		}
	}

	protected override void InitAwards()
	{
		if (mTempl == null || string.IsNullOrEmpty(mTempl.award_content_id_list))
		{
			return;
		}
		string[] array = mTempl.award_content_id_list.Split(',');
		string[] array2 = mTempl.award_double_vip_list.Split(',');
		string[] array3 = mTempl.threshold_list.Split(',');
		string[] array4 = mTempl.award_charge_id_list.Split(',');
		string[] array5 = mTempl.award_show_vip_level.Split(',');
		string[] array6 = mTempl.award_number_list.Split(',');
		string[] array7 = mTempl.award_price_list.Split(',');
		string[] array8 = mTempl.award_ori_price_list.Split(',');
		string[] array9 = mTempl.award_weight_list.Split(',');
		string[] array10 = mTempl.welfare_card_param.Split(',');
		if (array == null || array.Length <= 0)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			int result;
			if (int.TryParse(array[i], out result))
			{
				list.Add(result);
			}
		}
		if (list == null || list.Count <= 0)
		{
			return;
		}
		mAwards = new BatchAward[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			int result2 = 0;
			if (j >= 0 && j < array2.Length && !string.IsNullOrEmpty(array2[j]))
			{
				int.TryParse(array2[j], out result2);
			}
			int result3 = 0;
			if (j >= 0 && j < array3.Length && !string.IsNullOrEmpty(array3[j]))
			{
				int.TryParse(array3[j], out result3);
			}
			string itemID = null;
			if (j >= 0 && j < array4.Length)
			{
				itemID = array4[j];
			}
			int result4 = 0;
			if (j >= 0 && j < array5.Length && !string.IsNullOrEmpty(array5[j]))
			{
				int.TryParse(array5[j], out result4);
			}
			int result5 = 0;
			if (j >= 0 && j < array6.Length && !string.IsNullOrEmpty(array6[j]))
			{
				int.TryParse(array6[j], out result5);
			}
			int result6 = 0;
			if (j >= 0 && j < array7.Length && !string.IsNullOrEmpty(array7[j]))
			{
				int.TryParse(array7[j], out result6);
			}
			int result7 = 0;
			if (j >= 0 && j < array8.Length && !string.IsNullOrEmpty(array8[j]))
			{
				int.TryParse(array8[j], out result7);
			}
			int result8 = 0;
			if (j >= 0 && j < array9.Length && !string.IsNullOrEmpty(array9[j]))
			{
				int.TryParse(array9[j], out result8);
			}
			int result9 = 0;
			if (mTempl.award_cond != 6 && j >= 0 && j < array10.Length && !string.IsNullOrEmpty(array10[j]))
			{
				int.TryParse(array10[j], out result9);
			}
			mAwards[j] = new BatchAward(this, j, result2, result9, result3, itemID, result4, result5, result6, result7, result8);
			mAwards[j].InitAward(list[j]);
		}
	}

	public override string GetThresholdString()
	{
		if (mTempl != null)
		{
			return mTempl.threshold_list;
		}
		return base.GetThresholdString();
	}

	public override int GetID()
	{
		if (mTempl != null)
		{
			return mTempl.id;
		}
		return base.GetID();
	}

	public override int GetPreActiveId()
	{
		if (mTempl != null)
		{
			return mTempl.pre_activity_id;
		}
		return base.GetPreActiveId();
	}

	public override BatchAward GetSingleAward()
	{
		if (mAwards != null && mAwards.Length >= 1)
		{
			if (GetCondition() != WelfareCondition.COND_OPEN_SERVER)
			{
				return mAwards[0];
			}
			if (mServerData == null)
			{
				return null;
			}
			int num = mServerData.award_value - 1;
			if (num >= 0 && num < mAwards.Length)
			{
				return mAwards[num];
			}
		}
		return null;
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

	public override int GetDefaultShowAwardIndex()
	{
		if (GetCondition() == WelfareCondition.COND_VIP)
		{
			return GetCurVipAwardIndex();
		}
		return base.GetDefaultShowAwardIndex();
	}

	public BatchAward GetFirstUngetedAward()
	{
		if (mAwards != null)
		{
			int firstUngetedAwardIndex = GetFirstUngetedAwardIndex();
			if (firstUngetedAwardIndex >= 0 && firstUngetedAwardIndex < mAwards.Length)
			{
				return mAwards[firstUngetedAwardIndex];
			}
		}
		return null;
	}

	public bool HasGetAllAwards()
	{
		if (mAwards == null)
		{
			return false;
		}
		for (int i = 0; i < mAwards.Length; i++)
		{
			if (mAwards[i] != null && mAwards[i].GetState() != BatchAwardState.Geted)
			{
				return false;
			}
		}
		return true;
	}

	public void SetServerData(ServerDataInfo info)
	{
		bool flag = !object.Equals(mServerData, info);
		mServerData = info;
		if (flag && mOnInfoChanged != null)
		{
			mOnInfoChanged();
		}
	}

	public override bool IsServerDataFormGS()
	{
		return (GetCondition() > WelfareCondition.COND_INST_CHARGE && GetCondition() != WelfareCondition.COND_CONT_CHARGE) || GetCondition() == WelfareCondition.COND_NULL;
	}

	public bool HasServerData()
	{
		return mServerData != null;
	}

	public override bool HasQualification()
	{
		if (mTempl == null)
		{
			return true;
		}
		if (mServerData != null)
		{
			return mServerData.award_qualification > 0;
		}
		return base.HasQualification();
	}

	public override int GetCardLeftDays()
	{
		if (GetCondition() == WelfareCondition.COND_BUY_DAY)
		{
			UEGame game = UEGlobal.GetGame();
			if (game != null)
			{
				int lastAwardTime = GetLastAwardTime();
				int num = GetPeriodTime() / 24;
				if (num == 0 && GetCardType() == WelfareCardType.WeekCard)
				{
					num = 7;
				}
				if (num == 0 && GetCardType() == WelfareCardType.NormalMonthCard)
				{
					num = 30;
				}
				if (GetCardType() == WelfareCardType.LifeTimeCard && HasServerData())
				{
					return int.MaxValue;
				}
				if (lastAwardTime > 0)
				{
					return GetLeftDaysForCard(lastAwardTime - game.TimeZonebias * 60, game.GetServGMTTime() - game.TimeZonebias * 60, num);
				}
			}
		}
		return base.GetCardLeftDays();
	}

	public int GetLastAwardTime()
	{
		if (mServerData != null)
		{
			return mServerData.last_award_time;
		}
		return -1;
	}

	public override WelfareCardType GetCardType()
	{
		if (mTempl != null && mTempl.award_cond == 12 && mTempl.award_cond_param1 > -1 && mTempl.award_cond_param1 < 6)
		{
			return (WelfareCardType)mTempl.award_cond_param1;
		}
		return base.GetCardType();
	}

	private int GetLeftDaysForCard(int startTime, int curServerTime, int lastDays)
	{
		DateTime dateTime = UETimeUtil.MakeTime(startTime).AddDays(lastDays);
		DateTime dateTime2 = UETimeUtil.MakeTime(curServerTime);
		if (dateTime.Hour >= 5)
		{
			dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 5, 0, 0);
		}
		else
		{
			dateTime = dateTime.AddDays(-1.0);
			dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 5, 0, 0);
		}
		return (dateTime - dateTime2).Days;
	}

	public override ActivityState GetState()
	{
		if (mTempl != null && !CheckSpecialLimit(mTempl.GetInvisibleServer(), (ReturnServerShowType)mTempl.visible_server, (ReturnRoleShowType)mTempl.visible_role))
		{
			return ActivityState.OutofDate;
		}
		switch (GetCondition())
		{
		case WelfareCondition.COND_OPEN_SERVER:
			if (mServerData == null || ((1 << mServerData.award_value - 1) & mServerData.award_mask) <= 0)
			{
				return ActivityState.OutofDate;
			}
			return ActivityState.Doing;
		case WelfareCondition.COND_ACC_SIGN_IN:
			return ActivityState.Doing;
		default:
		{
			ActivityState activityState = GetStateByTime();
			if (activityState == ActivityState.Doing && IsHideIfAllAwardsGeted() && activityState != ActivityState.Delay)
			{
				if (mServerData == null)
				{
					activityState = ActivityState.NotBuy;
				}
				else if (GetAwardCountByState(BatchAwardState.Geted) == mAwards.Length)
				{
					activityState = ActivityState.OutofDate;
				}
			}
			return activityState;
		}
		}
	}

	public override BatchAwardState GetAwardStateByIndex(int index)
	{
		if (mServerData != null)
		{
			switch (GetCondition())
			{
			case WelfareCondition.COND_BUY:
			case WelfareCondition.COND_BLACK_CAT:
				if (((1 << index) & mServerData.award_idx) == 0)
				{
					return BatchAwardState.Unfinished;
				}
				break;
			case WelfareCondition.COND_VIP:
			{
				BatchAward award = GetAward(index);
				if (award != null)
				{
					if (award.GetNumber() > 0)
					{
						return BatchAwardState.Unfinished;
					}
					return BatchAwardState.Geted;
				}
				break;
			}
			case WelfareCondition.COND_OPEN_SERVER:
				if (((1 << mServerData.award_value - 1) & mServerData.award_mask) > 0)
				{
					return BatchAwardState.Unfinished;
				}
				return BatchAwardState.Geted;
			default:
				if (index > mServerData.award_idx)
				{
					return BatchAwardState.Unfinished;
				}
				break;
			}
			if (((1 << index) & mServerData.award_mask) != 0)
			{
				return BatchAwardState.Ungeted;
			}
			return BatchAwardState.Geted;
		}
		return base.GetAwardStateByIndex(index);
	}

	public override int GetAwardIndex()
	{
		if (mServerData != null)
		{
			return mServerData.award_idx;
		}
		if (GetCondition() == WelfareCondition.COND_CONT_CHARGE)
		{
			return -1;
		}
		return base.GetAwardIndex();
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

	protected override int GetDelayTime()
	{
		if (mTempl != null)
		{
			return mTempl.delay;
		}
		return base.GetDelayTime();
	}

	protected override int GetPeriodTime()
	{
		if (mTempl != null)
		{
			return mTempl.period;
		}
		return base.GetPeriodTime();
	}

	protected override OpenTimeType GetOpenTimeType()
	{
		if (mTempl != null)
		{
			return (OpenTimeType)mTempl.open_time_type;
		}
		return base.GetOpenTimeType();
	}

	public override int GetParam1()
	{
		if (mTempl != null)
		{
			return mTempl.award_cond_param1;
		}
		return base.GetParam1();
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

	public override WelfareCondition GetCondition()
	{
		if (mTempl != null)
		{
			return (WelfareCondition)mTempl.award_cond;
		}
		return base.GetCondition();
	}

	public int GetDelayLeftSeconds()
	{
		DateTime startTime;
		DateTime endTime;
		DateTime previewTime;
		DateTime delayEndTime;
		GetTime(out startTime, out endTime, out previewTime, out delayEndTime);
		return (int)(delayEndTime - UETimeUtil.GetServDateTime()).TotalSeconds;
	}

	public override void GetTime(out DateTime startTime, out DateTime endTime, out DateTime previewTime, out DateTime delayEndTime)
	{
		startTime = DateTime.MinValue;
		endTime = DateTime.MaxValue;
		previewTime = DateTime.MinValue;
		delayEndTime = DateTime.MinValue;
		switch (GetOpenTimeType())
		{
		case OpenTimeType.AbsoluteTime:
			startTime = GetBeginTime();
			endTime = GetEndTime();
			break;
		case OpenTimeType.RelativeToServerOpen:
		case OpenTimeType.RelativeToRoleCreate:
		case OpenTimeType.RelativeToServerMerge:
		case OpenTimeType.RelativeToReturnTIme:
			if (GetOpenTimeType() == OpenTimeType.RelativeToServerOpen)
			{
				startTime = UEWelfareUtil.GetServerOpenDateTime();
			}
			else if (GetOpenTimeType() == OpenTimeType.RelativeToRoleCreate)
			{
				startTime = UEWelfareUtil.GetRoleCreateDateTime();
			}
			else if (GetOpenTimeType() == OpenTimeType.RelativeToServerMerge)
			{
				startTime = UEWelfareUtil.GetServerMerageDateTime();
			}
			else if (GetOpenTimeType() == OpenTimeType.RelativeToReturnTIme)
			{
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (hostPlayer != null)
				{
					startTime = UETimeUtil.MakeTime(hostPlayer.last_return_time);
				}
			}
			if (GetPeriodTime() == 0)
			{
				endTime = DateTime.MaxValue;
			}
			else
			{
				endTime = startTime.AddHours(GetPeriodTime());
			}
			if (GetOpenTimeType() == OpenTimeType.RelativeToServerMerge && mTempl != null)
			{
				DateTime dateTimeByStr = GetDateTimeByStr(mTempl.time_begin);
				DateTime dateTimeByStr2 = GetDateTimeByStr(mTempl.time_end);
				if (CommonUtility.CompareDateTime(dateTimeByStr, startTime) > 0)
				{
					startTime = dateTimeByStr;
				}
				if (CommonUtility.CompareDateTime(dateTimeByStr2, endTime) < 0)
				{
					endTime = dateTimeByStr2;
				}
				if (CommonUtility.CompareDateTime(startTime, endTime) > 0)
				{
					startTime = DateTime.MaxValue;
					endTime = DateTime.MinValue;
				}
			}
			break;
		}
		if (startTime != DateTime.MinValue && startTime != DateTime.MaxValue)
		{
			if (mUIData != null)
			{
				previewTime = startTime.AddHours(-mUIData.pre_notice_time);
			}
			delayEndTime = startTime.AddHours(GetDelayTime());
		}
		else
		{
			previewTime = startTime;
			delayEndTime = startTime;
		}
	}

	public override int GetCurValue()
	{
		if (mServerData != null && mServerData.award_value >= 0)
		{
			return mServerData.award_value;
		}
		return base.GetCurValue();
	}

	protected override int GetCurValueFromLocal()
	{
		UEWelfareMan welfareMan = UEGlobal.GetWelfareMan();
		if (welfareMan != null)
		{
			switch (GetCondition())
			{
			case WelfareCondition.COND_ACC_SIGN_IN:
			{
				UEWelfareActivity signInActivity = welfareMan.GetSignInActivity();
				if (signInActivity != null)
				{
					return signInActivity.GetAwardCountByState(BatchAwardState.Geted);
				}
				break;
			}
			case WelfareCondition.COND_FIGHT_VALUE:
				if (UEGlobal.GetHostPlayer() != null)
				{
					return UEGlobal.GetHostPlayer().FightPower;
				}
				break;
			case WelfareCondition.COND_LEVEL:
				if (UEGlobal.GetHostPlayer() != null)
				{
					return UEGlobal.GetHostPlayer().Level;
				}
				break;
			}
		}
		return base.GetCurValueFromLocal();
	}

	public override int GetPrice()
	{
		if (GetCondition() == WelfareCondition.COND_RAND)
		{
			return GetRandomBuyCostThisTime();
		}
		return base.GetPrice();
	}

	public override int GetServerNumber(int index)
	{
		if (mServerData != null && mServerData.idxInfos != null && mServerData.idxInfos.Length > 0)
		{
			for (int i = 0; i < mServerData.idxInfos.Length; i++)
			{
				if (mServerData.idxInfos[i].idx == index)
				{
					return mServerData.idxInfos[i].number;
				}
			}
		}
		return base.GetServerNumber(index);
	}

	public int GetRandomBuyLeftTimes()
	{
		if (mRandomAwardsCosts != null)
		{
			return mRandomAwardsCosts.Count - GetRandomBuyTimes();
		}
		return -1;
	}

	private int GetRandomBuyTimes()
	{
		if (mRandomAwardsCosts != null && mServerData != null)
		{
			return mServerData.award_value;
		}
		return 0;
	}

	private int GetRandomBuyCostThisTime()
	{
		if (mRandomAwardsCosts != null)
		{
			int randomBuyTimes = GetRandomBuyTimes();
			if (randomBuyTimes >= 0 && randomBuyTimes < mRandomAwardsCosts.Count)
			{
				return mRandomAwardsCosts[randomBuyTimes];
			}
		}
		return -1;
	}

	public CostType GetCostType(ref uint itemId)
	{
		switch (GetCondition())
		{
		case WelfareCondition.COND_VIP:
		case WelfareCondition.COND_OPEN_SERVER:
			if (GetParam2() == 0)
			{
				return CostType.BindCash;
			}
			return CostType.Cash;
		case WelfareCondition.COND_RAND:
			switch (GetParam2())
			{
			case 0:
				return CostType.BindCash;
			case 1:
				return CostType.Cash;
			case 2:
				return CostType.OnlyBindCash;
			case 3:
				itemId = (uint)GetParam3();
				return CostType.Item;
			}
			break;
		}
		return CostType.Default;
	}

	public string GetCostIcon()
	{
		uint itemId = 0u;
		CostType costType = GetCostType(ref itemId);
		string result = string.Empty;
		if (costType == CostType.BindCash || costType == CostType.OnlyBindCash)
		{
			result = "common_ico_diamond_blue";
		}
		if (costType == CostType.Cash)
		{
			result = "common_ico_diamond_gold";
		}
		if (costType == CostType.Item)
		{
			result = UEDataUtil.GetFileIcon(itemId);
		}
		return result;
	}

	public override bool IsOpenServerAwardIndex(int awardIdx)
	{
		if (mServerData != null)
		{
			return mServerData.award_value - 1 == awardIdx;
		}
		return base.IsOpenServerAwardIndex(awardIdx);
	}

	public override bool MeetPushCondition()
	{
		if (GetState() == ActivityState.OutofDate)
		{
			return false;
		}
		if (mPushAwardConds == null || mPushAwardConds.Length <= 0)
		{
			return true;
		}
		if (mPushAwardConds.Length == 1 && mPushAwardConds[0] != null)
		{
			if (mPushAwardConds[0].index == -2)
			{
				return true;
			}
			if (mPushAwardConds[0].index == -1)
			{
				if (mServerData != null)
				{
					for (int i = 0; i <= GetAwardCount(); i++)
					{
						if (!mPushAwardConds[0].MeetAwardState(GetAwardStateByIndex(i)))
						{
							return false;
						}
					}
				}
				return true;
			}
		}
		for (int j = 0; j < mPushAwardConds.Length; j++)
		{
			if (mPushAwardConds[j] != null && mPushAwardConds[j].MeetAwardState(GetAwardStateByIndex(mPushAwardConds[j].index)))
			{
				return true;
			}
		}
		return false;
	}

	public override WelfareType GetWelfareType()
	{
		return WelfareType.WELFARE_ACTIVITY;
	}

	public override bool CanShowRed(ref DlgButton.RedPointType redPointType)
	{
		redPointType = DlgButton.RedPointType.Red;
		if (IsOpenServerActivity())
		{
			return HasCanShowAward() && UEGlobal.GetPlayerLevel() >= GetOpenServerActivityMinPlayerLevel() && GetState() != ActivityState.OutofDate;
		}
		if (GetCondition() != WelfareCondition.COND_SIGN_IN)
		{
			if (IsNew())
			{
				redPointType = DlgButton.RedPointType.New;
				return true;
			}
			if (HasUngetedAward())
			{
				redPointType = DlgButton.RedPointType.Yellow;
				return true;
			}
			redPointType = DlgButton.RedPointType.TimeLimit;
			return IsTimeLimit();
		}
		return base.CanShowRed(ref redPointType);
	}

	public override bool IsContinueCharge()
	{
		if (GetCondition() == WelfareCondition.COND_CONT_CHARGE)
		{
			return true;
		}
		return base.IsContinueCharge();
	}

	public override bool HasFinishCurAward()
	{
		if (mServerData != null)
		{
			return mServerData.award_cur_finish_state > 0;
		}
		return base.HasFinishCurAward();
	}
}
