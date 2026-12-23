using System.Collections.Generic;

public class UEHostLuckyAwake
{
	private List<AwakeInfo> mAwakeInfo = new List<AwakeInfo>();

	private bool _AwakeInfoCached;

	public bool Init()
	{
		mAwakeInfo.Clear();
		_AwakeInfoCached = false;
		return true;
	}

	public List<AwakeInfo> AwakeInfoList()
	{
		return mAwakeInfo;
	}

	public void AddAwakeInfo(int luckyID, int star, int advance)
	{
		AwakeInfo awakeInfo = new AwakeInfo();
		awakeInfo.luckyID = luckyID;
		awakeInfo.star = star;
		awakeInfo.advance = advance;
		mAwakeInfo.Add(awakeInfo);
	}

	public void StarUp(int luckyID, int star)
	{
		AwakeInfo awakeInfoByID = GetAwakeInfoByID(luckyID);
		if (awakeInfoByID != null)
		{
			awakeInfoByID.star = star;
		}
	}

	public void Advance(int luckyID, int advance)
	{
		AwakeInfo awakeInfoByID = GetAwakeInfoByID(luckyID);
		if (awakeInfoByID != null)
		{
			awakeInfoByID.star = 0;
			awakeInfoByID.advance = advance;
		}
	}

	public void Tick(uint deltaTime)
	{
		if (!_AwakeInfoCached && !UEGlobal.IsServerCentral())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && hostPlayer.mFirstInited)
			{
				UEC2SCmd.AwakeInfo();
				_AwakeInfoCached = true;
			}
		}
	}

	public AwakeInfo GetAwakeInfoByID(int luckyID)
	{
		foreach (AwakeInfo item in mAwakeInfo)
		{
			if (item.luckyID == luckyID)
			{
				return item;
			}
		}
		return null;
	}

	public static string GetLuckyLevelIconNameByLevel(int luckyLevel)
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			return UIUtility.GetIconName((uint)specialIDConfig.lucky_awake_level_name[luckyLevel - 1]);
		}
		return string.Empty;
	}

	public static string GetLuckyLevelNameByLevel(int luckyLevel)
	{
		string str = "AWAKE_LEVEL_NAME_" + luckyLevel;
		return UEGlobal.GetString(str);
	}
}
