using System;
using UEEngine;
using UnityEngine;

public class DlgActivityCell : DlgGridCell
{
	public UILabel OpenLevelLabel;

	public UILabel ActivityName;

	public UILabel CompleteNumLabel;

	public UITexture BgTexture;

	public UILabel OpenDescLabel;

	public UILabel PrizeDescLabel;

	public GameObject LockNode;

	public GameObject OpenNode;

	public GameObject FinishNode;

	public UILabel CountdownLabel;

	private UEActivity mActivity;

	private ACTIVITY_OPEN_STATE TempOpenState;

	private UECounter mCounter;

	private DateTime mNextOpenTime = default(DateTime);

	private bool mHasGetNextOpenTime;

	private bool mCanGetNextOpenTime = true;

	public UEActivity GetActivity()
	{
		return mActivity;
	}

	public void SetActivity(UEActivity activity)
	{
		mActivity = activity;
		if (mActivity != null)
		{
			if (BgTexture != null)
			{
				UEGlobal.GetUIAsset(mActivity.GetBgSpriteName(), TextureLoaded);
			}
			if (OpenLevelLabel != null)
			{
				OpenLevelLabel.text = string.Format(UEGlobal.GetString("ACTIVITY_OPENLEVEL"), mActivity.GetOpenLevel());
			}
			if (ActivityName != null)
			{
				ActivityName.text = mActivity.GetActivityName();
			}
			if (OpenDescLabel != null)
			{
				OpenDescLabel.text = mActivity.GetOpenDes();
			}
			if (PrizeDescLabel != null)
			{
				PrizeDescLabel.text = mActivity.GetPrizeDes();
			}
			Refresh();
			UpdateTime();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter == null)
		{
			mCounter = new UECounter();
			mCounter.period = 1000u;
		}
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter.IncCounter(cnt))
		{
			mCounter.Reset();
			UpdateTime();
		}
	}

	private void UpdateTime()
	{
		if (UEGlobal.GetGame() == null)
		{
			return;
		}
		if (mActivity == null)
		{
			if (CountdownLabel != null)
			{
				CountdownLabel.text = string.Empty;
			}
			return;
		}
		if (TempOpenState == ACTIVITY_OPEN_STATE.OPEN)
		{
			for (int i = 0; i < mActivity.StateTasks.Count; i++)
			{
				if (mActivity.StateTasks[i] != 0)
				{
					if (CountdownLabel != null)
					{
						CountdownLabel.text = string.Empty;
					}
					mNextOpenTime = default(DateTime);
					mHasGetNextOpenTime = false;
					return;
				}
			}
		}
		DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
		if (!mHasGetNextOpenTime && mCanGetNextOpenTime)
		{
			UETaskDef.UETask uETask = null;
			for (int j = 0; j < mActivity.StateTasks.Count; j++)
			{
				if (mActivity.StateTasks[j] < 0)
				{
					continue;
				}
				bool flag = false;
				uETask = UEGlobal.GetTaskMan().GetTaskTempByID(mActivity.StateTasks[j]);
				if (uETask == null || uETask.taskDeliverConds.Count == 0)
				{
					continue;
				}
				for (int k = 0; k < uETask.taskDeliverConds.Count; k++)
				{
					DateTime nextOpenTime;
					if (uETask.taskDeliverConds[k].openTimeParam != null && uETask.taskDeliverConds[k].openTimeParam.GetNextOpenTime(out nextOpenTime) && (!flag || mNextOpenTime > nextOpenTime))
					{
						mNextOpenTime = nextOpenTime;
						flag = true;
						mHasGetNextOpenTime = true;
					}
				}
			}
			mCanGetNextOpenTime = mHasGetNextOpenTime;
			if (!mHasGetNextOpenTime)
			{
				switch (mActivity.GetOpenType())
				{
				case ACTIVITY_TYPE.CAMP_BATTLE:
				{
					UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
					if (campBattleMan != null && !campBattleMan.IsInOpenTime())
					{
						mNextOpenTime = campBattleMan.GetNextOpenTime();
						mHasGetNextOpenTime = true;
					}
					mCanGetNextOpenTime = true;
					break;
				}
				case ACTIVITY_TYPE.ARENA_3V3:
				{
					UEArenaMan arenaMan = UEGlobal.GetArenaMan();
					if (arenaMan != null && !arenaMan.ArenaTimeOpen(false))
					{
						mNextOpenTime = arenaMan.GetNextOpenTime();
						mHasGetNextOpenTime = true;
					}
					mCanGetNextOpenTime = true;
					break;
				}
				case ACTIVITY_TYPE.CHAOS_BATTLE:
				{
					UEChaorsWarMan chaorsWarMan = UEGlobal.GetChaorsWarMan();
					if (chaorsWarMan != null)
					{
						DYNAMIC_INSTANCE_CONFIG chaorsWarInstanceConfig = chaorsWarMan.GetChaorsWarInstanceConfig(7248u);
						int waitTime = 0;
						if (chaorsWarInstanceConfig != null && !UETimeUtil.InOpenTime(servLocalTime, chaorsWarInstanceConfig.openTimes, ref waitTime))
						{
							mNextOpenTime = servLocalTime.AddSeconds(waitTime);
							mHasGetNextOpenTime = true;
						}
					}
					mCanGetNextOpenTime = true;
					break;
				}
				}
			}
		}
		if (mHasGetNextOpenTime)
		{
			TimeSpan timeSpan = mNextOpenTime - UEGlobal.GetGame().GetServLocalTime();
			if (timeSpan.TotalSeconds <= 0.0)
			{
				if (CountdownLabel != null)
				{
					CountdownLabel.text = string.Empty;
				}
				mHasGetNextOpenTime = false;
				mNextOpenTime = default(DateTime);
			}
			else if (CountdownLabel != null)
			{
				CountdownLabel.text = string.Format(UEGlobal.GetString("ACTIVITY_COUNTDOWN"), UIUtility.TimeLengthToString((int)timeSpan.TotalSeconds));
			}
		}
		else if (CountdownLabel != null)
		{
			CountdownLabel.text = string.Empty;
		}
	}

	public void Refresh()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		if (CompleteNumLabel != null)
		{
			uint useStateTaskID = mActivity.GetUseStateTaskID();
			string text = string.Empty;
			if (useStateTaskID != 0)
			{
				UETaskMan taskMan = UEGlobal.GetTaskMan();
				if (taskMan != null)
				{
					UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(useStateTaskID);
					if (taskTempByID != null && taskTempByID.maxFinishCount != 0)
					{
						text = hostTaskMan.GetTaskCompleteDes(useStateTaskID);
					}
					else if (taskTempByID == null)
					{
						UELogMan.LogError(string.Format("{0} is not a valid task template ID.", useStateTaskID));
					}
				}
			}
			CompleteNumLabel.text = text;
		}
		TempOpenState = mActivity.GetActivityOpenState();
		if (LockNode != null)
		{
			LockNode.SetActive(TempOpenState == ACTIVITY_OPEN_STATE.LOCK);
		}
		if (FinishNode != null)
		{
			FinishNode.SetActive(TempOpenState == ACTIVITY_OPEN_STATE.FINISH);
		}
		if (OpenNode != null)
		{
			OpenNode.SetActive(TempOpenState == ACTIVITY_OPEN_STATE.OPEN);
		}
		if (TempOpenState != ACTIVITY_OPEN_STATE.OPEN && BgTexture != null)
		{
			UEUITools.SetGameObjectGray(base.gameObject, true);
		}
	}

	public ACTIVITY_OPEN_STATE GetTempOpenState()
	{
		return TempOpenState;
	}

	private void TextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			BgTexture.mainTexture = obj as Texture;
		}
	}

	public int GetActivityId()
	{
		if (mActivity != null)
		{
			return mActivity.ActivityID;
		}
		return -1;
	}

	public ACTIVITY_TYPE GetActivityOpenType()
	{
		if (mActivity != null)
		{
			return mActivity.GetOpenType();
		}
		return ACTIVITY_TYPE.NONE;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (mActivity != null)
		{
			UEUITools.ReleaseAsset(mActivity.GetBgSpriteName(), TextureLoaded);
		}
	}
}
