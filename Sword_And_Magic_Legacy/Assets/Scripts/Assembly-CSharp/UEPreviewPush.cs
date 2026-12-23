using System;
using System.Collections.Generic;
using System.Linq;
using UEWelfare;

public class UEPreviewPush
{
	public enum TRIGGER_TYPE
	{
		TRIGGER_LOGIN = 0,
		TRIGGER_UPGRADE = 1,
		TRIGGER_COMPLETE_TASK = 2
	}

	public enum LIMIT_TYPE
	{
		LIMIT_NONE = 0,
		LIMIT_MONTH_CARD = 1,
		LIMIT_LIFE_CARD = 2,
		LIMIT_ACTIVITY = 3
	}

	public enum OpenTimeType
	{
		Unlimited = 0,
		AbsoluteTime = 1,
		RelativeToServerOpen = 2,
		RelativeToRoleCreate = 3,
		RelativeToServerMerge = 4
	}

	private Dictionary<string, DateTime> mDataTimeCache = new Dictionary<string, DateTime>();

	private Dictionary<int, UIDataPreviewPush> mWaitPush = new Dictionary<int, UIDataPreviewPush>();

	private Dictionary<int, List<UIDataPreviewPush>> mLayerPush = new Dictionary<int, List<UIDataPreviewPush>>();

	private bool mLoginTrigger;

	private UECounter mTickCounter;

	private void TryTriggerLogin()
	{
		if (!UEDistrictConf.IsOpenPreviewPush() || mLoginTrigger)
		{
			return;
		}
		UEConfig config = UEGlobal.GetConfig();
		if (config != null && !config.IsDefaultState && UEGlobal.GetGame().GetServOpenStampTime() != 0)
		{
			TriggerPush(TRIGGER_TYPE.TRIGGER_LOGIN);
			mLoginTrigger = true;
			if (config != null && config.PushData != null)
			{
				config.PushData.ClearOutTime();
			}
		}
	}

	public void TriggerPush(TRIGGER_TYPE triggerType, int taskId = 0)
	{
		if (!UEDistrictConf.IsOpenPreviewPush())
		{
			return;
		}
		List<UIDataPreviewPush> lstPreviewPush = UIDataUtil.GetLstPreviewPush();
		for (int i = 0; i < lstPreviewPush.Count; i++)
		{
			if (lstPreviewPush[i].triggerType == (int)triggerType && (triggerType != TRIGGER_TYPE.TRIGGER_UPGRADE || lstPreviewPush[i].triggerParam == UEGlobal.GetHostPlayerLevel()) && (triggerType != TRIGGER_TYPE.TRIGGER_COMPLETE_TASK || lstPreviewPush[i].triggerParam == taskId) && CheckLimit(lstPreviewPush[i]) && !mWaitPush.ContainsKey(lstPreviewPush[i].id))
			{
				mWaitPush[lstPreviewPush[i].id] = lstPreviewPush[i];
				if (!mLayerPush.ContainsKey(lstPreviewPush[i].layer))
				{
					mLayerPush[lstPreviewPush[i].layer] = new List<UIDataPreviewPush>();
				}
				mLayerPush[lstPreviewPush[i].layer].Add(lstPreviewPush[i]);
			}
		}
	}

