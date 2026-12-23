using System.Collections.Generic;

public class DlgRanksList : DlgPanel
{
	public enum RankType
	{
		FIGHT_POWER_RANK = 0,
		PLAYER_LEVEL_RANK = 1,
		PLYAER_OFFLINE_ARENA_RANK = 2,
		ARENA3V3_RANK = 3,
		LEAGUE_RANK = 4,
		BADMEN_RANK = 5,
		FLOWER_RANK = 6,
		ACHIEVENT_RANK = 7,
		PRETIGE_RANK = 8,
		CAMP_LEAGUE_RANK = 9,
		HOME_SUIT_RANK = 10,
		TOWER_RANK = 11,
		MOUNT_POWER_RANK = 12,
		WING_POWER_RANK = 13,
		SERVANT_POWER_RANK = 14,
		OCCUPATION_LV_RANK = 15,
		HORCRUX_POWER_RANK = 16,
		MILITARY_TITLE_POWER_RANK = 17,
		COUNT = 18
	}

	public enum FightPowerType
	{
		POWER_ALL_RANK = 0,
		EQUIPMENT_POWER_RANK = 1,
		SKILL_POWER_RANK = 2,
		MOUNT_POWER_RANK = 3,
		WING_POWER_RANK = 4,
		SERVANT_POWER_RANK = 5,
		HORCRUX_POWER_RANK = 6,
		MILITARY_TITLE_POWER_RANK = 7,
		COUNT = 8
	}

	public enum LevelType
	{
		LV_ALL_RANK = 0,
		PRO1_LV_RANK = 1,
		PRO2_LV_RANK = 2,
		PRO3_LV_RANK = 3,
		PRO4_LV_RANK = 4,
		PRO5_LV_RANK = 5,
		PRO6_LV_RANK = 6,
		COUNT = 7
	}

	public enum FlowerType
	{
		THIS_WEEK_RANK = 0,
		LAST_WEEK_RANK = 1,
		COUNT = 2
	}

	public enum CampLeagueType
	{
		CAMPA_LEAGUE_RANK = 0,
		CAMPB_LEAGUE_RANK = 1,
		count = 2
	}

	public enum TowerRankType
	{
		PRO1_RANK = 0,
		PRO2_RANK = 1,
		PRO3_RANK = 2,
		PRO4_RANK = 3,
		PRO5_RANK = 4,
		PRO6_RANK = 5,
		COUNT = 6
	}

	public DlgFoldingScrollView _rankScrollView;

	private Dictionary<int, DlgPanel> _subUIDict = new Dictionary<int, DlgPanel>();

	private List<UIDataRank> mXmlDataList = new List<UIDataRank>();

	private List<UIDataRank> mXmlRoot = new List<UIDataRank>();

	private Dictionary<int, List<UIDataRank>> mXmlSub = new Dictionary<int, List<UIDataRank>>();

	private List<UIDataRank> mXmlNowUse = new List<UIDataRank>();

	private int mPreSelectedIndx = -1;

	public override void OnPostInit()
	{
		base.OnPostInit();
		mXmlDataList = UIDataUtil.GetLstRank();
		int num = 0;
		for (int i = 0; i < mXmlDataList.Count; i++)
		{
			if (mXmlDataList[i].type == 1)
			{
				mXmlRoot.Add(mXmlDataList[i]);
				num++;
			}
			int fromIndex = mXmlDataList[i].fromIndex;
			if (fromIndex >= 0)
			{
				List<UIDataRank> value;
				if (mXmlSub.TryGetValue(fromIndex, out value))
				{
					value.Add(mXmlDataList[i]);
					continue;
				}
				mXmlSub[fromIndex] = new List<UIDataRank>();
				mXmlSub[fromIndex].Add(mXmlDataList[i]);
			}
		}
		_rankScrollView.Init(num, OnCreateScrollCell, OnSelectScrollCell);
		_rankScrollView.UpdateView(0);
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (!(item != null))
		{
			return;
		}
		DlgRanksMainCell component = item.GetComponent<DlgRanksMainCell>();
		if (component != null)
		{
			if (mXmlSub.ContainsKey(index))
			{
				component.Init(index, mXmlRoot[index], mXmlSub[index]);
			}
			else
			{
				component.Init(index, mXmlRoot[index], null);
			}
		}
	}

