using System;
using System.Collections.Generic;
using UEEngine;
using UEWelfare;

public class UEWelfareBase
{
	public enum WelfareRestraintType
	{
		AllServerVisible = 0,
		SelectServersVisible = 1,
		SelectServersInVisible = 2,
		Count = 3
	}

	public enum LeftTimeFormart
	{
		Default = 0,
		Days = 1,
		Second = 2
	}

	public enum ActivityState
	{
		Preview = 0,
		NotBuy = 1,
		Delay = 2,
		Doing = 3,
		OutofDate = 4
	}

	public enum ReturnServerShowType
	{
		AllServer = 0,
		NormalServer = 1,
		ReturnServer = 2
	}

	public enum ReturnRoleShowType
	{
		AllRole = 0,
		NormalRole = 1,
		ReturnRole = 2
	}

	protected class PushAwardCondition
	{
		public int index;

		public int state;

		public bool MeetAwardState(BatchAwardState awardState)
		{
			if (state == 3)
			{
				if (awardState == BatchAwardState.Unfinished || awardState == BatchAwardState.Geted)
				{
					return true;
				}
				return false;
			}
			return state == (int)awardState;
		}
	}

	protected UIDataWelfare mUIData;

	protected BatchAward[] mAwards;

	protected Action mOnInfoChanged;

	protected Dictionary<string, DateTime> mDataTimeCache = new Dictionary<string, DateTime>();

	protected PushAwardCondition[] mPushAwardConds;

	protected bool mIsNew;

	protected ActivityState mLastState;

	protected List<Action> mActionList = new List<Action>();

	protected List<BatchAward> mAwardLst = new List<BatchAward>();

	public UEWelfareBase()
	{
	}

	public UEWelfareBase(UIDataWelfare uidata)
	{
		mUIData = uidata;
		Init();
	}

	public virtual void SetOnInfoChangeCallback(Action onInfoChanged, bool add = true)
	{
		if (add)
		{
			if (!mActionList.Contains(onInfoChanged))
			{
				mOnInfoChanged = (Action)Delegate.Combine(mOnInfoChanged, onInfoChanged);
				mActionList.Add(onInfoChanged);
			}
		}
		else
		{
			mActionList.Clear();
			mOnInfoChanged = onInfoChanged;
		}
	}

	public void ClearInfoChangeCallBack()
	{
		mActionList.Clear();
	}

	public void RemoveInfoChangeCallback(Action onInfoChanged)
	{
		if (onInfoChanged != null)
		{
			mOnInfoChanged = (Action)Delegate.Remove(mOnInfoChanged, onInfoChanged);
			mActionList.Remove(onInfoChanged);
		}
	}

	public List<BatchAward> GetAwards()
	{
		mAwardLst.Clear();
		if (mAwards != null)
		{
			for (int i = 0; i < mAwards.Length; i++)
			{
				if (mAwards[i] != null && mAwards[i].CanShow())
				{
					mAwardLst.Add(mAwards[i]);
				}
			}
		}
		return mAwardLst;
	}

	public bool HasCanShowAward()
	{
		if (mAwards != null)
		{
			for (int i = 0; i < mAwards.Length; i++)
			{
				if (mAwards[i] != null && mAwards[i].CanShow())
				{
					return true;
				}
			}
		}
		return false;
	}

	public BatchAward GetAward(int index)
	{
		if (mAwards != null && index >= 0 && index < mAwards.Length && mAwards[index] != null && mAwards[index].CanShow())
		{
			return mAwards[index];
		}
		return null;
	}

	public BatchAward GetCurVipAward()
	{
		if (UEGlobal.GetVipInfo() != null)
		{
			List<BatchAward> awards = GetAwards();
			for (int i = 0; i < awards.Count; i++)
			{
				if (awards[i] != null && awards[i].GetCurVip() == UEGlobal.GetVipInfo().VipLevel)
				{
					return awards[i];
				}
			}
		}
		return null;
	}

