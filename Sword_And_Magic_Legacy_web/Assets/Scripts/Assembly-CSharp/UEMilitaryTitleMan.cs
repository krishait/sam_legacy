using System;
using System.Collections.Generic;

public class UEMilitaryTitleMan
{
	public class MilitaryTitleCell
	{
		public string name;

		public string icon;

		public int starLevel;

		public string stageDesc;

		public int bigLevel;

		public int level;

		public int nextLevel;

		public int maxLevel;

		public int needMilitaryExploit;

		public MedalInfo[] medals;

		public int[] medalNeedLevel;

		public int[] medalNeedMoney;

		public List<string> medalProp;

		public bool IsMaxLevel()
		{
			return level >= maxLevel;
		}
	}

	public class MilitaryCellBaseProp
	{
		public int bigLevel;

		public int level;

		public string levelDesc;

		public int hp;

		public int atk;

		public int def;

		public string spriteName;

		public string GetDefString()
		{
			return string.Format(UEGlobal.GetString("MILITARY_PROP_DEF"), def);
		}

		public string GetATKString()
		{
			return string.Format(UEGlobal.GetString("MILITARY_PROP_ATK"), atk);
		}

		public string GetHPString()
		{
			return string.Format(UEGlobal.GetString("MILITARY_PROP_HP"), hp);
		}
	}

	private List<UIDataMilitaryTitle> mMilitaryTitles;

	private List<UIDataMilitaryMedalQualityFilter> mMilitaryMedalQualityFilter;

	private List<MedalInfo[]> mMedalInfos;

	private UEHostPlayer player;

	private UECounter mCounter;

	private List<MedalSelectInfo> medals = new List<MedalSelectInfo>();

	private int mMedalViewPerLine = 3;

	public bool Init()
	{
		mMilitaryTitles = UIDataUtil.GetLstMilitaryTitle();
		mMilitaryMedalQualityFilter = UIDataUtil.GetLstMilitaryMedalQualityFilter();
		InitMedals();
		mCounter = new UECounter();
		mCounter.period = 500u;
		return true;
	}

	private void InitMedals()
	{
		mMedalInfos = new List<MedalInfo[]>();
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		for (int i = 0; i < mMilitaryTitles.Count; i++)
		{
			mILITARY_TITLE_CONFIG = UEDataUtil.GetMilitaryTitleConfig(mMilitaryTitles[i].configId);
			if (mILITARY_TITLE_CONFIG != null)
			{
				MedalInfo[] array = new MedalInfo[mILITARY_TITLE_CONFIG.unlock_medal_slot.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = new MedalInfo();
				}
				mMedalInfos.Add(array);
			}
			else
			{
				mMedalInfos.Add(new MedalInfo[0]);
			}
		}
	}

	public MilitaryTitleCell[] GetCellsData()
	{
		if (mMilitaryTitles == null)
		{
			return null;
		}
		MilitaryTitleCell[] array = new MilitaryTitleCell[mMilitaryTitles.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = GetCellData(i);
		}
		return array;
	}

