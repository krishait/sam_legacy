public class UnLockCondition
{
	public UEHostHorcrux.UnlockConditionType UType;

	public uint TaskId;

	public int TaskNum;

	public uint TaskDesc;

	public uint ItemId;

	public int itemNum;

	public int activeHorcruxNum;

	public uint HorcruxId;

	public HorcruxUnlockSystemStatus HorcruxStatus;

	public bool CanActive()
	{
		int cur = 0;
		int max = 0;
		GetProgress(ref cur, ref max);
		return cur >= max;
	}

	public void GetProgress(ref int cur, ref int max)
	{
		switch (UType)
		{
		case UEHostHorcrux.UnlockConditionType.horcruxNum:
			cur = GetActiveHorcrux();
			max = activeHorcruxNum;
			break;
		case UEHostHorcrux.UnlockConditionType.item:
			cur = GetItemNum();
			max = itemNum;
			break;
		case UEHostHorcrux.UnlockConditionType.task:
			cur = GetTaskPro();
			max = TaskNum;
			break;
		case UEHostHorcrux.UnlockConditionType.horcrux:
			cur = GetHorcruxPro();
			max = 1;
			break;
		}
	}

	private int GetTaskPro()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return 0;
		}
		UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID(TaskId);
		if (taskTempByID == null)
		{
			return 0;
		}
		return hostTaskMan.GetTaskCompleteCount(TaskId);
	}

	private int GetItemNum()
	{
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			return hostPackSet.GetItemNum(ItemId);
		}
		return 0;
	}

	private int GetActiveHorcrux()
	{
		int num = 0;
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (hostHorcruxMan != null)
		{
			for (int i = 0; i < hostHorcruxMan.UnlockHorList.Count; i++)
			{
				HORCRUX_CONFIG horcruxConfig = UEHostHorcrux.GetHorcruxConfig(hostHorcruxMan.UnlockHorList[i].HorcruxId);
				if (horcruxConfig != null && hostHorcruxMan.UnlockHorList[i].HorcruxStage >= horcruxConfig.activeStage)
				{
					num++;
				}
			}
		}
		return num;
	}

	private int GetHorcruxPro()
	{
		if (CheckHorcrux())
		{
			return 1;
		}
		return 0;
	}

	private bool CheckHorcrux()
	{
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (hostHorcruxMan == null)
		{
			return false;
		}
		UnlockHorInfo unlockHorInfoById = hostHorcruxMan.GetUnlockHorInfoById(HorcruxId);
		if (unlockHorInfoById != null)
		{
			if (HorcruxStatus == HorcruxUnlockSystemStatus.Unlock && unlockHorInfoById.GetStageType() > UEHostHorcrux.HorcruxStageType.Lock)
			{
				return true;
			}
			if (HorcruxStatus == HorcruxUnlockSystemStatus.Active && unlockHorInfoById.CanActive())
			{
				return true;
			}
			if (HorcruxStatus == HorcruxUnlockSystemStatus.MaxStage && unlockHorInfoById.GetStageType() == UEHostHorcrux.HorcruxStageType.Max)
			{
				return true;
			}
		}
		return false;
	}

	public string GetHorcruxDesc()
	{
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (hostHorcruxMan != null && UEHostHorcrux.GetHorcruxConfig(HorcruxId) != null)
		{
			UIDataHorcrux horcruxUIData = hostHorcruxMan.GetHorcruxUIData(HorcruxId);
			return GetStringByType(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_HORCRUX"), horcruxUIData.name, UEHostHorcrux.GetHorcruxConfig(HorcruxId).activeStage);
		}
		return null;
	}

	private string GetStringByType(string systemName, string name, int activeStage = 0)
	{
		switch (HorcruxStatus)
		{
		case HorcruxUnlockSystemStatus.Unlock:
			return string.Format(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_DESC_UNLOCK"), systemName, name);
		case HorcruxUnlockSystemStatus.Active:
			return string.Format(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_DESC_ACTIVE"), systemName, name, activeStage);
		case HorcruxUnlockSystemStatus.MaxStage:
			return string.Format(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_DESC_MAX_STAGE"), systemName, name);
		default:
			return null;
		}
	}
}