	public int GetCurVipAwardIndex()
	{
		if (UEGlobal.GetVipInfo() != null)
		{
			List<BatchAward> awards = GetAwards();
			for (int i = 0; i < awards.Count; i++)
			{
				if (awards[i] != null && awards[i].GetCurVip() == UEGlobal.GetVipInfo().VipLevel)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public BatchAward GetNextVipAward()
	{
		if (UEGlobal.GetVipInfo() != null)
		{
			List<BatchAward> awards = GetAwards();
			int num = -1;
			for (int i = 0; i < awards.Count; i++)
			{
				if (awards[i] != null)
				{
					if (awards[i].GetThreshold() == UEGlobal.GetVipInfo().VipLevel)
					{
						num = i + 1;
						break;
					}
					if (awards[i].GetThreshold() > UEGlobal.GetVipInfo().VipLevel)
					{
						num = i;
						break;
					}
				}
			}
			if (num >= 0 && num < awards.Count)
			{
				return awards[num];
			}
		}
		return null;
	}

	public List<BatchAward> GetVipAwards()
	{
		List<BatchAward> list = new List<BatchAward>();
		if (mAwards != null)
		{
			for (int i = 0; i < mAwards.Length; i++)
			{
				if (mAwards[i] != null && mAwards[i].CanShow())
				{
					list.Add(mAwards[i]);
				}
			}
		}
		return list;
	}

	public virtual BatchAward GetSingleAward()
	{
		if (mAwards != null && mAwards.Length >= 1)
		{
			return mAwards[0];
		}
		return null;
	}

	public virtual void Init()
	{
		InitAwards();
		InitPushAwardConditions();
		mLastState = GetState();
		InitRandomWelfare();
	}

	protected virtual void InitAwards()
	{
	}

	private void InitPushAwardConditions()
	{
		if (mUIData == null || string.IsNullOrEmpty(mUIData.push_award_indexs))
		{
			return;
		}
		string[] array = mUIData.push_award_indexs.Split(',');
		string[] array2 = mUIData.push_award_states.Split(',');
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
		mPushAwardConds = new PushAwardCondition[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			int result2 = 2;
			if (j >= 0 && j < array2.Length && !string.IsNullOrEmpty(array2[j]))
			{
				int.TryParse(array2[j], out result2);
			}
			mPushAwardConds[j] = new PushAwardCondition();
			mPushAwardConds[j].index = list[j];
			mPushAwardConds[j].state = result2;
		}
	}

	protected virtual void InitRandomWelfare()
	{
	}

	public string GetName()
	{
		if (mUIData != null)
		{
			return UEUITools.GetTextByPlatfrom(mUIData.name);
		}
		return string.Empty;
	}

	public string GetTitle1()
	{
		if (mUIData != null)
		{
			return UEUITools.GetTextByPlatfrom(mUIData.title1);
		}
		return string.Empty;
	}

	public string GetTitle2()
	{
		if (mUIData != null)
		{
			return UEUITools.GetTextByPlatfrom(mUIData.title2);
		}
		return string.Empty;
	}

	public string GetIcon()
	{
		if (mUIData != null)
		{
			return UEUITools.GetTextByPlatfrom(mUIData.icon);
		}
		return string.Empty;
	}

	public string GetIcon2()
	{
		if (mUIData != null)
		{
			return UEUITools.GetTextByPlatfrom(mUIData.icon2);
		}
		return string.Empty;
	}

	public string GetDesc1()
	{
		if (mUIData != null)
		{
			return UEUITools.GetTextByPlatfrom(mUIData.desc1);
		}
		return string.Empty;
	}

	public string GetDesc2()
	{
		return (mUIData == null) ? string.Empty : GetDescWithTime(mUIData.desc2);
	}

	public string GetDesc3()
	{
		return (mUIData == null) ? string.Empty : GetDescWithTime(mUIData.desc3);
	}

	public string GetDesc4()
	{
		return (mUIData == null) ? string.Empty : GetDescWithTime(mUIData.desc4);
	}

	public string GetDesc5()
	{
		return (mUIData == null) ? string.Empty : GetDescWithTime(mUIData.desc5);
	}

	public virtual string GetThresholdString()
	{
		return string.Empty;
	}

	protected string GetDescWithTime(string desc)
	{
		desc = UEUITools.GetTextByPlatfrom(desc);
		try
		{
			if (!desc.Contains("{0}"))
			{
				return desc;
			}
			if (!string.IsNullOrEmpty(GetLeftTimeDesc()))
			{
				return string.Format(desc, GetLeftTimeDesc());
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("GetDesc Error : desc == " + desc + "\n" + ex.ToString());
		}
		return desc;
	}

	public string GetBgIcon(bool isPop)
	{
		if (mUIData != null)
		{
			if (mUIData.pop_if_login_role && isPop)
			{
				return UEUITools.GetTextByPlatfrom(mUIData.pop_bg);
			}
			return UEUITools.GetTextByPlatfrom(mUIData.bg);
		}
		return string.Empty;
	}

	public int GetLinkID()
	{
		if (mUIData != null)
		{
			return mUIData.link_id;
		}
		return -1;
	}

	public int GetWelfareID()
	{
		if (mUIData != null)
		{
			return mUIData.id;
		}
		return -1;
	}

	public virtual int GetID()
	{
		if (mUIData != null)
		{
			return mUIData.active_id;
		}
		return -1;
	}

	public virtual int GetPreActiveId()
	{
		return 0;
	}

	public virtual int GetFirstUngetedAwardIndex()
	{
		return -1;
	}

	public virtual int GetDefaultShowAwardIndex()
	{
		return GetFirstUngetedAwardIndex();
	}

	public virtual int[] GetUngetedAwardsIndex()
	{
		List<int> list = new List<int>();
		return list.ToArray();
	}

	public virtual bool HasUngetedAward()
	{
		return GetFirstUngetedAwardIndex() >= 0;
	}

	public string GetRefAwardPanelName()
	{
		if (mUIData != null)
		{
			return mUIData.award_ui_name;
		}
		return string.Empty;
	}

	public string GetRefBuyPanelName()
	{
		if (mUIData != null)
		{
			return mUIData.buy_ui_name;
		}
		return string.Empty;
	}

	public virtual bool IsServerDataFormGS()
	{
		return true;
	}

	public virtual bool HasQualification()
	{
		if (!HasSpecialBuyDlg())
		{
			return true;
		}
		return false;
	}

	protected bool HasSpecialBuyDlg()
	{
		if (mUIData != null)
		{
			return !string.IsNullOrEmpty(mUIData.buy_ui_name);
		}
		return false;
	}

	public virtual int GetCardLeftDays()
	{
		return -1;
	}

	public virtual WelfareCardType GetCardType()
	{
		return WelfareCardType.Invalid;
	}

	protected bool IsHideIfAllAwardsGeted()
	{
		if (GetID() == 6)
		{
			return true;
		}
		if (mUIData != null)
		{
			return mUIData.hide_if_all_awards_geted;
		}
		return false;
	}

	public bool IsPopIfLogin()
	{
		if (mUIData != null)
		{
			return mUIData.pop_if_login_role;
		}
		return false;
	}

	public virtual ActivityState GetState()
	{
		return ActivityState.Doing;
	}

	protected bool CheckSpecialLimit(List<int> invisible, ReturnServerShowType severVisible, ReturnRoleShowType roleVisibel)
	{
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (severVisible != ReturnServerShowType.AllServer && serverListMan != null && ((severVisible == ReturnServerShowType.NormalServer && serverListMan.IsReturnServer) || (severVisible == ReturnServerShowType.ReturnServer && !serverListMan.IsReturnServer)))
		{
			return false;
		}
		if (invisible != null && serverListMan != null && serverListMan.SelectInfo != null)
		{
			for (int i = 0; i < invisible.Count; i++)
			{
				if (invisible[i] == serverListMan.SelectInfo.ServerClusterId)
				{
					return false;
				}
			}
		}
		if (roleVisibel != ReturnRoleShowType.AllRole)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && ((roleVisibel == ReturnRoleShowType.NormalRole && hostPlayer.is_return_role) || (roleVisibel == ReturnRoleShowType.ReturnRole && !hostPlayer.is_return_role)))
			{
				return false;
			}
		}
		return true;
	}

	public ActivityState GetStateByTime()
	{
		DateTime servDateTime = UETimeUtil.GetServDateTime();
		DateTime startTime;
		DateTime endTime;
		DateTime previewTime;
		DateTime delayEndTime;
		GetTime(out startTime, out endTime, out previewTime, out delayEndTime);
		if (CommonUtility.CompareDateTime(servDateTime, previewTime) < 0 || CommonUtility.CompareDateTime(servDateTime, endTime) > 0)
		{
			return ActivityState.OutofDate;
		}
		if (CommonUtility.CompareDateTime(servDateTime, startTime) < 0)
		{
			return ActivityState.Preview;
		}
		if (CommonUtility.CompareDateTime(servDateTime, delayEndTime) < 0)
		{
			return ActivityState.Delay;
		}
		if (HasQualification())
		{
			return ActivityState.Doing;
		}
		return ActivityState.NotBuy;
	}

	public virtual BatchAwardState GetAwardStateByIndex(int index)
	{
		return BatchAwardState.Unfinished;
	}

	public virtual void GetTime(out DateTime startTime, out DateTime endTime, out DateTime previewTime, out DateTime delayEndTime)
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
			break;
		}
		if (startTime != DateTime.MinValue && startTime != DateTime.MaxValue)
		{
			if (mUIData != null)
			{
				previewTime = startTime.AddHours(-mUIData.pre_notice_time);
			}
			else
			{
				previewTime = startTime;
			}
			delayEndTime = startTime.AddHours(GetDelayTime());
		}
		else
		{
			previewTime = startTime;
			delayEndTime = startTime;
		}
	}