	public MilitaryTitleCell GetCellData(int bigLevel)
	{
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		MilitaryTitleCell militaryTitleCell = new MilitaryTitleCell();
		if (mMilitaryTitles != null && mMilitaryTitles[bigLevel] != null && GetHostPlayer() != null && mMedalInfos != null)
		{
			militaryTitleCell.name = mMilitaryTitles[bigLevel].name;
			mILITARY_TITLE_CONFIG = GetMilitaryTitleConfig(bigLevel);
			if (mILITARY_TITLE_CONFIG == null)
			{
				return militaryTitleCell;
			}
			militaryTitleCell.bigLevel = bigLevel;
			if (player.MilitaryTitleBigLevel > bigLevel)
			{
				militaryTitleCell.level = mILITARY_TITLE_CONFIG.high_level;
				militaryTitleCell.nextLevel = 0;
			}
			else if (player.MilitaryTitleBigLevel == bigLevel)
			{
				militaryTitleCell.level = player.MilitaryTitleSmallLevel;
				militaryTitleCell.nextLevel = ((player.MilitaryTitleSmallLevel + 1 <= mILITARY_TITLE_CONFIG.high_level) ? (player.MilitaryTitleSmallLevel + 1) : 0);
			}
			else
			{
				militaryTitleCell.level = 0;
				militaryTitleCell.nextLevel = 0;
			}
			militaryTitleCell.maxLevel = mILITARY_TITLE_CONFIG.high_level;
			for (int i = 0; i < mILITARY_TITLE_CONFIG.stage.Length; i++)
			{
				if (militaryTitleCell.level <= mILITARY_TITLE_CONFIG.stage[i].high_level)
				{
					militaryTitleCell.starLevel = ((militaryTitleCell.level != 0) ? (i + 1) : 0);
					militaryTitleCell.icon = UIUtility.GetIconName(mILITARY_TITLE_CONFIG.stage[i].icon_path_id);
					militaryTitleCell.stageDesc = UEGlobal.GetDataMan().GetTextByID(mILITARY_TITLE_CONFIG.stage[i].name);
					break;
				}
			}
			if (militaryTitleCell.level > 0 && militaryTitleCell.level <= mILITARY_TITLE_CONFIG.need_exploit.Length)
			{
				militaryTitleCell.needMilitaryExploit = mILITARY_TITLE_CONFIG.need_exploit[militaryTitleCell.level - 1];
			}
			else
			{
				militaryTitleCell.needMilitaryExploit = mILITARY_TITLE_CONFIG.need_exploit[0];
			}
			militaryTitleCell.medalNeedLevel = new int[mILITARY_TITLE_CONFIG.unlock_medal_slot.Length];
			militaryTitleCell.medalNeedMoney = new int[mILITARY_TITLE_CONFIG.unlock_medal_slot.Length];
			if (bigLevel < mMedalInfos.Count)
			{
				militaryTitleCell.medals = mMedalInfos[bigLevel];
			}
			for (int j = 0; j < militaryTitleCell.medalNeedLevel.Length; j++)
			{
				militaryTitleCell.medalNeedLevel[j] = mILITARY_TITLE_CONFIG.unlock_medal_slot[j].need_level;
				militaryTitleCell.medalNeedMoney[j] = mILITARY_TITLE_CONFIG.unlock_medal_slot[j].need_money;
			}
			militaryTitleCell.medalProp = GetMedalInfoPropsDesc(mMedalInfos[bigLevel]);
		}
		return militaryTitleCell;
	}

	public bool CheckCanUpgrade()
	{
		switch (GetUpgradeType())
		{
		case MilitaryUpgradeType.INVALID:
			return false;
		case MilitaryUpgradeType.ADVANCE:
			if (!CanAdvance())
			{
				return false;
			}
			break;
		case MilitaryUpgradeType.UPGRADE:
			if (!CanUpgrade())
			{
				return false;
			}
			break;
		}
		if (!CheckMaterial())
		{
			return false;
		}
		return true;
	}