	public void OnSelectScrollCell(DlgGridCell item, int index)
	{
		if (mPreSelectedIndx == index)
		{
			return;
		}
		mPreSelectedIndx = index;
		DlgRanksMainCell componentInChildren = item.GetComponentInChildren<DlgRanksMainCell>();
		if (componentInChildren != null)
		{
			componentInChildren.CreateCell(index);
		}
		switch ((RankType)index)
		{
		case RankType.FIGHT_POWER_RANK:
			HideAllSubUI(0);
			break;
		case RankType.PLAYER_LEVEL_RANK:
			HideAllSubUI(1);
			break;
		case RankType.PLYAER_OFFLINE_ARENA_RANK:
		{
			HideAllSubUI(2);
			_subUIDict[index] = UEGlobal.GetUIMan().GetDialog<DlgRankPlayerArena>();
			DlgRankPlayerArena dlgRankPlayerArena = _subUIDict[index] as DlgRankPlayerArena;
			if (dlgRankPlayerArena != null)
			{
				dlgRankPlayerArena.Show();
				dlgRankPlayerArena.Init(8001);
				break;
			}
			_subUIDict[index] = UEGlobal.GetUIMan().OpenDialog<DlgRankPlayerArena>();
			DlgRankPlayerArena dlgRankPlayerArena2 = _subUIDict[index] as DlgRankPlayerArena;
			if (dlgRankPlayerArena2 != null)
			{
				dlgRankPlayerArena2.Init(8001);
			}
			break;
		}
		case RankType.LEAGUE_RANK:
		{
			HideAllSubUI(4);
			_subUIDict[index] = UEGlobal.GetUIMan().GetDialog<DlgRankLeague>();
			DlgRankLeague dlgRankLeague = _subUIDict[index] as DlgRankLeague;
			if (dlgRankLeague != null)
			{
				dlgRankLeague.Show();
				dlgRankLeague.Init(101);
				break;
			}
			_subUIDict[index] = UEGlobal.GetUIMan().OpenDialog<DlgRankLeague>();
			DlgRankLeague dlgRankLeague2 = _subUIDict[index] as DlgRankLeague;
			if (dlgRankLeague2 != null)
			{
				dlgRankLeague2.Init(101);
			}
			break;
		}
		case RankType.ARENA3V3_RANK:
		{
			HideAllSubUI(3);
			_subUIDict[index] = UEGlobal.GetUIMan().GetDialog<DlgRank3V3>();
			DlgRank3V3 dlgRank3V = _subUIDict[index] as DlgRank3V3;
			if (dlgRank3V != null)
			{
				dlgRank3V.Show();
				dlgRank3V.Init(101);
				break;
			}
			_subUIDict[index] = UEGlobal.GetUIMan().OpenDialog<DlgRank3V3>();
			DlgRank3V3 dlgRank3V2 = _subUIDict[index] as DlgRank3V3;
			if (dlgRank3V2 != null)
			{
				dlgRank3V2.Init(101);
			}
			break;
		}
		case RankType.BADMEN_RANK:
		{
			HideAllSubUI(5);
			_subUIDict[index] = UEGlobal.GetUIMan().GetDialog<DlgRankBadmen>();
			DlgRankBadmen dlgRankBadmen = _subUIDict[index] as DlgRankBadmen;
			if (dlgRankBadmen != null)
			{
				dlgRankBadmen.Show();
				dlgRankBadmen.Init(12);
				break;
			}
			_subUIDict[index] = UEGlobal.GetUIMan().OpenDialog<DlgRankBadmen>();
			DlgRankBadmen dlgRankBadmen2 = _subUIDict[index] as DlgRankBadmen;
			if (dlgRankBadmen2 != null)
			{
				dlgRankBadmen2.Init(12);
			}
			break;
		}
		case RankType.FLOWER_RANK:
			HideAllSubUI(6);
			break;
		case RankType.ACHIEVENT_RANK:
		{
			HideAllSubUI(7);
			_subUIDict[index] = UEGlobal.GetUIMan().GetDialog<DlgRankAchievement>();
			DlgRankAchievement dlgRankAchievement = _subUIDict[index] as DlgRankAchievement;
			if (dlgRankAchievement != null)
			{
				dlgRankAchievement.Show();
				dlgRankAchievement.Init(14);
				break;
			}
			_subUIDict[index] = UEGlobal.GetUIMan().OpenDialog<DlgRankAchievement>();
			DlgRankAchievement dlgRankAchievement2 = _subUIDict[index] as DlgRankAchievement;
			if (dlgRankAchievement2 != null)
			{
				dlgRankAchievement2.Init(14);
			}
			break;
		}
		case RankType.PRETIGE_RANK:
		{
			HideAllSubUI(8);
			_subUIDict[index] = UEGlobal.GetUIMan().GetDialog<DlgRankPretige>();
			DlgRankPretige dlgRankPretige = _subUIDict[index] as DlgRankPretige;
			if (dlgRankPretige != null)
			{
				dlgRankPretige.Show();
				dlgRankPretige.Init(15);
				break;
			}
			_subUIDict[index] = UEGlobal.GetUIMan().OpenDialog<DlgRankPretige>();
			DlgRankPretige dlgRankPretige2 = _subUIDict[index] as DlgRankPretige;
			if (dlgRankPretige2 != null)
			{
				dlgRankPretige2.Init(15);
			}
			break;
		}
		case RankType.CAMP_LEAGUE_RANK:
		{
			HideAllSubUI(9);
			DlgRankCampPersonal dialog = UEGlobal.GetUIMan().GetDialog<DlgRankCampPersonal>();
			if (dialog != null)
			{
				dialog.Show();
				dialog.Init(18);
				break;
			}
			DlgRankCampPersonal dlgRankCampPersonal = UEGlobal.GetUIMan().OpenDialog<DlgRankCampPersonal>();
			_subUIDict[index] = dlgRankCampPersonal;
			if (dlgRankCampPersonal != null)
			{
				dlgRankCampPersonal.Init(18);
			}
			break;
		}
		case RankType.HOME_SUIT_RANK:
		{
			HideAllSubUI(10);
			_subUIDict[index] = UEGlobal.GetUIMan().GetDialog<DlgRankHomePoint>();
			DlgRankHomePoint dlgRankHomePoint = _subUIDict[index] as DlgRankHomePoint;
			if (dlgRankHomePoint != null)
			{
				dlgRankHomePoint.Show();
				dlgRankHomePoint.Init(17);
				break;
			}
			_subUIDict[index] = UEGlobal.GetUIMan().OpenDialog<DlgRankHomePoint>();
			DlgRankHomePoint dlgRankHomePoint2 = _subUIDict[index] as DlgRankHomePoint;
			if (dlgRankHomePoint2 != null)
			{
				dlgRankHomePoint2.Init(17);
			}
			break;
		}
		case RankType.TOWER_RANK:
			HideAllSubUI(11);
			break;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		Dictionary<int, DlgPanel> subUIDict = _subUIDict;
		Dictionary<int, DlgPanel>.Enumerator enumerator = subUIDict.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DlgPanel value = enumerator.Current.Value;
			if (value != null)
			{
				value.Close();
			}
		}
	}