	public virtual int GetAwardIndex()
	{
		return 0;
	}

	public int GetItemAwardCount(int[] awardIndexArray)
	{
		int num = 0;
		if (awardIndexArray == null || awardIndexArray.Length == 0)
		{
			return 0;
		}
		List<BatchAward> awards = GetAwards();
		if (awards != null)
		{
			for (int i = 0; i < awardIndexArray.Length; i++)
			{
				if (i >= 0 && i < awards.Count && awards[i] != null)
				{
					num += awards[i].GetAwardCountByType(AwardType.Item);
				}
			}
		}
		return num;
	}

	protected DateTime GetDateTimeByStr(string timeStr)
	{
		DateTime value;
		if (!mDataTimeCache.TryGetValue(timeStr, out value))
		{
			value = CommonUtility.ConverStringToDateTime(timeStr, true);
			mDataTimeCache.Add(timeStr, value);
		}
		return value;
	}

	protected virtual DateTime GetBeginTime()
	{
		return default(DateTime);
	}

	protected virtual DateTime GetEndTime()
	{
		return default(DateTime);
	}

	protected virtual int GetDelayTime()
	{
		return 0;
	}

	protected virtual int GetPeriodTime()
	{
		return 0;
	}

	protected virtual OpenTimeType GetOpenTimeType()
	{
		return OpenTimeType.Unlimited;
	}

