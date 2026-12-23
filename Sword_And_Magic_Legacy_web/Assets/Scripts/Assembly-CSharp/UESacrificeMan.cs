public class UESacrificeMan
{
	public enum SacrificeState
	{
		UnComplete = 0,
		Complete_Selt = 1,
		Complete_Other = 2
	}

	private uint[] mAltarConfigId = new uint[5] { 7263u, 7769u, 7770u, 7771u, 7772u };

	private int mMaxHelpNum = -1;

	public UEGSS2CSacrifiteData.AltarData[] AltarInfo;

	public long mRefreshTime;

	private long remainingTime;

	private UECounter mCount;

	public bool Init()
	{
		mCount = new UECounter();
		mCount.period = 1000u;
		return true;
	}

	public void Tick(uint deltime)
	{
		if (mCount == null || !mCount.IncCounter(deltime))
		{
			return;
		}
		mCount.Reset();
		if (mRefreshTime == 0)
		{
			return;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (specialIDConfig == null || hostPlayer == null || hostPlayer.GetLeague() == null)
		{
			return;
		}
		int num = UEGlobal.GetGame().GetServGMTTime() - (int)mRefreshTime;
		int sacrifice_refresh_interval = specialIDConfig.sacrifice_refresh_interval;
		if (num < sacrifice_refresh_interval)
		{
			remainingTime = sacrifice_refresh_interval - num;
			return;
		}
		if (UEGlobal.GetRedPointMan() != null)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Sacrifice, true);
		}
		UEC2SCmd.GetSacrificeData();
		mRefreshTime = 0L;
	}

	public bool IsRemainingTimeWarning()
	{
		if (UEGlobal.GetHostLeague() == null)
		{
			return false;
		}
		if (UEGlobal.GetClientSpecialConf() != null && remainingTime > 0 && remainingTime < UEGlobal.GetClientSpecialConf().SacrificeRemainTime)
		{
			return true;
		}
		return false;
	}

	public ALTAR_CONFIG GetAltarConfigByIndex(int index)
	{
		if (index < 0 || index >= mAltarConfigId.Length)
		{
			return null;
		}
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return null;
		}
		DATA_TYPE dt;
		return dataMan.GetData(mAltarConfigId[index], ID_SPACE.ID_SPACE_CONFIG, out dt) as ALTAR_CONFIG;
	}

	public int GetMaxHelpNum()
	{
		if (mMaxHelpNum == -1)
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				mMaxHelpNum = specialIDConfig.sacrifice_max_help_num;
			}
		}
		return mMaxHelpNum;
	}

	public UEIvtrItem GetSacrificeAward(uint taskId)
	{
		UEIvtrItem uEIvtrItem = null;
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (taskMan != null)
		{
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskId);
			if (taskTempByID != null)
			{
				for (int i = 0; i < taskTempByID.taskFinishOps.Count; i++)
				{
					if (taskTempByID.taskFinishOps[i].taskOpertaion == UETaskDef.ETaskOperation.enumTOItem)
					{
						if (taskTempByID.taskFinishOps[i].itemParam.awardItems != null && taskTempByID.taskFinishOps[i].itemParam.awardItems.Length > 0)
						{
							UETaskDef.UETask.AwardItemInfo awardItemInfo = taskTempByID.taskFinishOps[i].itemParam.awardItems[0];
							uEIvtrItem = UEIvtrItem.CreateItem(awardItemInfo.itemTemplID, 0u, (int)awardItemInfo.itemNum);
							uEIvtrItem.SetBind(awardItemInfo.bind);
						}
						break;
					}
				}
			}
		}
		return uEIvtrItem;
	}
}
