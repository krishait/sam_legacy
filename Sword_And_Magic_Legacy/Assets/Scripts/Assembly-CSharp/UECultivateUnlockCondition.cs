public class UECultivateUnlockCondition
{
	public enum UnlockConditionType
	{
		Item = 0,
		Task = 1,
		System = 2
	}

	public enum UnlockSystemType
	{
		INVALID = 0,
		Title = 1,
		Skin = 2,
		Mount = 3,
		Wing = 4,
		Horcrux = 5,
		CommonCultivate = 6
	}

	public enum UnlockSystemStatus
	{
		Unlock = 0,
		Active = 1,
		MaxStage = 2
	}

	public UnlockConditionType UType;

	public uint TaskId;

	public uint TaskDesc;

	public uint ItemId;

	public int ItemNum;

	public UnlockSystemType SystemType;

	public uint SystemId;

	public UnlockSystemStatus SystemStatus;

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
		case UnlockConditionType.Item:
			cur = GetItemNum();
			max = ItemNum;
			break;
		case UnlockConditionType.Task:
			cur = GetTaskPro();
			max = 1;
			break;
		case UnlockConditionType.System:
			cur = GetSystemPro();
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

	private int GetSystemPro()
	{
		switch (SystemType)
		{
		case UnlockSystemType.Title:
			if (CheckTitle())
			{
				return 1;
			}
			break;
		case UnlockSystemType.Skin:
			if (CheckSkin())
			{
				return 1;
			}
			break;
		case UnlockSystemType.Mount:
			if (CheckMount())
			{
				return 1;
			}
			break;
		case UnlockSystemType.Wing:
			if (CheckWing())
			{
				return 1;
			}
			break;
		case UnlockSystemType.Horcrux:
			if (CheckHorcrux())
			{
				return 1;
			}
			break;
		case UnlockSystemType.CommonCultivate:
			if (CheckCultivate())
			{
				return 1;
			}
			break;
		}
		return 0;
	}

	public string GetUnlockDesc()
	{
		string result = null;
		switch (SystemType)
		{
		case UnlockSystemType.Title:
			result = GetTitleDesc();
			break;
		case UnlockSystemType.Skin:
			result = GetSkinDesc();
			break;
		case UnlockSystemType.Mount:
			result = GetMountDesc();
			break;
		case UnlockSystemType.Wing:
			result = GetWingDesc();
			break;
		case UnlockSystemType.Horcrux:
			result = GetHorcruxDesc();
			break;
		case UnlockSystemType.CommonCultivate:
			result = GetCommonCultivateDesc();
			break;
		}
		return result;
	}

	private string GetTitleDesc()
	{
		UETitleInfo titleInfo = GetTitleInfo();
		if (titleInfo != null)
		{
			return GetStringByType(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_TITLE"), titleInfo.name);
		}
		return null;
	}

	private bool CheckTitle()
	{
		UETitleInfo titleInfo = GetTitleInfo();
		if (titleInfo != null && titleInfo.CanUse && SystemStatus == UnlockSystemStatus.Unlock)
		{
			return true;
		}
		return false;
	}

	private UETitleInfo GetTitleInfo()
	{
		UETitleMan uETitleMan = UETitleMan.Get();
		return uETitleMan.getTitleInfo((int)SystemId);
	}

	private string GetSkinDesc()
	{
		if (UEGlobal.GetUserSkin() == null)
		{
			return null;
		}
		SKIN_CONFIG config = UEGlobal.GetUserSkin().GetConfig(SystemId);
		if (config != null)
		{
			return GetStringByType(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_SKIN"), config.name);
		}
		return null;
	}

	private bool CheckSkin()
	{
		if (UEGlobal.GetUserSkin() == null)
		{
			return false;
		}
		if (UEGlobal.GetUserSkin().IsSkinUnlockFover((ushort)SystemId) && SystemStatus == UnlockSystemStatus.Unlock)
		{
			return true;
		}
		return false;
	}

	private string GetMountDesc()
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			return GetStringByType(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_MOUNT"), hostMount.GetCellName((int)SystemId), hostMount.GetMountActiveStage((int)SystemId));
		}
		return null;
	}

	private bool CheckMount()
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount == null)
		{
			return false;
		}
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = hostMount.GetUnlockMountInfo((int)SystemId);
		if (unlockMountInfo != null)
		{
			if (SystemStatus == UnlockSystemStatus.Unlock)
			{
				return true;
			}
			if (SystemStatus == UnlockSystemStatus.Active)
			{
				if (unlockMountInfo.MountLevel >= hostMount.GetMountActiveStage((int)SystemId))
				{
					return true;
				}
			}
			else if (SystemStatus == UnlockSystemStatus.MaxStage && hostMount.GetMountMaxStage((int)SystemId) == unlockMountInfo.MountLevel && hostMount.IsMountStarFull(unlockMountInfo))
			{
				return true;
			}
		}
		return false;
	}

	private string GetWingDesc()
	{
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig(SystemId);
		if (wingConfig != null)
		{
			return GetStringByType(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_WING"), wingConfig.name);
		}
		return null;
	}

	private bool CheckWing()
	{
		UEHostWing hostWing = UEGlobal.GetHostUser().HostWing;
		if (hostWing == null)
		{
			return false;
		}
		UEHostWing.WingInfo.UnLock wingInfo = hostWing.GetWingInfo((int)SystemId);
		if (wingInfo != null)
		{
			if (SystemStatus == UnlockSystemStatus.Unlock && wingInfo.state != WING_STATE.WING_STATE_LOCKED)
			{
				return true;
			}
			if (SystemStatus == UnlockSystemStatus.MaxStage && wingInfo.state == WING_STATE.WING_STATE_OK)
			{
				return true;
			}
		}
		return false;
	}

	private string GetHorcruxDesc()
	{
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (hostHorcruxMan != null && UEHostHorcrux.GetHorcruxConfig(SystemId) != null)
		{
			UIDataHorcrux horcruxUIData = hostHorcruxMan.GetHorcruxUIData(SystemId);
			return GetStringByType(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_HORCRUX"), horcruxUIData.name, UEHostHorcrux.GetHorcruxConfig(SystemId).activeStage);
		}
		return null;
	}

	private bool CheckHorcrux()
	{
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (hostHorcruxMan == null)
		{
			return false;
		}
		UnlockHorInfo unlockHorInfoById = hostHorcruxMan.GetUnlockHorInfoById(SystemId);
		if (unlockHorInfoById != null)
		{
			if (SystemStatus == UnlockSystemStatus.Unlock && unlockHorInfoById.GetStageType() > UEHostHorcrux.HorcruxStageType.Lock)
			{
				return true;
			}
			if (SystemStatus == UnlockSystemStatus.Active && unlockHorInfoById.CanActive())
			{
				return true;
			}
			if (SystemStatus == UnlockSystemStatus.MaxStage && unlockHorInfoById.GetStageType() == UEHostHorcrux.HorcruxStageType.Max)
			{
				return true;
			}
		}
		return false;
	}

	private string GetCommonCultivateDesc()
	{
		UECultivateInfo cultivateInfo = UECommonCultivateUtil.GetCultivateInfo(SystemId);
		if (cultivateInfo != null)
		{
			return GetStringByType(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_CULTIVATE_" + cultivateInfo.Storage), cultivateInfo.GetName(), cultivateInfo.ActiveStage);
		}
		return null;
	}

	private bool CheckCultivate()
	{
		UECultivateInfo cultivateInfo = UECommonCultivateUtil.GetCultivateInfo(SystemId);
		if (cultivateInfo != null)
		{
			if (SystemStatus == UnlockSystemStatus.Unlock && cultivateInfo.GetState() > UECultivateInfo.CultivateState.Lock)
			{
				return true;
			}
			if (SystemStatus == UnlockSystemStatus.Active && cultivateInfo.CanActive())
			{
				return true;
			}
			if (SystemStatus == UnlockSystemStatus.MaxStage && cultivateInfo.GetState() == UECultivateInfo.CultivateState.Max)
			{
				return true;
			}
		}
		return false;
	}

	private string GetStringByType(string systemName, string name, int activeStage = 0)
	{
		switch (SystemStatus)
		{
		case UnlockSystemStatus.Unlock:
			return string.Format(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_DESC_UNLOCK"), systemName, name);
		case UnlockSystemStatus.Active:
			return string.Format(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_DESC_ACTIVE"), systemName, name, activeStage);
		case UnlockSystemStatus.MaxStage:
			return string.Format(UEGlobal.GetString("COMMON_CULTIVATE_UNLOCK_CONDTION_DESC_MAX_STAGE"), systemName, name);
		default:
			return null;
		}
	}
}
