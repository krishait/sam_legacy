using System;
using System.Collections.Generic;
using UEWelfare;

public class UEWelfareMultiWelfare : UEWelfareBase
{
	private List<UEWelfareBase> mWelfareLst;

	private UEWelfareMan mWelfareMan;

	public UEWelfareMultiWelfare(UIDataWelfare uidata)
		: base(uidata)
	{
	}

	public override void Init()
	{
		base.Init();
		mWelfareMan = UEGlobal.GetWelfareMan();
		if (mWelfareMan != null)
		{
			InitWefareLst();
		}
	}

	public override void SetOnInfoChangeCallback(Action onInfoChanged, bool add = true)
	{
		base.SetOnInfoChangeCallback(onInfoChanged, add);
		if (mWelfareLst != null)
		{
			for (int i = 0; i < mWelfareLst.Count; i++)
			{
				mWelfareLst[i].SetOnInfoChangeCallback(onInfoChanged, add);
			}
		}
	}

	private void InitWefareLst()
	{
		mWelfareLst = new List<UEWelfareBase>();
		string[] array = mUIData.child_welfare_ids.Split(',');
		if (array == null || array.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			int result;
			if (int.TryParse(array[i], out result))
			{
				UEWelfareBase normalActivityByUIDataId = mWelfareMan.GetNormalActivityByUIDataId(result);
				if (normalActivityByUIDataId != null)
				{
					mWelfareLst.Add(normalActivityByUIDataId);
				}
			}
		}
	}

	public List<UEWelfareBase> GetWelfareLst()
	{
		return mWelfareLst;
	}

	public override WelfareType GetWelfareType()
	{
		return WelfareType.WELFARE_MULTI_WELFARE;
	}

	public override bool CanShowRed(ref DlgButton.RedPointType redPointType)
	{
		redPointType = DlgButton.RedPointType.Red;
		bool result = false;
		if (mWelfareLst != null)
		{
			for (int i = 0; i < mWelfareLst.Count; i++)
			{
				if (mWelfareLst[i] == null)
				{
					continue;
				}
				DlgButton.RedPointType redPointType2 = redPointType;
				if (mWelfareLst[i].CanShowRed(ref redPointType2))
				{
					result = true;
					if (redPointType2 > redPointType)
					{
						redPointType = redPointType2;
					}
				}
			}
		}
		return result;
	}

	public override ActivityState GetState()
	{
		ActivityState activityState = GetStateByTime();
		if (activityState == ActivityState.Doing && IsHideIfAllAwardsGeted() && activityState != ActivityState.Delay && mWelfareLst != null)
		{
			for (int i = 0; i < mWelfareLst.Count; i++)
			{
				if (mWelfareLst[i].GetAwardCountByState(BatchAwardState.Geted) < mWelfareLst[i].GetAwards().Count)
				{
					return activityState;
				}
			}
			activityState = ActivityState.OutofDate;
		}
		return activityState;
	}

	public override void GetTime(out DateTime startTime, out DateTime endTime, out DateTime previewTime, out DateTime delayEndTime)
	{
		startTime = DateTime.MaxValue;
		endTime = DateTime.MinValue;
		previewTime = DateTime.MaxValue;
		delayEndTime = DateTime.MinValue;
		DateTime startTime2 = DateTime.MinValue;
		DateTime endTime2 = DateTime.MaxValue;
		DateTime previewTime2 = DateTime.MinValue;
		DateTime delayEndTime2 = DateTime.MinValue;
		if (mWelfareLst == null)
		{
			return;
		}
		for (int i = 0; i < mWelfareLst.Count; i++)
		{
			mWelfareLst[i].GetTime(out startTime2, out endTime2, out previewTime2, out delayEndTime2);
			if (startTime2 < startTime)
			{
				startTime = startTime2;
			}
			if (endTime2 > endTime)
			{
				endTime = endTime2;
			}
			if (previewTime2 < previewTime)
			{
				previewTime = previewTime2;
			}
			if (delayEndTime2 > delayEndTime)
			{
				delayEndTime = delayEndTime2;
			}
		}
	}
}