	public bool CanUpgrade()
	{
		if (GetHostPlayer() == null)
		{
			return false;
		}
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		mILITARY_TITLE_CONFIG = GetMilitaryTitleConfig(player.MilitaryTitleBigLevel);
		if (mILITARY_TITLE_CONFIG != null && player.MilitaryTitleSmallLevel >= 1 && player.MilitaryTitleSmallLevel <= mILITARY_TITLE_CONFIG.high_level)
		{
			int num = mILITARY_TITLE_CONFIG.need_exploit[player.MilitaryTitleSmallLevel - 1];
			if (UEGlobal.GetHostExploit() >= num)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanAdvance()
	{
		if (GetHostPlayer() == null)
		{
			return false;
		}
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		mILITARY_TITLE_CONFIG = GetMilitaryTitleConfig(player.MilitaryTitleBigLevel);
		if (mILITARY_TITLE_CONFIG != null)
		{
			if (player.MilitaryTitleBigLevel == mMilitaryTitles.Count - 1 && player.MilitaryTitleSmallLevel == mILITARY_TITLE_CONFIG.high_level)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < mILITARY_TITLE_CONFIG.stage.Length; i++)
			{
				if (player.MilitaryTitleSmallLevel >= 1 && player.MilitaryTitleSmallLevel == mILITARY_TITLE_CONFIG.stage[i].high_level)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				int num = mILITARY_TITLE_CONFIG.need_exploit[player.MilitaryTitleSmallLevel - 1];
				if (UEGlobal.GetHostExploit() >= num)
				{
					return true;
				}
			}
		}
		return false;
	}

	public MilitaryUpgradeType GetUpgradeType()
	{
		if (GetHostPlayer() == null)
		{
			return MilitaryUpgradeType.INVALID;
		}
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		mILITARY_TITLE_CONFIG = GetMilitaryTitleConfig(player.MilitaryTitleBigLevel);
		if (mILITARY_TITLE_CONFIG != null)
		{
			if (player.MilitaryTitleBigLevel == mMilitaryTitles.Count - 1 && player.MilitaryTitleSmallLevel == mILITARY_TITLE_CONFIG.high_level)
			{
				return MilitaryUpgradeType.INVALID;
			}
			if (CanUpgrade())
			{
				for (int i = 0; i < mILITARY_TITLE_CONFIG.stage.Length; i++)
				{
					if (player.MilitaryTitleSmallLevel == mILITARY_TITLE_CONFIG.stage[i].high_level)
					{
						return MilitaryUpgradeType.ADVANCE;
					}
				}
				if (player.MilitaryTitleSmallLevel >= 1 && player.MilitaryTitleSmallLevel <= mILITARY_TITLE_CONFIG.high_level)
				{
					return MilitaryUpgradeType.UPGRADE;
				}
			}
		}
		return MilitaryUpgradeType.INVALID;
	}

	private bool CheckMaterial()
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return false;
		}
		int upgradeMeritorious = GetUpgradeMeritorious();
		int upgradeMoney = GetUpgradeMoney();
		if (upgradeMeritorious != 0)
		{
			if (UEGlobal.GetHostMeritorious() >= upgradeMeritorious)
			{
				return true;
			}
			return false;
		}
		if (hostTreasure.Money >= upgradeMoney)
		{
			return true;
		}
		return false;
	}

	public MilitaryCellBaseProp GetNowLevelBaseProp()
	{
		if (GetHostPlayer() == null)
		{
			return null;
		}
		return GetBaseProp(player.MilitaryTitleBigLevel, player.MilitaryTitleSmallLevel);
	}

	public MilitaryCellBaseProp GetNextLevelBaseProp()
	{
		if (GetHostPlayer() == null)
		{
			return null;
		}
		int bigLevel = 0;
		int level = 0;
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		mILITARY_TITLE_CONFIG = GetMilitaryTitleConfig(player.MilitaryTitleBigLevel);
		if (mILITARY_TITLE_CONFIG != null)
		{
			if (player.MilitaryTitleSmallLevel < mILITARY_TITLE_CONFIG.high_level)
			{
				level = player.MilitaryTitleSmallLevel + 1;
				bigLevel = player.MilitaryTitleBigLevel;
			}
			else
			{
				level = 1;
				bigLevel = player.MilitaryTitleBigLevel + 1;
			}
		}
		return GetBaseProp(bigLevel, level);
	}

	public MilitaryCellBaseProp GetBaseProp(int bigLevel, int level)
	{
		MilitaryCellBaseProp militaryCellBaseProp = null;
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		if (bigLevel < 0 || level <= 0)
		{
			return null;
		}
		mILITARY_TITLE_CONFIG = GetMilitaryTitleConfig(bigLevel);
		if (mILITARY_TITLE_CONFIG != null)
		{
			if (level > mILITARY_TITLE_CONFIG.high_level)
			{
				return null;
			}
			militaryCellBaseProp = new MilitaryCellBaseProp();
			militaryCellBaseProp.bigLevel = bigLevel;
			militaryCellBaseProp.level = level;
			for (int i = 0; i < mILITARY_TITLE_CONFIG.stage.Length; i++)
			{
				if (level >= mILITARY_TITLE_CONFIG.stage[i].low_level && level <= mILITARY_TITLE_CONFIG.stage[i].high_level)
				{
					militaryCellBaseProp.levelDesc = UEGlobal.GetDataMan().GetTextByID(mILITARY_TITLE_CONFIG.stage[i].name);
					break;
				}
			}
			militaryCellBaseProp.hp = mILITARY_TITLE_CONFIG.add_hp[level - 1];
			militaryCellBaseProp.atk = mILITARY_TITLE_CONFIG.add_atk[level - 1];
			militaryCellBaseProp.def = mILITARY_TITLE_CONFIG.add_def[level - 1];
			militaryCellBaseProp.spriteName = GetIconName(bigLevel, level);
		}
		return militaryCellBaseProp;
	}

	public int GetUpgradeMeritorious()
	{
		if (GetHostPlayer() == null)
		{
			return 0;
		}
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		mILITARY_TITLE_CONFIG = GetMilitaryTitleConfig(player.MilitaryTitleBigLevel);
		if (mILITARY_TITLE_CONFIG != null)
		{
			for (int i = 0; i < mILITARY_TITLE_CONFIG.stage.Length; i++)
			{
				if (player.MilitaryTitleSmallLevel == mILITARY_TITLE_CONFIG.stage[i].high_level)
				{
					return mILITARY_TITLE_CONFIG.stage[i].upgrade_meritorious;
				}
			}
		}
		return 0;
	}

	public int GetUpgradeMoney()
	{
		if (GetHostPlayer() == null)
		{
			return 0;
		}
		if (player.MilitaryTitleSmallLevel <= 0)
		{
			return 0;
		}
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		mILITARY_TITLE_CONFIG = GetMilitaryTitleConfig(player.MilitaryTitleBigLevel);
		if (mILITARY_TITLE_CONFIG != null)
		{
			return mILITARY_TITLE_CONFIG.need_money[player.MilitaryTitleSmallLevel - 1];
		}
		return 0;
	}

	public List<MedalSelectInfo> GetHostMedals(bool includeMilitaryMedal = false, bool includeExperience = false)
	{
		List<MedalSelectInfo> list = new List<MedalSelectInfo>();
		List<MedalSelectInfo> list2 = new List<MedalSelectInfo>();
		if (includeMilitaryMedal)
		{
			list2.Clear();
			for (int i = 0; i < mMedalInfos.Count; i++)
			{
				for (int j = 0; j < mMedalInfos[i].Length; j++)
				{
					if (mMedalInfos[i][j].medal != null)
					{
						MedalSelectInfo medalSelectInfo = new MedalSelectInfo();
						medalSelectInfo.medal = mMedalInfos[i][j].medal;
						medalSelectInfo.bigLevel = i;
						medalSelectInfo.Index = j;
						medalSelectInfo.isCheck = false;
						list2.Add(medalSelectInfo);
					}
				}
			}
			list2.Sort(SortMedalSelectInfoList);
			list.AddRange(list2);
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		list2.Clear();
		for (int k = 0; k < hostPack.GetSize(); k++)
		{
			UEIvtrItem item = hostPack.GetItem(k);
			if (item != null)
			{
				UEIvtrMedal uEIvtrMedal = item as UEIvtrMedal;
				if (uEIvtrMedal != null && (includeExperience || !uEIvtrMedal.isExperience))
				{
					MedalSelectInfo medalSelectInfo2 = new MedalSelectInfo();
					medalSelectInfo2.medal = uEIvtrMedal;
					medalSelectInfo2.bigLevel = -1;
					medalSelectInfo2.Index = k;
					medalSelectInfo2.stackNum = hostPack.GetItemNumBySlot(k);
					medalSelectInfo2.isCheck = false;
					list2.Add(medalSelectInfo2);
				}
			}
		}
		list2.Sort(SortMedalSelectInfoList);
		list.AddRange(list2);
		return list;
	}

	private int SortMedalSelectInfoList(MedalSelectInfo i, MedalSelectInfo j)
	{
		if (i.medal == null || j.medal == null)
		{
			return 0;
		}
		if (i.medal.Quality > j.medal.Quality)
		{
			return -1;
		}
		if (i.medal.Quality < j.medal.Quality)
		{
			return 1;
		}
		if (i.medal.reinforceLv > j.medal.reinforceLv)
		{
			return -1;
		}
		if (i.medal.reinforceLv < j.medal.reinforceLv)
		{
			return 1;
		}
		if (i.medal.GetPower() > j.medal.GetPower())
		{
			return -1;
		}
		if (i.medal.GetPower() < j.medal.GetPower())
		{
			return 1;
		}
		return 0;
	}

	public string GetUpgradeText()
	{
		MilitaryUpgradeType upgradeType = GetUpgradeType();
		if (upgradeType == MilitaryUpgradeType.INVALID)
		{
			return string.Empty;
		}
		return UEGlobal.GetString("MILITARY_UPGRADE_TEXT_" + GetUpgradeType());
	}

	public string GetStageLevelDesc(int bigLevel, int level)
	{
		return GetStageText(bigLevel, level) + GetLevelText(bigLevel, level);
	}

	public string GetStageText(int bigLevel, int level)
	{
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		mILITARY_TITLE_CONFIG = GetMilitaryTitleConfig(bigLevel);
		if (mILITARY_TITLE_CONFIG != null && level > 0 && level <= mILITARY_TITLE_CONFIG.high_level)
		{
			for (int i = 0; i < mILITARY_TITLE_CONFIG.stage.Length; i++)
			{
				if (level <= mILITARY_TITLE_CONFIG.stage[i].high_level)
				{
					return UEGlobal.GetDataMan().GetTextByID(mILITARY_TITLE_CONFIG.stage[i].name);
				}
			}
		}
		return string.Empty;
	}

	public string GetLevelText(int bigLevel, int level)
	{
		MILITARY_TITLE_CONFIG mILITARY_TITLE_CONFIG = null;
		mILITARY_TITLE_CONFIG = GetMilitaryTitleConfig(bigLevel);
		if (mILITARY_TITLE_CONFIG != null && level > 0 && level <= mILITARY_TITLE_CONFIG.high_level)
		{
			for (int i = 0; i < mILITARY_TITLE_CONFIG.stage.Length; i++)
			{
				if (level <= mILITARY_TITLE_CONFIG.stage[i].high_level)
				{
					return UEGlobal.GetString("LEVEL") + (level - mILITARY_TITLE_CONFIG.stage[i].low_level + 1);
				}
			}
		}
		return string.Empty;
	}

	public void OnMsgHostMedalInfo(int bigLevel, int smallLevel, UEGSS2CGetHostMedalInfo.SlotInfo[,] hostMedalInfo)
	{
		if (GetHostPlayer() != null)
		{
			player.MilitaryTitleBigLevel = bigLevel;
			player.MilitaryTitleSmallLevel = smallLevel;
		}
		mMedalInfos = new List<MedalInfo[]>();
		MedalInfo[] array = new MedalInfo[9];
		for (int i = 0; i < 5; i++)
		{
			Array.Clear(array, 0, array.Length);
			for (int j = 0; j < 9; j++)
			{
				array[j] = new MedalInfo();
				if (hostMedalInfo[i, j].isLock)
				{
					array[j].slotState = MedalSlotState.LOCK;
					continue;
				}
				UEIvtrMedal uEIvtrMedal = UEIvtrItem.CreateItem((uint)hostMedalInfo[i, j].medal_id, 0u, 1, hostMedalInfo[i, j].content) as UEIvtrMedal;
				array[j].medal = uEIvtrMedal;
				array[j].slotState = ((uEIvtrMedal == null) ? MedalSlotState.UNLOCK : MedalSlotState.USING);
			}
			mMedalInfos.Add(array.Clone() as MedalInfo[]);
		}
	}

	public void OnMsgUnlockMedal(int bigLevel, int slot)
	{
		if (bigLevel < mMedalInfos.Count && slot < mMedalInfos[bigLevel].Length)
		{
			mMedalInfos[bigLevel][slot].slotState = MedalSlotState.UNLOCK;
		}
	}

	public void OnMsgMedalSlotInfo(int bigLevel, int slot, UEIvtrMedal medal)
	{
		if (mMedalInfos != null && mMedalInfos.Count > bigLevel && mMedalInfos[bigLevel] != null)
		{
			mMedalInfos[bigLevel][slot].slotState = ((medal == null) ? MedalSlotState.UNLOCK : MedalSlotState.USING);
			mMedalInfos[bigLevel][slot].medal = medal;
		}
	}

	private UEHostPlayer GetHostPlayer()
	{
		if (player == null)
		{
			player = UEGlobal.GetHostPlayer();
		}
		return player;
	}

	public List<string> GetHostMedalProps()
	{
		return GetMedalInfoPropsDesc(mMedalInfos);
	}

	public List<string> GetMedalInfoPropsDesc(List<MedalInfo[]> info)
	{
		Dictionary<uint, AddonProp> medalInfoPropsDic = GetMedalInfoPropsDic(mMedalInfos);
		return ConvertPropDicToList(medalInfoPropsDic);
	}

	public List<string> GetMedalInfoPropsDesc(MedalInfo[] info)
	{
		Dictionary<uint, AddonProp> propDic = new Dictionary<uint, AddonProp>();
		AddMedalInfoPropsToDic(info, propDic);
		return ConvertPropDicToList(propDic);
	}

	public List<string> GetMedalInfoPropsDesc(UEIvtrMedal medal)
	{
		Dictionary<uint, AddonProp> propDic = new Dictionary<uint, AddonProp>();
		AddMedalPropToDic(medal, propDic);
		return ConvertPropDicToList(propDic);
	}

	public List<string> GetMedalNextLevelInfoPropsDesc(UEIvtrMedal medal)
	{
		Dictionary<uint, AddonProp> propDic = new Dictionary<uint, AddonProp>();
		AddMedalPropToDic(medal.GetNextLevelBaseAddonProp(), propDic);
		AddMedalPropToDic(medal.GetNextLevelAddonPropList(), propDic);
		return ConvertPropDicToList(propDic);
	}

	private List<string> ConvertPropDicToList(Dictionary<uint, AddonProp> propDic)
	{
		List<AddonProp> medalInfoPropList = GetMedalInfoPropList(propDic);
		medalInfoPropList.Sort(SortPropList);
		List<string> list = new List<string>();
		for (int i = 0; i < medalInfoPropList.Count; i++)
		{
			if (medalInfoPropList[i] != null)
			{
				list.Add(medalInfoPropList[i].GetDesc());
			}
		}
		return list;
	}

	private Dictionary<uint, AddonProp> GetMedalInfoPropsDic(List<MedalInfo[]> info)
	{
		Dictionary<uint, AddonProp> dictionary = new Dictionary<uint, AddonProp>();
		for (int i = 0; i < mMedalInfos.Count; i++)
		{
			AddMedalInfoPropsToDic(mMedalInfos[i], dictionary);
		}
		return dictionary;
	}

	private void AddMedalInfoPropsToDic(MedalInfo[] medalInfo, Dictionary<uint, AddonProp> propDic)
	{
		if (medalInfo == null)
		{
			return;
		}
		for (int i = 0; i < medalInfo.Length; i++)
		{
			if (medalInfo[i].medal != null)
			{
				AddMedalPropToDic(medalInfo[i].medal, propDic);
			}
		}
	}

	private void AddMedalPropToDic(UEIvtrMedal medal, Dictionary<uint, AddonProp> propDic)
	{
		if (medal != null && propDic != null)
		{
			AddMedalPropToDic(medal.BaseAddonProp, propDic);
			AddMedalPropToDic(medal.AddonPropLst, propDic);
		}
	}

	private void AddMedalPropToDic(List<AddonProp> addonPropList, Dictionary<uint, AddonProp> propDic)
	{
		if (addonPropList == null || propDic == null)
		{
			return;
		}
		AddonProp value = null;
		for (int i = 0; i < addonPropList.Count; i++)
		{
			propDic.TryGetValue(addonPropList[i].type, out value);
			if (value != null)
			{
				value.Add(addonPropList[i]);
			}
			else
			{
				propDic.Add(addonPropList[i].type, addonPropList[i].Clone());
			}
		}
	}

	private List<AddonProp> GetMedalInfoPropList(Dictionary<uint, AddonProp> propDic)
	{
		if (propDic == null)
		{
			return new List<AddonProp>();
		}
		List<AddonProp> list = new List<AddonProp>();
		foreach (KeyValuePair<uint, AddonProp> item in propDic)
		{
			if (item.Value != null)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	private int SortPropList(AddonProp i, AddonProp j)
	{
		if (i == null || j == null)
		{
			return 0;
		}
		if (IsMainPropType(i.type) && !IsMainPropType(j.type))
		{
			return -1;
		}
		if (!IsMainPropType(i.type) && IsMainPropType(j.type))
		{
			return 1;
		}
		if (i.type > j.type)
		{
			return 1;
		}
		if (i.type == j.type)
		{
			return 0;
		}
		return -1;
	}

	private bool IsMainPropType(uint type)
	{
		if (type >= 69 && type <= 73)
		{
			return true;
		}
		return false;
	}

	private MILITARY_TITLE_CONFIG GetMilitaryTitleConfig(int level)
	{
		if (mMilitaryTitles == null)
		{
			return null;
		}
		if (level >= mMilitaryTitles.Count)
		{
			return null;
		}
		if (mMilitaryTitles[level] == null)
		{
			return null;
		}
		return UEDataUtil.GetMilitaryTitleConfig(mMilitaryTitles[level].configId);
	}

	public void InlayMedalRe(int bigLevel, int medalSlot, int index)
	{
		DlgMilitaryTitleLevel dialog = UEGlobal.GetUIMan().GetDialog<DlgMilitaryTitleLevel>();
		if (dialog != null)
		{
			dialog.InlayMedalRe(bigLevel, medalSlot, index);
		}
	}

	public void UnlayMedalRe(int bigLevel, int medalSlot)
	{
		DlgMilitaryTitleLevel dialog = UEGlobal.GetUIMan().GetDialog<DlgMilitaryTitleLevel>();
		if (dialog != null)
		{
			dialog.UnlayMedalRe(bigLevel, medalSlot);
		}
	}

	public void UpgradeMedalRe(int bigLevel, int index, int medalTid, int medalLevel)
	{
		if (bigLevel >= 0 && bigLevel < mMedalInfos.Count && index < mMedalInfos[bigLevel].Length && mMedalInfos[bigLevel][index].medal != null && mMedalInfos[bigLevel][index].medal.Tid == medalTid)
		{
			mMedalInfos[bigLevel][index].medal.ChangeReinforceLevel(medalLevel);
		}
		DlgTitleMain dialog = UEGlobal.GetUIMan().GetDialog<DlgTitleMain>();
		if (dialog != null)
		{
			dialog.RefreshMeritorious();
		}
		DlgMilitaryMedal dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMilitaryMedal>();
		if (dialog2 != null)
		{
			dialog2.UpgradeMedalRe(bigLevel, index);
		}
	}

	public void DecomposeMedalRe()
	{
		DlgMilitaryMedalDecompose dialog = UEGlobal.GetUIMan().GetDialog<DlgMilitaryMedalDecompose>();
		if (dialog != null)
		{
			dialog.DecomposeMedalRe();
		}
		DlgMilitaryMedal dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMilitaryMedal>();
		if (dialog2 != null)
		{
			dialog2.PlayerDecomposeEffect();
		}
	}

	public string GetIconName(int bigLevel, int smallLevel)
	{
		if (bigLevel < 0 || smallLevel <= 0)
		{
			return string.Empty;
		}
		MILITARY_TITLE_CONFIG militaryTitleConfig = GetMilitaryTitleConfig(bigLevel);
		if (militaryTitleConfig != null)
		{
			for (int i = 0; i < militaryTitleConfig.stage.Length; i++)
			{
				if (smallLevel <= militaryTitleConfig.stage[i].high_level)
				{
					return UIUtility.GetIconName(militaryTitleConfig.stage[i].icon_path_id);
				}
			}
		}
		return string.Empty;
	}

	public bool HaveCanUpgradeMedal()
	{
		int hostMeritorious = UEGlobal.GetHostMeritorious();
		if (mMedalInfos == null)
		{
			return false;
		}
		for (int i = 0; i < mMedalInfos.Count; i++)
		{
			if (mMedalInfos[i] == null)
			{
				return false;
			}
			for (int j = 0; j < mMedalInfos[i].Length; j++)
			{
				if (mMedalInfos[i][j].medal != null && mMedalInfos[i][j].medal.CanUpgrade() && hostMeritorious >= mMedalInfos[i][j].medal.GetCurrentUpgradeMeritorious())
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HaveCanUnlockSlot()
	{
		if (mMedalInfos == null)
		{
			return false;
		}
		for (int i = 0; i < mMedalInfos.Count; i++)
		{
			if (HaveCanUnlockSlot(i))
			{
				return true;
			}
		}
		return false;
	}

	public bool HaveCanUnlockSlot(int bigLevel)
	{
		if (mMedalInfos == null)
		{
			return false;
		}
		if (mMedalInfos[bigLevel] == null)
		{
			return false;
		}
		for (int i = 0; i < mMedalInfos[bigLevel].Length; i++)
		{
			if (CheckCanUnlockMedal(bigLevel, i))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCanUnlockMedal(int bigLevel, int index)
	{
		if (mMedalInfos == null)
		{
			return false;
		}
		if (mMedalInfos[bigLevel] == null)
		{
			return false;
		}
		if (mMedalInfos[bigLevel][index] == null)
		{
			return false;
		}
		if (GetHostPlayer() == null)
		{
			return false;
		}
		if (UEGlobal.GetHostTreasure() == null)
		{
			return false;
		}
		if (bigLevel > player.MilitaryTitleBigLevel)
		{
			return false;
		}
		if (mMedalInfos[bigLevel][index].slotState != MedalSlotState.LOCK)
		{
			return false;
		}
		MILITARY_TITLE_CONFIG militaryTitleConfig = GetMilitaryTitleConfig(bigLevel);
		if (militaryTitleConfig == null)
		{
			return false;
		}
		int num = ((bigLevel >= player.MilitaryTitleBigLevel) ? player.MilitaryTitleSmallLevel : militaryTitleConfig.high_level);
		int slot = 0;
		if (militaryTitleConfig.unlock_medal_slot[index].need_level > num)
		{
			return false;
		}
		if (!CheckHaveUnlockInfo(bigLevel, index, out slot))
		{
			return false;
		}
		if (militaryTitleConfig.unlock_medal_slot[index].need_level <= num && UEGlobal.GetHostTreasure().Money >= militaryTitleConfig.unlock_medal_slot[index].need_money)
		{
			return true;
		}
		return false;
	}

	private bool CheckHaveUnlockInfo(int bigLevel, int index, out int slot)
	{
		slot = 0;
		if (mMedalInfos == null)
		{
			return false;
		}
		if (mMedalInfos[bigLevel] == null)
		{
			return false;
		}
		for (int i = 0; i < mMedalInfos[bigLevel].Length; i++)
		{
			if (i < index && mMedalInfos[bigLevel][i] != null && mMedalInfos[bigLevel][i].slotState == MedalSlotState.LOCK)
			{
				slot = i + 1;
				return false;
			}
		}
		return true;
	}

	public bool HaveCanInlaySlot()
	{
		if (medals.Count == 0)
		{
			return false;
		}
		if (mMedalInfos == null)
		{
			return false;
		}
		for (int i = 0; i < mMedalInfos.Count; i++)
		{
			if (HaveCanInalySlotInBigLevel(i))
			{
				return true;
			}
		}
		return false;
	}

	public bool HaveCanInalySlotInBigLevel(int bigLevel)
	{
		if (medals.Count == 0)
		{
			return false;
		}
		if (mMedalInfos == null)
		{
			return false;
		}
		if (bigLevel < 0 || bigLevel >= mMedalInfos.Count)
		{
			return false;
		}
		for (int i = 0; i < mMedalInfos[bigLevel].Length; i++)
		{
			if (mMedalInfos[bigLevel][i].slotState == MedalSlotState.UNLOCK && CheckCanInlayMedal(bigLevel, i))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCanInlayMedal(int bigLevel, int slot)
	{
		if (medals.Count == 0)
		{
			return false;
		}
		if (mMedalInfos == null)
		{
			return false;
		}
		if (bigLevel < 0 || bigLevel >= mMedalInfos.Count)
		{
			return false;
		}
		if (mMedalInfos[bigLevel] == null)
		{
			return false;
		}
		if (mMedalInfos[bigLevel][slot] == null)
		{
			return false;
		}
		if (mMedalInfos[bigLevel][slot].slotState != MedalSlotState.UNLOCK)
		{
			return false;
		}
		int num = slot / mMedalViewPerLine;
		for (int i = 0; i < medals.Count; i++)
		{
			bool flag = true;
			for (int j = 0; j < mMedalInfos[bigLevel].Length; j++)
			{
				if (num == j / mMedalViewPerLine && mMedalInfos[bigLevel][j].medal != null && medals[i].medal.medalType == mMedalInfos[bigLevel][j].medal.medalType)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public int GetLastLevelNeedExploit(int level)
	{
		if (GetHostPlayer() == null)
		{
			return 0;
		}
		if (level != player.MilitaryTitleBigLevel)
		{
			return 0;
		}
		int bigLevel = 0;
		int smallLevel = 0;
		GetLastLevel(out bigLevel, out smallLevel);
		if (bigLevel <= 0 && smallLevel <= 0)
		{
			return 0;
		}
		MILITARY_TITLE_CONFIG militaryTitleConfig = GetMilitaryTitleConfig(bigLevel);
		return militaryTitleConfig.need_exploit[smallLevel - 1];
	}

	private void GetLastLevel(out int bigLevel, out int smallLevel)
	{
		bigLevel = 0;
		smallLevel = 0;
		if (GetHostPlayer() != null)
		{
			if (player.MilitaryTitleSmallLevel > 1)
			{
				bigLevel = player.MilitaryTitleBigLevel;
				smallLevel = player.MilitaryTitleSmallLevel - 1;
			}
			else if (bigLevel > 0)
			{
				bigLevel = player.MilitaryTitleBigLevel;
				MILITARY_TITLE_CONFIG militaryTitleConfig = GetMilitaryTitleConfig(bigLevel);
				smallLevel = militaryTitleConfig.high_level;
			}
		}
	}

	public void Tick(uint delTime)
	{
		if (mCounter != null && mCounter.IncCounter(delTime))
		{
			mCounter.Reset();
			medals = GetHostMedals();
		}
	}

	public List<UIDataMilitaryMedalQualityFilter> GetMilitaryMedalQualityFilter()
	{
		return mMilitaryMedalQualityFilter;
	}
}
