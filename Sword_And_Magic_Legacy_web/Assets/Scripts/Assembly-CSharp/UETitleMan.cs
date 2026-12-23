using System.Collections.Generic;
using UEEngine;

public class UETitleMan
{
	public List<UETitleInfo> titleInfo;

	private static UETitleMan mInstance = new UETitleMan();

	protected UETitleMan()
	{
		Init();
	}

	public static UETitleMan Get()
	{
		if (mInstance == null)
		{
			mInstance = new UETitleMan();
		}
		return mInstance;
	}

	public void Release()
	{
	}

	public void Init()
	{
		List<UIDataTitle> lstTitle = UIDataUtil.GetLstTitle();
		titleInfo = new List<UETitleInfo>();
		for (int i = 0; i < lstTitle.Count; i++)
		{
			if (lstTitle[i] == null)
			{
				UELogMan.LogError("title xml is error");
				continue;
			}
			DATA_TYPE dt;
			TITLE_PROP_CONFIG tITLE_PROP_CONFIG = UEGlobal.GetDataMan().GetData((uint)lstTitle[i].titleID, ID_SPACE.ID_SPACE_CONFIG, out dt) as TITLE_PROP_CONFIG;
			if (tITLE_PROP_CONFIG != null)
			{
				UETitleInfo uETitleInfo = new UETitleInfo();
				uETitleInfo.id = (int)tITLE_PROP_CONFIG.id_title;
				uETitleInfo.imgPath = lstTitle[i].imgPath;
				uETitleInfo.name = lstTitle[i].name;
				uETitleInfo.name = uETitleInfo.name.Replace("&", " ");
				uETitleInfo.duratioon = tITLE_PROP_CONFIG.duration;
				uETitleInfo.timeLimit = lstTitle[i].timeLimit;
				uETitleInfo.unLock = lstTitle[i].unlock;
				uETitleInfo.propInfo = UEGlobal.GetAddonPropsDescByAddonPackID(tITLE_PROP_CONFIG.id_prop);
				uETitleInfo.propId = tITLE_PROP_CONFIG.id_prop;
				uETitleInfo.effectPathId = tITLE_PROP_CONFIG.effect_path_id;
				uETitleInfo.fightPower = lstTitle[i].titleFightPower;
				uETitleInfo.type = lstTitle[i].titleType;
				uETitleInfo.color = lstTitle[i].titleColor;
				uETitleInfo.CanUse = false;
				uETitleInfo.isUsing = false;
				uETitleInfo.isHighestpower = false;
				uETitleInfo.isRed = false;
				uETitleInfo.needTick = true;
				titleInfo.Add(uETitleInfo);
			}
		}
	}

	public string setNameLabelColor(string name, string color)
	{
		string result = name;
		if (!string.IsNullOrEmpty(name))
		{
			result = color + name + "[-]";
		}
		return result;
	}

