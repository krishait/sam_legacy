public class BuffInfo
{
	public enum BUFF_TYPE
	{
		BUFF = 0,
		DEBUFF = 1,
		CONTROL = 2
	}

	public int id;

	public int level;

	public int endTime;

	public int persistTime;

	public long sender;

	public UECounter buffCounter;

	public int playedAttID = -1;

	public BUFF_TYPE BuffType;

	public string Desc = string.Empty;

	public uint icon_id;

	public uint priority;

	public bool IsNew { get; set; }

	public void CopyBuffInfo(BuffInfo info)
	{
		if (info != null)
		{
			id = info.id;
			level = info.level;
			endTime = info.endTime;
			persistTime = info.persistTime;
			sender = info.sender;
			if (info.buffCounter != null)
			{
				buffCounter = new UECounter();
				buffCounter.period = info.buffCounter.period;
				buffCounter.counter = info.buffCounter.counter;
				buffCounter.pause = info.buffCounter.pause;
			}
			BuffType = info.BuffType;
			Desc = info.Desc;
			icon_id = info.icon_id;
			priority = info.priority;
		}
	}

	public void SetBuffInShow()
	{
		IsNew = false;
	}

	public bool IsShowAlpha()
	{
		if (buffCounter == null)
		{
			return false;
		}
		if (buffCounter.period == 0)
		{
			return false;
		}
		return (float)buffCounter.counter <= 3000f;
	}

	public float GetPercent()
	{
		if (buffCounter == null)
		{
			return 0f;
		}
		if (buffCounter.period == 0)
		{
			return 0f;
		}
		return (float)buffCounter.counter / (float)buffCounter.period;
	}

	public string GetIconFile()
	{
		return UIUtility.GetIconName(icon_id);
	}

	public override string ToString()
	{
		return "buff = " + id + "," + Desc;
	}

	public bool CanBuffDisplay()
	{
		UEBuffLevelShowConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UEBuffLevelShowConfig>(UEXmlConfigMan.ConfigType.BuffLevelShow);
		if (config == null)
		{
			return false;
		}
		BuffLevelShowInfo buffLevelShowInfo = config.GetBuffLevelShowInfo(id);
		if (buffLevelShowInfo != null)
		{
			return false;
		}
		return icon_id != 1;
	}
}