	public void AddSubUI(int index, DlgPanel panel)
	{
		_subUIDict[index] = panel;
	}

	public void HideAllSubUI(int index)
	{
		Dictionary<int, DlgPanel> subUIDict = _subUIDict;
		Dictionary<int, DlgPanel>.Enumerator enumerator = subUIDict.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Key != index)
			{
				DlgPanel value = enumerator.Current.Value;
				if (value != null)
				{
					value.Hide();
				}
			}
		}
	}

	public void SelectRank(RankType type, int index = 0)
	{
		if (!(_rankScrollView != null))
		{
			return;
		}
		_rankScrollView.SelectAndScrollToCell((int)type);
		if (index > 0)
		{
			DlgRanksMainCell dlgRanksMainCell = _rankScrollView.GetCell((int)type) as DlgRanksMainCell;
			if (dlgRanksMainCell != null)
			{
				dlgRanksMainCell.SelectCell(index);
			}
		}
	}

	public int GetIndex(int fromIndex, int index)
	{
		int result = 0;
		if (fromIndex == 0 && index <= 2)
		{
			result = 0;
		}
		else if (fromIndex == 0 && index == 3)
		{
			result = 12;
		}
		else if (fromIndex == 0 && index == 4)
		{
			result = 13;
		}
		else if (fromIndex == 0 && index == 5)
		{
			result = 14;
		}
		else if (fromIndex == 0 && index == 6)
		{
			result = 16;
		}
		else if (fromIndex == 0 && index == 7)
		{
			result = 17;
		}
		else if (fromIndex == 1 && index == 0)
		{
			result = 1;
		}
		else if (fromIndex == 1 && index != 0)
		{
			result = 15;
		}
		else
		{
			switch (fromIndex)
			{
			case 9:
				result = 9;
				break;
			case 11:
				result = 11;
				break;
			}
		}
		return result;
	}
}