	public bool isRedShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].title_limit))
		{
			return false;
		}
		for (int i = 0; i < titleInfo.Count; i++)
		{
			if (titleInfo[i].isRed && titleInfo[i].CanUse)
			{
				return true;
			}
		}
		return false;
	}

	public UETitleInfo getTitleInfo(int id)
	{
		for (int i = 0; i < titleInfo.Count; i++)
		{
			if (titleInfo[i].id == id)
			{
				return titleInfo[i];
			}
		}
		return null;
	}

	public void Tick(uint deltime)
	{
		for (int i = 0; i < titleInfo.Count; i++)
		{
			if (titleInfo[i].CanUse && titleInfo[i].needTick)
			{
				if (titleInfo[i].duratioon > 0.0)
				{
					titleInfo[i].duratioon -= (double)deltime * 0.001;
					continue;
				}
				titleInfo[i].CanUse = false;
				titleInfo[i].needTick = false;
			}
		}
	}

	public void setHighestFightPower()
	{
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < titleInfo.Count; i++)
		{
			if (titleInfo[i].CanUse && num < titleInfo[i].fightPower)
			{
				num = titleInfo[i].fightPower;
				num2 = titleInfo[i].id;
			}
		}
		for (int j = 0; j < titleInfo.Count; j++)
		{
			titleInfo[j].isHighestpower = false;
			if (titleInfo[j].CanUse && titleInfo[j].id == num2)
			{
				titleInfo[j].isHighestpower = true;
			}
		}
	}

	public void clearShowInfo()
	{
		for (int i = 0; i < titleInfo.Count; i++)
		{
			titleInfo[i].CanUse = false;
			titleInfo[i].isUsing = false;
			titleInfo[i].isHighestpower = false;
			titleInfo[i].isRed = false;
		}
	}

	public void getList(UEGSS2CTitleList cmd)
	{
		UEGSS2CTitleList.PlayerTitle[] titles = cmd.titles;
		if (titles == null)
		{
			return;
		}
		clearShowInfo();
		foreach (UEGSS2CTitleList.PlayerTitle playerTitle in titles)
		{
			for (int j = 0; j < titleInfo.Count; j++)
			{
				if (titleInfo[j].id == playerTitle.title)
				{
					if (playerTitle.timeout == 0)
					{
						titleInfo[j].CanUse = true;
						titleInfo[j].isRed = !playerTitle.viewed;
						titleInfo[j].needTick = false;
					}
					if (playerTitle.timeout == 1)
					{
						titleInfo[j].CanUse = true;
						titleInfo[j].isRed = !playerTitle.viewed;
						titleInfo[j].needTick = false;
					}
					if (playerTitle.timeout > 1 && titleInfo[j].duratioon > 0.0)
					{
						titleInfo[j].CanUse = true;
						titleInfo[j].isRed = !playerTitle.viewed;
						int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
						int num = (int)(playerTitle.timeout - servGMTTime);
						titleInfo[j].duratioon = num;
						titleInfo[j].needTick = true;
					}
					if (titleInfo[j].id == cmd.cur_title_id)
					{
						titleInfo[j].isUsing = true;
						UEGlobal.GetHostPlayer().mTitleInfo = titleInfo[j];
					}
				}
			}
		}
		if (UEGlobal.GetRedPointMan() != null)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Title, isRedShow());
		}
		setHighestFightPower();
	}

	public void setCurTitle(int id)
	{
		for (int i = 0; i < titleInfo.Count; i++)
		{
			titleInfo[i].isUsing = false;
			if (titleInfo[i].id == id)
			{
				titleInfo[i].isUsing = true;
			}
		}
	}

	public void AddTitle(UEGSS2CPlayerAddTitle cmd)
	{
		int title = cmd.title;
		for (int i = 0; i < titleInfo.Count; i++)
		{
			if (titleInfo[i].id == title)
			{
				titleInfo[i].CanUse = true;
				titleInfo[i].isRed = true;
				if (cmd.timeout == 1 || cmd.timeout == 0)
				{
					titleInfo[i].needTick = false;
				}
				if (cmd.timeout > 1 && titleInfo[i].duratioon > 0.0)
				{
					int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
					int num = (int)(cmd.timeout - servGMTTime);
					titleInfo[i].duratioon = num;
					titleInfo[i].needTick = true;
				}
			}
		}
		if (UEGlobal.GetRedPointMan() != null)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Title, isRedShow());
		}
		setHighestFightPower();
	}

	public void DeleteTitle(UEGSS2CPlayerDelTitle cmd)
	{
		for (int i = 0; i < titleInfo.Count; i++)
		{
			for (int j = 0; j < titleInfo.Count; j++)
			{
				if (titleInfo[i].id == cmd.title)
				{
					titleInfo[i].CanUse = false;
					titleInfo[i].isRed = false;
					if (titleInfo[i].isUsing)
					{
						titleInfo[i].isUsing = false;
					}
				}
			}
		}
		if (UEGlobal.GetRedPointMan() != null)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Title, isRedShow());
		}
		setHighestFightPower();
	}

	public void SortTitle()
	{
		titleInfo.Sort(sortTitle);
	}

	private int sortTitle(UETitleInfo a, UETitleInfo b)
	{
		if (a.CanUse && !b.CanUse)
		{
			return -1;
		}
		if (!a.CanUse && b.CanUse)
		{
			return 1;
		}
		if (!a.CanUse && !b.CanUse)
		{
			return (a.id >= b.id) ? 1 : (-1);
		}
		if (a.isUsing && !b.isUsing)
		{
			return -1;
		}
		if (b.isUsing && !a.isUsing)
		{
			return 1;
		}
		if (b.isUsing && a.isUsing)
		{
			return 0;
		}
		if (a.isHighestpower && !b.isHighestpower)
		{
			return -1;
		}
		if (b.isHighestpower && !a.isHighestpower)
		{
			return 1;
		}
		if (b.isHighestpower && a.isHighestpower)
		{
			return 0;
		}
		if (a.isRed && !b.isRed)
		{
			return -1;
		}
		if (b.isRed && !a.isRed)
		{
			return 1;
		}
		return (a.id >= b.id) ? 1 : (-1);
	}

	public List<string> GetAllHaveTitleDesc()
	{
		List<uint> allHaveTitlePropId = GetAllHaveTitlePropId();
		return UEPropUtil.GetAddonPropsDescMergedByAddonPackIDs(allHaveTitlePropId);
	}

	private List<uint> GetAllHaveTitlePropId()
	{
		List<uint> list = new List<uint>();
		List<UETitleInfo> allHaveTitle = GetAllHaveTitle();
		for (int i = 0; i < allHaveTitle.Count; i++)
		{
			list.Add(allHaveTitle[i].propId);
		}
		return list;
	}

	public int GetAllHaveTitleFightPower()
	{
		int num = 0;
		List<UETitleInfo> allHaveTitle = GetAllHaveTitle();
		for (int i = 0; i < allHaveTitle.Count; i++)
		{
			num += allHaveTitle[i].fightPower;
		}
		return num;
	}

	private List<UETitleInfo> GetAllHaveTitle()
	{
		List<UETitleInfo> list = new List<UETitleInfo>();
		if (titleInfo != null)
		{
			for (int i = 0; i < titleInfo.Count; i++)
			{
				if (titleInfo[i].CanUse)
				{
					list.Add(titleInfo[i]);
				}
			}
		}
		return list;
	}
}