	private bool CheckLimit(UIDataPreviewPush data)
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config == null)
		{
			return false;
		}
		List<UEConfig.PushInfo> loginDatas = config.PushData.LoginDatas;
		for (int i = 0; i < loginDatas.Count; i++)
		{
			if (loginDatas[i].id == data.id)
			{
				if (UETimeUtil.InSameDay(UEGlobal.GetGame().GetServGMTTime(), loginDatas[i].time, true))
				{
					return false;
				}
				break;
			}
		}
		if (data.timeType != 0 && UEGlobal.GetGame() != null)
		{
			DateTime startTime;
			DateTime endTime;
			GetTime(data, out startTime, out endTime);
			DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
			if ((servLocalTime - startTime).TotalMilliseconds < 0.0)
			{
				return false;
			}
			if ((endTime - servLocalTime).TotalMilliseconds < 0.0)
			{
				return false;
			}
		}
		UEWelfareMan welfareMan = UEGlobal.GetWelfareMan();
		if (welfareMan != null)
		{
			switch (data.limitType)
			{
			case 1:
				if (welfareMan.HasWelfareCard(WelfareCardType.SilverMonthCard) || welfareMan.HasWelfareCard(WelfareCardType.GoldMonthCard) || welfareMan.HasWelfareCard(WelfareCardType.DiamondMonthCard))
				{
					return false;
				}
				break;
			case 2:
				if (welfareMan.HasWelfareCard(WelfareCardType.LifeTimeCard))
				{
					return false;
				}
				break;
			case 3:
			{
				UEWelfareActivity uEWelfareActivity = welfareMan.GetActivityByID(data.limitParam) as UEWelfareActivity;
				if (uEWelfareActivity == null)
				{
					break;
				}
				UEWelfareBase.ActivityState stateByTime = uEWelfareActivity.GetStateByTime();
				if (stateByTime != UEWelfareBase.ActivityState.Doing && stateByTime != UEWelfareBase.ActivityState.NotBuy)
				{
					return false;
				}
				int awardCount = uEWelfareActivity.GetAwardCount();
				if (data.limitThreshold == 0)
				{
					for (int j = 0; j < awardCount; j++)
					{
						BatchAwardState awardStateByIndex = uEWelfareActivity.GetAwardStateByIndex(j);
						if (awardStateByIndex == BatchAwardState.Geted && awardStateByIndex == BatchAwardState.Ungeted)
						{
							return false;
						}
					}
				}
				else if (data.limitThreshold > 0)
				{
					if (data.limitThreshold > uEWelfareActivity.GetAwardCount())
					{
						return false;
					}
					int index = data.limitThreshold - 1;
					BatchAwardState awardStateByIndex = uEWelfareActivity.GetAwardStateByIndex(index);
					if (awardStateByIndex == BatchAwardState.Geted || awardStateByIndex == BatchAwardState.Ungeted)
					{
						return false;
					}
				}
				break;
			}
			}
		}
		return true;
	}

	public void GetTime(UIDataPreviewPush data, out DateTime startTime, out DateTime endTime)
	{
		startTime = DateTime.MinValue;
		endTime = DateTime.MaxValue;
		switch ((OpenTimeType)data.timeType)
		{
		case OpenTimeType.Unlimited:
			break;
		case OpenTimeType.AbsoluteTime:
			startTime = GetDateTimeByStr(data.beginTime);
			endTime = GetDateTimeByStr(data.endTime);
			break;
		case OpenTimeType.RelativeToServerOpen:
		case OpenTimeType.RelativeToRoleCreate:
		case OpenTimeType.RelativeToServerMerge:
			if (data.timeType == 2)
			{
				startTime = UEWelfareUtil.GetServerOpenDateTime();
			}
			else if (data.timeType == 3)
			{
				startTime = UEWelfareUtil.GetRoleCreateDateTime();
			}
			else if (data.timeType == 4)
			{
				startTime = UEWelfareUtil.GetServerMerageDateTime();
			}
			if (data.delay > 0)
			{
				startTime = startTime.AddDays(data.delay);
			}
			if (data.period == 0)
			{
				endTime = DateTime.MaxValue;
			}
			else
			{
				endTime = startTime.AddDays(data.period);
			}
			break;
		}
	}

	private DateTime GetDateTimeByStr(string timeStr)
	{
		DateTime value;
		if (!mDataTimeCache.TryGetValue(timeStr, out value))
		{
			value = CommonUtility.ConverStringToDateTime(timeStr, true);
			mDataTimeCache.Add(timeStr, value);
		}
		return value;
	}

	public void Tick(uint delTime)
	{
		if (!UEDistrictConf.IsOpenPreviewPush())
		{
			return;
		}
		if (mTickCounter == null)
		{
			mTickCounter = new UECounter();
			mTickCounter.period = 1000u;
		}
		if (!mTickCounter.IncCounter(delTime))
		{
			return;
		}
		TryTriggerLogin();
		mTickCounter.Reset();
		if (mWaitPush.Count <= 0 || UEPlayerUtil.IsHostInInstance() || UEPlayerUtil.IsHostInChaosMazeMap())
		{
			return;
		}
		UEHostInteratorMan hostInteratorMan = UEGlobal.GetHostInteratorMan();
		if (hostInteratorMan == null || hostInteratorMan.IsInPVPInteraction() || UEGlobal.IsServerCentral() || UEPlayerUtil.IsHostInChaosMazeMap())
		{
			return;
		}
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog == null || !dialog.IsShow())
		{
			return;
		}
		List<List<UIDataPreviewPush>> list = mLayerPush.Values.ToList();
		if (list.Count > 1)
		{
			list.Sort(CompareLayer);
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null && list[i].Count > 1)
			{
				list[i].Sort(ComparePriority);
			}
		}
		DlgPreviewPush dlgPreviewPush = UEGlobal.GetUIMan().OpenDialog<DlgPreviewPush>();
		if (dlgPreviewPush != null)
		{
			dlgPreviewPush.InitData(list);
			mWaitPush.Clear();
			mLayerPush.Clear();
		}
	}

	private int ComparePriority(UIDataPreviewPush data1, UIDataPreviewPush data2)
	{
		if (data1 == null || data2 == null)
		{
			return 0;
		}
		if (data1.priority < data2.priority)
		{
			return -1;
		}
		return 1;
	}

	private int CompareLayer(List<UIDataPreviewPush> lay1, List<UIDataPreviewPush> lay2)
	{
		if (lay1 == null || lay2 == null || lay1.Count == 0 || lay2.Count == 0)
		{
			return 0;
		}
		if (lay1[0].layer < lay2[0].layer)
		{
			return -1;
		}
		return 1;
	}

	public bool Init()
	{
		mLoginTrigger = false;
		mWaitPush.Clear();
		mLayerPush.Clear();
		return true;
	}
}