	public virtual int GetParam1()
	{
		return 0;
	}

	public virtual int GetParam2()
	{
		return 0;
	}

	public virtual int GetParam3()
	{
		return 0;
	}

	public virtual WelfareCondition GetCondition()
	{
		return WelfareCondition.COND_NULL;
	}

	public int GetAwardCountByState(BatchAwardState batchAwardState)
	{
		int num = 0;
		if (mAwards != null)
		{
			for (int i = 0; i < mAwards.Length; i++)
			{
				if (mAwards[i] != null && mAwards[i].GetState() == batchAwardState)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetAwardCount()
	{
		if (mAwards != null)
		{
			return mAwards.Length;
		}
		return 0;
	}

	public int GetLeftSeconds()
	{
		DateTime startTime;
		DateTime endTime;
		DateTime previewTime;
		DateTime delayEndTime;
		GetTime(out startTime, out endTime, out previewTime, out delayEndTime);
		return (int)(endTime - UETimeUtil.GetServDateTime()).TotalSeconds;
	}

	public string GetLeftTimeDesc(LeftTimeFormart format = LeftTimeFormart.Default)
	{
		switch (format)
		{
		case LeftTimeFormart.Days:
			return UIUtility.TimeToStringDays(GetLeftSeconds());
		case LeftTimeFormart.Second:
			return UIUtility.TimeToString(GetLeftSeconds());
		default:
			return UIUtility.TimeToString2(GetLeftSeconds());
		}
	}

	public string GetCondBtnText()
	{
		return UEGlobal.GetString("WELFARE_COND_" + (int)GetCondition() + "_BTN");
	}

	public string GetCondLeftDesc()
	{
		return UEGlobal.GetString("WELFARE_COND_" + (int)GetCondition() + "_LEFT_DESC");
	}

	public string GetCondParam2Desc()
	{
		return UEGlobal.GetString("WELFARE_COND_" + (int)GetCondition() + "_PARAM_" + GetParam2());
	}

	public void DoLink(string linkParam)
	{
		if (GetLinkID() > 0)
		{
			if (UEGlobal.GetLinkOperateMan() != null)
			{
				UEGlobal.GetLinkOperateMan().LinkOperate(GetLinkID(), string.Empty);
			}
		}
		else if (GetLinkID() == -2)
		{
			UEGlobal.BuyItem(linkParam);
		}
	}

	public virtual int GetCurValue()
	{
		return GetCurValueFromLocal();
	}

	protected virtual int GetCurValueFromLocal()
	{
		return 0;
	}

	public virtual int GetPrice()
	{
		return GetParam2();
	}

	public int GetPushPriority()
	{
		if (mUIData != null)
		{
			return mUIData.push_priority;
		}
		return 0;
	}

	public virtual bool MeetPushCondition()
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
				return true;
			}
		}
		for (int i = 0; i < mPushAwardConds.Length; i++)
		{
			if (mPushAwardConds[i] != null && mPushAwardConds[i].MeetAwardState(GetAwardStateByIndex(mPushAwardConds[i].index)))
			{
				return true;
			}
		}
		return false;
	}

