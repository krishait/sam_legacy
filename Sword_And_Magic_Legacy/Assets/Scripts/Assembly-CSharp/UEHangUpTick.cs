public class UEHangUpTick
{
	public static bool useAutoTick;

	private UECounter Counter = new UECounter();

	public void SetBoolAutoIn(bool isAuto)
	{
		useAutoTick = isAuto;
	}

	public void ResetCounter()
	{
		if (Counter != null)
		{
			Counter.Reset();
		}
	}

	private void SetCounterPeriod()
	{
		InstanceInfo instanceInfo = UEGlobal.GetInstanceInfo(UEGlobal.GetCurWorld().InstanceID);
		if (instanceInfo != null && Counter != null)
		{
			if (useAutoTick)
			{
				Counter.period = instanceInfo.autoInTick * 1000;
			}
			else
			{
				Counter.period = instanceInfo.clickInTick * 1000;
			}
		}
	}

	private bool CheckHangUpTick()
	{
		int instanceId = 0;
		if (UEGlobal.GetCurWorld() != null)
		{
			instanceId = UEGlobal.GetCurWorld().InstanceID;
		}
		InstanceInfo instanceInfo = UEGlobal.GetInstanceInfo(instanceId);
		if (instanceInfo != null && instanceInfo.hangUpTickEnable && UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() != UEDungeon.DUNGEON_TYPE.NEWBIE && UEGlobal.GetDungeon().GetDungeonType() != UEDungeon.DUNGEON_TYPE.TASK && UEGlobal.GetRobot() != null && !UEGlobal.GetRobot().IsRunning())
		{
			return true;
		}
		return false;
	}

	public void Tick(uint deltime)
	{
		if (!CheckHangUpTick())
		{
			return;
		}
		SetCounterPeriod();
		if (Counter != null && Counter.IncCounter(deltime) && Counter.IsFull())
		{
			if (UEGlobal.GetRobot() != null)
			{
				UEGlobal.GetRobot().SetRun(true);
			}
			useAutoTick = false;
			Counter.Reset();
		}
	}
}