	public string GetPushName()
	{
		if (!string.IsNullOrEmpty(GetName()))
		{
			return GetName();
		}
		if (!string.IsNullOrEmpty(GetTitle1()))
		{
			return GetTitle1();
		}
		if (!string.IsNullOrEmpty(GetTitle2()))
		{
			return GetTitle2();
		}
		return null;
	}

	public bool CheckNewMark()
	{
		if (GetOpenTimeType() == OpenTimeType.AbsoluteTime)
		{
			if (mIsNew)
			{
				return true;
			}
			if (mLastState == ActivityState.OutofDate)
			{
				ActivityState state = GetState();
				if (state != ActivityState.OutofDate)
				{
					mIsNew = true;
					return true;
				}
				mLastState = state;
			}
		}
		return false;
	}

	public bool IsNew()
	{
		return mIsNew;
	}

	public void ClearNewMark()
	{
		mIsNew = false;
	}

	public bool IsTimeLimit()
	{
		if (GetOpenTimeType() == OpenTimeType.Unlimited)
		{
			return false;
		}
		if ((GetOpenTimeType() == OpenTimeType.RelativeToRoleCreate || GetOpenTimeType() == OpenTimeType.RelativeToServerOpen || GetOpenTimeType() == OpenTimeType.RelativeToServerMerge || GetOpenTimeType() == OpenTimeType.RelativeToReturnTIme) && GetPeriodTime() == 0)
		{
			return false;
		}
		return true;
	}

	public virtual int GetServerNumber(int index)
	{
		return -1;
	}

	public bool IsBuyBackActivity()
	{
		return GetWelfareType() == WelfareType.WELFARE_BUYBACK;
	}

	public bool IsOpenServerActivity()
	{
		return GetCondition() == WelfareCondition.COND_OPEN_SERVER;
	}

	public bool IsMultiWelfare()
	{
		return GetWelfareType() == WelfareType.WELFARE_MULTI_WELFARE;
	}

	public int GetOpenServerActivityMinPlayerLevel()
	{
		return GetParam1();
	}

	public virtual bool IsOpenServerAwardIndex(int awardIdx)
	{
		return false;
	}

	public WelfareShowType GetWelfareShowType()
	{
		if (mUIData != null)
		{
			return (WelfareShowType)mUIData.welfare_show_type;
		}
		return WelfareShowType.INVALID;
	}

	public virtual WelfareType GetWelfareType()
	{
		if (mUIData != null)
		{
			return (WelfareType)mUIData.welfare_type;
		}
		return WelfareType.INVALID;
	}

	public int GetRankNum()
	{
		if (mUIData != null)
		{
			return mUIData.rank_num;
		}
		return 0;
	}

	public virtual bool CanShowRed(ref DlgButton.RedPointType redPointType)
	{
		redPointType = DlgButton.RedPointType.Red;
		return false;
	}

	public virtual bool IsContinueCharge()
	{
		return false;
	}

	public virtual bool HasFinishCurAward()
	{
		return false;
	}
}
