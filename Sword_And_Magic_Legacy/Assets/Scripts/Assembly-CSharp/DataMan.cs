using System;
using System.Collections.Generic;
using System.IO;
using UEEngine;
using UnityEngine;

public class DataMan
{
	private class DataWrapper
	{
		public DATA_TYPE type;

		public bool decompressed;

		public DATA_BASE data;

		public DataWrapper(DATA_TYPE dt)
		{
			type = dt;
		}
	}

	private List<Dictionary<uint, DataWrapper>> mLstID2WapDict = new List<Dictionary<uint, DataWrapper>>();

	private List<Dictionary<uint, DataWrapper>.Enumerator> mLstID2WapDictEnum = new List<Dictionary<uint, DataWrapper>.Enumerator>();

	private Dictionary<DATA_TYPE, ID_SPACE> mDictDT2Space = new Dictionary<DATA_TYPE, ID_SPACE>();

	private int[] mLstTypeSize = new int[165];

	private object _decompLock = new object();

	public IDStringMap mDataPath = new IDStringMap();

	public IDStringMap mDataText = new IDStringMap();

	public IDStringMap mDataNameEssence = new IDStringMap();

	public IDStringMap mDataNameConfig = new IDStringMap();

	public IDStringMap mDataNameAddon = new IDStringMap();

	public IDStringMap mDataNameTalk = new IDStringMap();

	public IDStringMap mTalkText = new IDStringMap();

	public IDStringMap mSkillText = new IDStringMap();

	public uint version { get; set; }

	public uint dataVersion { get; set; }

	public DataMan()
	{
		for (int i = 0; i < 5; i++)
		{
			Dictionary<uint, DataWrapper> dictionary = new Dictionary<uint, DataWrapper>();
			mLstID2WapDict.Add(dictionary);
			mLstID2WapDictEnum.Add(dictionary.GetEnumerator());
		}
		mDictDT2Space[DATA_TYPE.DT_PROPERTY_ADDON] = ID_SPACE.ID_SPACE_ADDON;
		mDictDT2Space[DATA_TYPE.DT_QTE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_QTE_PLAYER_MONSTER_INTERACTION_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_VIP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_DROP_BY_LEVEL_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_GEM_TYPE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_BODY_TRANSFORM_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_COMMON_MONSTER_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_TITLE_PROP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_CHARGE_RATIO_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ENEMY_FACTION_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ADDON_PACKAGE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ADDON_STORAGE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_DYNAMIC_INSTANCE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_DUNGEON_TIMES_PRICE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_COPY_WIPEOUT_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SOLO_CHALLENGE_DUNGEON_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_LEAGUE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_LEAGUE_REPU_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_LEAGUE_WAR_MAP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_LEAGUE_WAR_COPY_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MONSTER_NPC_PACK_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MINE_PACK_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ENHANCE_RATIO_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ENHANCE_ADDON_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ENHANCE_TRANSFER_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_PATH_MOVE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_TASK_FIX_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_REPUTATION_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_PARAM_ADJUST_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_RESURRECT_TIME_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SELF_SERVICE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SPECIAL_ID_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_VITAL_BUY_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_PLAYER_LEVELEXP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_TEXT_PACK_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ITEM_EXCHANGE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_REFINE_ADDON_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_REFINE_STORAGE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SYSTEM_MAIL_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_BATTLE_FIELD_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SUMMON_MONSTER_NPC_PACK_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SUMMON_MINE_PACK_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SUMMON_CATEGORY_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_CHARRACTER_CLASS_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_EQUIPMENT_PROPERTY_RANDOM_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_LEVEL_ADAPT_WEIGHT_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MOUNT_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MOUNT_STAGE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MOUNT_STAR_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_EQUIPMENT_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_SUITE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_DROPTABLE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MONSTER_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_LOTTERY_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MOUNT_TRANS_CARD_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_GIFT_BAG_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_SKILLMATTER_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_TASKDICE_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_ENHANCE_ITEM_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_LUCKY_STONE_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_COMMON_MATERIAL_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_GEM_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_NPC_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MINE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SUBOBJ_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SKIN_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SKILL_RUNE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_TALK_PROC] = ID_SPACE.ID_SPACE_TALK;
		mDictDT2Space[DATA_TYPE.DT_ENHANCE_LEVEL_LIMIT_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_COMMNON_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_LEVELEXP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_SHAPE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_STONE_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_EQUIP_MATERIAL_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_MINION_MATERIAL_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_LEVEL_VITAL_MAX_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_EQUIPMENT_COMPOSE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_EQUIPMENT_DECOMPOSE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MIDAS_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_PVP_LADDER_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_WING_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_WING_UPGRADE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_EXCHANGE_STORE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_FATIGUE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ARENA_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_FOLLOWING_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_LEAGUE_ACTIVITY_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_DAMAGE_AWARD_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_COMPENSATE_EXP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_PROMOTION_AWARD_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SACRIFICE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ALTAR_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_CHAOS_WAR_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_CHAOS_ELEMENT_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MARRIED_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVER_PROGRESS_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MOUNT_EQUIP_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_MOUNT_EQUIP_UPGRADE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_CAMP_BATTLE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_DAILY_EXCHANGE_LIMIT_ITEM_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_HOME_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_HOME_LIVABLE_LEVEL_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_HOME_INDOOR_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_BLOOD_ARENA_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_BLOOD_ARENA_SECTION_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_FURNITURE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_REFINE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_UPGRADE_EQUIP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_CASTING_EQUIP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MAID_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_HORCRUX_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_HORCRUX_STAGE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_WIPEOUT_WEEK_TASK_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MOUNT_EQUIP_SLOT_UPGRADE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_HOME_VISIT_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_FURNITURE_SUITE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_HOME_COMFORT_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_FURNITURE_UPGRADE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_WING_QUENCHING_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_BLOOD_PERFUSION_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_TOWER_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_FACTOR_DROP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_STANDARD_LEVEL_PROP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ROBOT_CRUISING_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_ROBOT_DISPLAY_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_RED_PACKET_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_EQUIPSOUL_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_EQUIPSOUL_DECOMPOSE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_EQUIPSOUL_REINFORCE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_PROF_SWITCH_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_CHAT_SKIN_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_AWAKE_LUCKY_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_GEM_CONVERT_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_EQUIPSOUL_PROP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_RANDOM_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_PLAYER_TRANSFORM_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_RETURNROLE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_CHAOSMAZE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_HORCRUX_LATTICE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_LATTICE_GENERAL_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_LATTICE_COLOR_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MERGE_EQUIP_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_EQUIP_ADVANCE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_EQUIP_TRAIN_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MILITARY_MEDAL_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_MILITARY_MEDAL_UPGRADE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MILITARY_MEDAL_DECOMPOSE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_MILITARY_TITLE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_APOCALYPSE_MAZE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_APOCALYPSE_INSTANCE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_APOCALYPSE_EPOCH_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_APOCALYPSE_MONSTER_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_APOCALYPSE_MYSTIC_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_EQUIP_UPGRADE_BLESS_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_EQUIP_SUIT_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_EQUIP_UPGRADE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_EQUIP_DECOMPOSE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_SERVANT_EQUIP_ESSENCE] = ID_SPACE.ID_SPACE_ESSENCE;
		mDictDT2Space[DATA_TYPE.DT_COMMON_CULTIVATE_STORAGE_OPEN_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_COMMON_CULTIVATE_STORAGE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_COMMON_CULTIVATE_PACKAGE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
		mDictDT2Space[DATA_TYPE.DT_COMMON_CULTIVATE_STAGE_CONFIG] = ID_SPACE.ID_SPACE_CONFIG;
	}

	public bool LoadCompressedArray(BinaryReader br, DATA_TYPE dt, bool decompress = false)
	{
		if (dt <= DATA_TYPE.DT_INVALID || dt >= DATA_TYPE.DT_MAX)
		{
			return false;
		}
		ID_SPACE value = ID_SPACE.ID_SPACE_INVALID;
		if (!mDictDT2Space.TryGetValue(dt, out value))
		{
			return false;
		}
		if (value <= ID_SPACE.ID_SPACE_INVALID || value >= ID_SPACE.ID_SPACE_COUNT)
		{
			return false;
		}
		Dictionary<uint, DataWrapper> dictionary = mLstID2WapDict[(int)value];
		if (dictionary == null)
		{
			return false;
		}
		try
		{
			uint num = br.ReadUInt32();
			int num2 = br.ReadInt32();
			mLstTypeSize[(int)dt] = num2;
			if (num == 0)
			{
				return true;
			}
			MemoryStream input = new MemoryStream(br.ReadBytes((int)(num * 6)));
			uint count = br.ReadUInt32();
			MemoryStream s = new MemoryStream(br.ReadBytes((int)count));
			BinaryReader binaryReader = new BinaryReader(input);
			for (int i = 0; i < num; i++)
			{
				DataWrapper dataWrapper = new DataWrapper(dt);
				uint num3 = binaryReader.ReadUInt32();
				int len = binaryReader.ReadUInt16();
				dataWrapper.data = new DATA_COMPRESSED(len);
				dataWrapper.data.dataman = this;
				dataWrapper.data.load(s);
				dictionary[num3] = dataWrapper;
				if (decompress)
				{
					dataWrapper.data = DecompressData(dataWrapper.data, dataWrapper.type);
					if (dataWrapper.data == null)
					{
						UELogMan.LogError("Data " + dt.ToString() + " TID:" + num3 + " decompress error!");
					}
					dataWrapper.decompressed = true;
				}
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError(ex.ToString());
			return false;
		}
		return true;
	}

	public DATA_BASE GetNextData(ID_SPACE space, ref uint id, ref DATA_TYPE dt)
	{
		id = 0u;
		dt = DATA_TYPE.DT_INVALID;
		if (!mLstID2WapDictEnum[(int)space].MoveNext())
		{
			return null;
		}
		DataWrapper value = mLstID2WapDictEnum[(int)space].Current.Value;
		if (value == null || value.data == null)
		{
			return null;
		}
		if (!value.decompressed)
		{
			value.data = DecompressData(value.data, value.type);
			value.decompressed = true;
		}
		return value.data;
	}

	public DATA_BASE GetData(uint tid, ID_SPACE space, out DATA_TYPE dt)
	{
		dt = DATA_TYPE.DT_INVALID;
		Dictionary<uint, DataWrapper> dictionary = mLstID2WapDict[(int)space];
		if (dictionary == null)
		{
			return null;
		}
		DataWrapper value;
		dictionary.TryGetValue(tid, out value);
		if (value == null)
		{
			return null;
		}
		if (!value.decompressed)
		{
			value.data = DecompressData(value.data, value.type);
			value.decompressed = true;
		}
		dt = value.type;
		return value.data;
	}

	public int GetDataNum(ID_SPACE space)
	{
		return mLstID2WapDict[(int)space].Count;
	}

	public DATA_TYPE GetDataType(uint tid, ID_SPACE space)
	{
		DataWrapper value;
		if (mLstID2WapDict[(int)space].TryGetValue(tid, out value) && value != null)
		{
			return value.type;
		}
		return DATA_TYPE.DT_INVALID;
	}

	public int GetDataTypeSize(DATA_TYPE dt)
	{
		if (dt <= DATA_TYPE.DT_INVALID || dt >= DATA_TYPE.DT_MAX)
		{
			return 0;
		}
		return mLstTypeSize[(int)dt];
	}

	public bool LoadPathData(string folder)
	{
		string path = folder + "&data_path";
		if (!mDataPath.LoadData(path))
		{
			return false;
		}
		return true;
	}

	public bool LoadTextData(string folder)
	{
		string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(folder + "&data_text");
		if (!mDataText.LoadData(localizeFilePath))
		{
			return false;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath(folder + "&data_talk_text");
		if (!mTalkText.LoadData(localizeFilePath))
		{
			return false;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath(folder + "&data_name_essence");
		if (!mDataNameEssence.LoadData(localizeFilePath))
		{
			return false;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath(folder + "&data_name_config");
		if (!mDataNameConfig.LoadData(localizeFilePath))
		{
			return false;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath(folder + "&data_name_addon");
		if (!mDataNameAddon.LoadData(localizeFilePath))
		{
			return false;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath(folder + "&data_name_talk");
		if (!mDataNameTalk.LoadData(localizeFilePath))
		{
			return false;
		}
		localizeFilePath = UELanguage.Get().GetLocalizeFilePath(folder + "&skill_text");
		if (!mSkillText.LoadData(localizeFilePath))
		{
			return false;
		}
		return true;
	}

	public bool LoadData(string folder)
	{
		if (!LoadPathData(folder))
		{
			return false;
		}
		if (!LoadTextData(folder))
		{
			return false;
		}
		string assetname = folder + "&data_base";
		TextAsset textAsset = UEEngineRoot.ResMgr.GetAsset(assetname) as TextAsset;
		if (textAsset == null)
		{
			return false;
		}
		using (MemoryStream memoryStream = new MemoryStream(textAsset.bytes))
		{
			using (BinaryReader binaryReader = new BinaryReader(memoryStream))
			{
				version = binaryReader.ReadUInt32();
				if (version != 1)
				{
					return false;
				}
				dataVersion = binaryReader.ReadUInt32();
				for (DATA_TYPE dATA_TYPE = DATA_TYPE.DT_PROPERTY_ADDON; dATA_TYPE < DATA_TYPE.DT_MAX; dATA_TYPE++)
				{
					if (!LoadCompressedArray(binaryReader, dATA_TYPE))
					{
						UELogMan.LogError("LoadCompressedArray Error : dt = " + dATA_TYPE);
						return false;
					}
				}
				binaryReader.Close();
				memoryStream.Close();
			}
		}
		textAsset = null;
		UEEngineRoot.ResMgr.ReleaseAsset(assetname, true);
		return true;
	}

	private void AddTalkIndex(uint id, TALK_PROC data)
	{
	}

	public static DATA_BASE CreateTypeData(DATA_TYPE dt)
	{
		DATA_BASE result = null;
		switch (dt)
		{
		case DATA_TYPE.DT_PROPERTY_ADDON:
			result = new PROPERTY_ADDON();
			break;
		case DATA_TYPE.DT_QTE_CONFIG:
			result = new QTE_CONFIG();
			break;
		case DATA_TYPE.DT_QTE_PLAYER_MONSTER_INTERACTION_CONFIG:
			result = new QTE_PLAYER_MONSTER_INTERACTION_CONFIG();
			break;
		case DATA_TYPE.DT_VIP_CONFIG:
			result = new VIP_CONFIG();
			break;
		case DATA_TYPE.DT_DROP_BY_LEVEL_CONFIG:
			result = new DROP_BY_LEVEL_CONFIG();
			break;
		case DATA_TYPE.DT_GEM_TYPE_CONFIG:
			result = new GEM_TYPE_CONFIG();
			break;
		case DATA_TYPE.DT_BODY_TRANSFORM_CONFIG:
			result = new BODY_TRANSFORM_CONFIG();
			break;
		case DATA_TYPE.DT_COMMON_MONSTER_CONFIG:
			result = new COMMON_MONSTER_CONFIG();
			break;
		case DATA_TYPE.DT_TITLE_PROP_CONFIG:
			result = new TITLE_PROP_CONFIG();
			break;
		case DATA_TYPE.DT_CHARGE_RATIO_CONFIG:
			result = new CHARGE_RATIO_CONFIG();
			break;
		case DATA_TYPE.DT_ENEMY_FACTION_CONFIG:
			result = new ENEMY_FACTION_CONFIG();
			break;
		case DATA_TYPE.DT_ADDON_PACKAGE_CONFIG:
			result = new ADDON_PACKAGE_CONFIG();
			break;
		case DATA_TYPE.DT_ADDON_STORAGE_CONFIG:
			result = new ADDON_STORAGE_CONFIG();
			break;
		case DATA_TYPE.DT_DYNAMIC_INSTANCE_CONFIG:
			result = new DYNAMIC_INSTANCE_CONFIG();
			break;
		case DATA_TYPE.DT_DUNGEON_TIMES_PRICE_CONFIG:
			result = new DUNGEON_TIMES_PRICE_CONFIG();
			break;
		case DATA_TYPE.DT_COPY_WIPEOUT_CONFIG:
			result = new COPY_WIPEOUT_CONFIG();
			break;
		case DATA_TYPE.DT_SOLO_CHALLENGE_DUNGEON_CONFIG:
			result = new SOLO_CHALLENGE_DUNGEON_CONFIG();
			break;
		case DATA_TYPE.DT_LEAGUE_CONFIG:
			result = new LEAGUE_CONFIG();
			break;
		case DATA_TYPE.DT_LEAGUE_REPU_CONFIG:
			result = new LEAGUE_REPU_CONFIG();
			break;
		case DATA_TYPE.DT_LEAGUE_WAR_MAP_CONFIG:
			result = new LEAGUE_WAR_MAP_CONFIG();
			break;
		case DATA_TYPE.DT_LEAGUE_WAR_COPY_CONFIG:
			result = new LEAGUE_WAR_COPY_CONFIG();
			break;
		case DATA_TYPE.DT_MONSTER_NPC_PACK_CONFIG:
			result = new MONSTER_NPC_PACK_CONFIG();
			break;
		case DATA_TYPE.DT_MINE_PACK_CONFIG:
			result = new MINE_PACK_CONFIG();
			break;
		case DATA_TYPE.DT_ENHANCE_RATIO_CONFIG:
			result = new ENHANCE_RATIO_CONFIG();
			break;
		case DATA_TYPE.DT_ENHANCE_ADDON_CONFIG:
			result = new ENHANCE_ADDON_CONFIG();
			break;
		case DATA_TYPE.DT_ENHANCE_TRANSFER_CONFIG:
			result = new ENHANCE_TRANSFER_CONFIG();
			break;
		case DATA_TYPE.DT_PATH_MOVE_CONFIG:
			result = new PATH_MOVE_CONFIG();
			break;
		case DATA_TYPE.DT_TASK_FIX_CONFIG:
			result = new TASK_FIX_CONFIG();
			break;
		case DATA_TYPE.DT_REPUTATION_CONFIG:
			result = new REPUTATION_CONFIG();
			break;
		case DATA_TYPE.DT_PARAM_ADJUST_CONFIG:
			result = new PARAM_ADJUST_CONFIG();
			break;
		case DATA_TYPE.DT_RESURRECT_TIME_CONFIG:
			result = new RESURRECT_TIME_CONFIG();
			break;
		case DATA_TYPE.DT_SELF_SERVICE_CONFIG:
			result = new SELF_SERVICE_CONFIG();
			break;
		case DATA_TYPE.DT_SPECIAL_ID_CONFIG:
			result = new SPECIAL_ID_CONFIG();
			break;
		case DATA_TYPE.DT_VITAL_BUY_CONFIG:
			result = new VITAL_BUY_CONFIG();
			break;
		case DATA_TYPE.DT_PLAYER_LEVELEXP_CONFIG:
			result = new PLAYER_LEVELEXP_CONFIG();
			break;
		case DATA_TYPE.DT_TEXT_PACK_CONFIG:
			result = new TEXT_PACK_CONFIG();
			break;
		case DATA_TYPE.DT_ITEM_EXCHANGE_CONFIG:
			result = new ITEM_EXCHANGE_CONFIG();
			break;
		case DATA_TYPE.DT_REFINE_ADDON_CONFIG:
			result = new REFINE_ADDON_CONFIG();
			break;
		case DATA_TYPE.DT_REFINE_STORAGE_CONFIG:
			result = new REFINE_STORAGE_CONFIG();
			break;
		case DATA_TYPE.DT_SYSTEM_MAIL_CONFIG:
			result = new SYSTEM_MAIL_CONFIG();
			break;
		case DATA_TYPE.DT_BATTLE_FIELD_CONFIG:
			result = new BATTLE_FIELD_CONFIG();
			break;
		case DATA_TYPE.DT_SUMMON_MONSTER_NPC_PACK_CONFIG:
			result = new SUMMON_MONSTER_NPC_PACK_CONFIG();
			break;
		case DATA_TYPE.DT_SUMMON_MINE_PACK_CONFIG:
			result = new SUMMON_MINE_PACK_CONFIG();
			break;
		case DATA_TYPE.DT_SUMMON_CATEGORY_CONFIG:
			result = new SUMMON_CATEGORY_CONFIG();
			break;
		case DATA_TYPE.DT_CHARRACTER_CLASS_CONFIG:
			result = new CHARACTER_CLASS_CONFIG();
			break;
		case DATA_TYPE.DT_EQUIPMENT_PROPERTY_RANDOM_CONFIG:
			result = new EQUIPMENT_PROPERTY_RANDOM_CONFIG();
			break;
		case DATA_TYPE.DT_LEVEL_ADAPT_WEIGHT_CONFIG:
			result = new LEVEL_ADAPT_WEIGHT_CONFIG();
			break;
		case DATA_TYPE.DT_MOUNT_CONFIG:
			result = new MOUNT_CONFIG();
			break;
		case DATA_TYPE.DT_MOUNT_STAGE_CONFIG:
			result = new MOUNT_STAGE_CONFIG();
			break;
		case DATA_TYPE.DT_MOUNT_STAR_CONFIG:
			result = new MOUNT_STAR_CONFIG();
			break;
		case DATA_TYPE.DT_EQUIPMENT_ESSENCE:
			result = new EQUIPMENT_ESSENCE();
			break;
		case DATA_TYPE.DT_SUITE_CONFIG:
			result = new SUITE_CONFIG();
			break;
		case DATA_TYPE.DT_DROPTABLE_CONFIG:
			result = new DROPTABLE_CONFIG();
			break;
		case DATA_TYPE.DT_MONSTER_CONFIG:
			result = new MONSTER_CONFIG();
			break;
		case DATA_TYPE.DT_LOTTERY_CONFIG:
			result = new LOTTERY_CONFIG();
			break;
		case DATA_TYPE.DT_MOUNT_TRANS_CARD_ESSENCE:
			result = new MOUNT_TRANS_CARD_ESSENCE();
			break;
		case DATA_TYPE.DT_GIFT_BAG_ESSENCE:
			result = new GIFT_BAG_ESSENCE();
			break;
		case DATA_TYPE.DT_SKILLMATTER_ESSENCE:
			result = new SKILLMATTER_ESSENCE();
			break;
		case DATA_TYPE.DT_TASKDICE_ESSENCE:
			result = new TASKDICE_ESSENCE();
			break;
		case DATA_TYPE.DT_ENHANCE_ITEM_ESSENCE:
			result = new ENHANCE_ITEM_ESSENCE();
			break;
		case DATA_TYPE.DT_LUCKY_STONE_ESSENCE:
			result = new LUCKY_STONE_ESSENCE();
			break;
		case DATA_TYPE.DT_COMMON_MATERIAL_ESSENCE:
			result = new COMMON_MATERIAL_ESSENCE();
			break;
		case DATA_TYPE.DT_GEM_ESSENCE:
			result = new GEM_ESSENCE();
			break;
		case DATA_TYPE.DT_NPC_CONFIG:
			result = new NPC_CONFIG();
			break;
		case DATA_TYPE.DT_MINE_CONFIG:
			result = new MINE_CONFIG();
			break;
		case DATA_TYPE.DT_SUBOBJ_CONFIG:
			result = new SUBOBJ_CONFIG();
			break;
		case DATA_TYPE.DT_SKIN_CONFIG:
			result = new SKIN_CONFIG();
			break;
		case DATA_TYPE.DT_SKILL_RUNE_CONFIG:
			result = new SKILL_RUNE_CONFIG();
			break;
		case DATA_TYPE.DT_TALK_PROC:
			result = new TALK_PROC();
			break;
		case DATA_TYPE.DT_ENHANCE_LEVEL_LIMIT_CONFIG:
			result = new ENHANCE_LEVEL_LIMIT_CONFIG();
			break;
		case DATA_TYPE.DT_SERVANT_COMMNON_CONFIG:
			result = new SERVANT_COMMNON_CONFIG();
			break;
		case DATA_TYPE.DT_SERVANT_CONFIG:
			result = new SERVANT_CONFIG();
			break;
		case DATA_TYPE.DT_SERVANT_LEVELEXP_CONFIG:
			result = new SERVANT_LEVELEXP_CONFIG();
			break;
		case DATA_TYPE.DT_SERVANT_SHAPE_CONFIG:
			result = new SERVANT_SHAPE_CONFIG();
			break;
		case DATA_TYPE.DT_SERVANT_STONE_ESSENCE:
			result = new SERVANT_STONE_ESSENCE();
			break;
		case DATA_TYPE.DT_EQUIP_MATERIAL_ESSENCE:
			result = new EQUIP_MATERIAL_ESSENCE();
			break;
		case DATA_TYPE.DT_MINION_MATERIAL_ESSENCE:
			result = new MINION_MATERIAL_ESSENCE();
			break;
		case DATA_TYPE.DT_LEVEL_VITAL_MAX_CONFIG:
			result = new LEVEL_VITAL_MAX_CONFIG();
			break;
		case DATA_TYPE.DT_EQUIPMENT_COMPOSE_CONFIG:
			result = new EQUIPMENT_COMPOSE_CONFIG();
			break;
		case DATA_TYPE.DT_EQUIPMENT_DECOMPOSE_CONFIG:
			result = new EQUIPMENT_DECOMPOSE_CONFIG();
			break;
		case DATA_TYPE.DT_MIDAS_CONFIG:
			result = new MIDAS_CONFIG();
			break;
		case DATA_TYPE.DT_PVP_LADDER_CONFIG:
			result = new PVPLADDER_CONFIG();
			break;
		case DATA_TYPE.DT_WING_CONFIG:
			result = new WING_CONFIG();
			break;
		case DATA_TYPE.DT_WING_UPGRADE_CONFIG:
			result = new WING_UPGRADE_CONFIG();
			break;
		case DATA_TYPE.DT_EXCHANGE_STORE_CONFIG:
			result = new EXCHANGE_STORE_CONFIG();
			break;
		case DATA_TYPE.DT_FATIGUE_CONFIG:
			result = new FATIGUE_CONFIG();
			break;
		case DATA_TYPE.DT_ARENA_CONFIG:
			result = new ARENA_CONFIG();
			break;
		case DATA_TYPE.DT_FOLLOWING_CONFIG:
			result = new FOLLOWING_CONFIG();
			break;
		case DATA_TYPE.DT_LEAGUE_ACTIVITY_CONFIG:
			result = new LEAGUE_ACTIVITY_CONFIG();
			break;
		case DATA_TYPE.DT_DAMAGE_AWARD_CONFIG:
			result = new DAMAGE_AWARD_CONFIG();
			break;
		case DATA_TYPE.DT_COMPENSATE_EXP_CONFIG:
			result = new COMPENSATE_EXP_CONFIG();
			break;
		case DATA_TYPE.DT_PROMOTION_AWARD_CONFIG:
			result = new PROMOTION_AWARD_CONFIG();
			break;
		case DATA_TYPE.DT_SACRIFICE_CONFIG:
			result = new SACRIFICE_CONFIG();
			break;
		case DATA_TYPE.DT_ALTAR_CONFIG:
			result = new ALTAR_CONFIG();
			break;
		case DATA_TYPE.DT_CHAOS_WAR_CONFIG:
			result = new CHAOS_WAR_CONFIG();
			break;
		case DATA_TYPE.DT_CHAOS_ELEMENT_CONFIG:
			result = new CHAOS_ELEMENT_CONFIG();
			break;
		case DATA_TYPE.DT_MARRIED_CONFIG:
			result = new MARRIED_CONFIG();
			break;
		case DATA_TYPE.DT_SERVER_PROGRESS_CONFIG:
			result = new ServerProgressConfig();
			break;
		case DATA_TYPE.DT_MOUNT_EQUIP_ESSENCE:
			result = new MOUNT_EQUIP_ESSENCE();
			break;
		case DATA_TYPE.DT_MOUNT_EQUIP_UPGRADE_CONFIG:
			result = new MOUNT_EQUIP_UPGRADE_CONFIG();
			break;
		case DATA_TYPE.DT_CAMP_BATTLE_CONFIG:
			result = new CampBattleConfig();
			break;
		case DATA_TYPE.DT_DAILY_EXCHANGE_LIMIT_ITEM_CONFIG:
			result = new DAILY_EXCHANGE_LIMIT_ITEM_CONFIG();
			break;
		case DATA_TYPE.DT_HOME_CONFIG:
			result = new HOME_CONFIG();
			break;
		case DATA_TYPE.DT_HOME_INDOOR_CONFIG:
			result = new INDOOR_CONFIG();
			break;
		case DATA_TYPE.DT_HOME_LIVABLE_LEVEL_CONFIG:
			result = new HOME_LIVABLE_LEVEL_CONFIG();
			break;
		case DATA_TYPE.DT_BLOOD_ARENA_CONFIG:
			result = new BLOOD_ARENA_CONFIG();
			break;
		case DATA_TYPE.DT_BLOOD_ARENA_SECTION_CONFIG:
			result = new BLOOD_ARENA_SECTION_CONFIG();
			break;
		case DATA_TYPE.DT_FURNITURE_CONFIG:
			result = new FURNITURE_CONFIG();
			break;
		case DATA_TYPE.DT_SERVANT_REFINE_CONFIG:
			result = new SERVANT_REFINE_CONFIG();
			break;
		case DATA_TYPE.DT_UPGRADE_EQUIP_CONFIG:
			result = new UPGRADE_EQUIP_CONFIG();
			break;
		case DATA_TYPE.DT_CASTING_EQUIP_CONFIG:
			result = new CASTING_EQUIP_CONFIG();
			break;
		case DATA_TYPE.DT_MAID_CONFIG:
			result = new MAID_CONFIG();
			break;
		case DATA_TYPE.DT_HORCRUX_CONFIG:
			result = new HORCRUX_CONFIG();
			break;
		case DATA_TYPE.DT_HORCRUX_STAGE_CONFIG:
			result = new HORCRUX_STAGE_CONFIG();
			break;
		case DATA_TYPE.DT_WIPEOUT_WEEK_TASK_CONFIG:
			result = new WIPEOUT_WEEK_TASK_CONFIG();
			break;
		case DATA_TYPE.DT_MOUNT_EQUIP_SLOT_UPGRADE_CONFIG:
			result = new MOUNT_EQUIP_SLOT_UPGRADE_CONFIG();
			break;
		case DATA_TYPE.DT_HOME_VISIT_CONFIG:
			result = new HOME_VISIT_CONFIG();
			break;
		case DATA_TYPE.DT_FURNITURE_SUITE_CONFIG:
			result = new FURNITURE_SUITE_CONFIG();
			break;
		case DATA_TYPE.DT_HOME_COMFORT_CONFIG:
			result = new HOME_COMFORT_CONFIG();
			break;
		case DATA_TYPE.DT_FURNITURE_UPGRADE_CONFIG:
			result = new FURNITURE_UPGRADE_CONFIG();
			break;
		case DATA_TYPE.DT_WING_QUENCHING_CONFIG:
			result = new WING_QUENCHING_CONFIG();
			break;
		case DATA_TYPE.DT_BLOOD_PERFUSION_CONFIG:
			result = new BLOOD_PERFUSION_CONFIG();
			break;
		case DATA_TYPE.DT_TOWER_CONFIG:
			result = new TOWER_CONFIG();
			break;
		case DATA_TYPE.DT_FACTOR_DROP_CONFIG:
			result = new FACTOR_DROP_CONFIG();
			break;
		case DATA_TYPE.DT_STANDARD_LEVEL_PROP_CONFIG:
			result = new STANDARD_LEVEL_PROP();
			break;
		case DATA_TYPE.DT_ROBOT_CRUISING_CONFIG:
			result = new ROBOT_CRUISIONG_CONFIG();
			break;
		case DATA_TYPE.DT_ROBOT_DISPLAY_CONFIG:
			result = new ROBOT_DISPLAY_CONFIG();
			break;
		case DATA_TYPE.DT_RED_PACKET_CONFIG:
			result = new RED_PACKET_CONFIG();
			break;
		case DATA_TYPE.DT_EQUIPSOUL_ESSENCE:
			result = new EQUIPSOUL_ESSENCE();
			break;
		case DATA_TYPE.DT_EQUIPSOUL_REINFORCE_CONFIG:
			result = new EQUIPSOUL_REINFORCE_CONFIG();
			break;
		case DATA_TYPE.DT_EQUIPSOUL_DECOMPOSE_CONFIG:
			result = new EQUIPSOUL_DECOMPOSE_CONFIG();
			break;
		case DATA_TYPE.DT_GEM_CONVERT_CONFIG:
			result = new GEM_CONVERT_CONFIG();
			break;
		case DATA_TYPE.DT_PROF_SWITCH_CONFIG:
			result = new PROF_SWITCH_CONFIG();
			break;
		case DATA_TYPE.DT_AWAKE_LUCKY_CONFIG:
			result = new AWAKE_LUCKY_CONFIG();
			break;
		case DATA_TYPE.DT_CHAT_SKIN_CONFIG:
			result = new CHAT_SKIN_CONFIG();
			break;
		case DATA_TYPE.DT_EQUIPSOUL_PROP_CONFIG:
			result = new EQUIPSOUL_PROP_CONFIG();
			break;
		case DATA_TYPE.DT_RANDOM_ESSENCE:
			result = new RANDOM_ESSENCE();
			break;
		case DATA_TYPE.DT_PLAYER_TRANSFORM_CONFIG:
			result = new PLAYER_TRANSFORM_CONFIG();
			break;
		case DATA_TYPE.DT_RETURNROLE_CONFIG:
			result = new RETURNROLE_CONFIG();
			break;
		case DATA_TYPE.DT_LATTICE_GENERAL_CONFIG:
			result = new LATTICE_GENERAL_CONFIG();
			break;
		case DATA_TYPE.DT_HORCRUX_LATTICE_CONFIG:
			result = new LATTICE_HORCRUX_CONFIG();
			break;
		case DATA_TYPE.DT_LATTICE_COLOR_CONFIG:
			result = new LATTICE_COLOR_CONFIG();
			break;
		case DATA_TYPE.DT_CHAOSMAZE_CONFIG:
			result = new CHAOSMAZE_CONFIG();
			break;
		case DATA_TYPE.DT_MERGE_EQUIP_CONFIG:
			result = new MERGE_EQUIP_CONFIG();
			break;
		case DATA_TYPE.DT_EQUIP_TRAIN_CONFIG:
			result = new EQUIP_TRAIN_CONFIG();
			break;
		case DATA_TYPE.DT_EQUIP_ADVANCE_CONFIG:
			result = new EQUIP_ADVANCE_CONFIG();
			break;
		case DATA_TYPE.DT_MILITARY_MEDAL_ESSENCE:
			result = new MILITARY_MEDAL_ESSENCE();
			break;
		case DATA_TYPE.DT_MILITARY_MEDAL_UPGRADE_CONFIG:
			result = new MILITARY_MEDAL_UPGRADE_CONFIG();
			break;
		case DATA_TYPE.DT_MILITARY_MEDAL_DECOMPOSE_CONFIG:
			result = new MILITARY_MEDAL_DECOMPOSE_CONFIG();
			break;
		case DATA_TYPE.DT_MILITARY_TITLE_CONFIG:
			result = new MILITARY_TITLE_CONFIG();
			break;
		case DATA_TYPE.DT_APOCALYPSE_MAZE_CONFIG:
			result = new APOCALYPSE_MAZE_CONFIG();
			break;
		case DATA_TYPE.DT_APOCALYPSE_INSTANCE_CONFIG:
			result = new APOCALYPSE_INSTANCE_CONFIG();
			break;
		case DATA_TYPE.DT_APOCALYPSE_EPOCH_CONFIG:
			result = new APOCALYPSE_EPOCH_CONFIG();
			break;
		case DATA_TYPE.DT_APOCALYPSE_MONSTER_CONFIG:
			result = new APOCALYPSE_MONSTER_CONFIG();
			break;
		case DATA_TYPE.DT_APOCALYPSE_MYSTIC_CONFIG:
			result = new APOCALYPSE_MYSTIC_CONFIG();
			break;
		case DATA_TYPE.DT_SERVANT_EQUIP_ESSENCE:
			result = new SERVANT_EQUIP_ESSENCE();
			break;
		case DATA_TYPE.DT_SERVANT_EQUIP_SUIT_CONFIG:
			result = new SERVANT_EQUIP_SUIT_CONFIG();
			break;
		case DATA_TYPE.DT_SERVANT_EQUIP_DECOMPOSE_CONFIG:
			result = new SERVANT_EQUIP_DECOMPOSE_CONFIG();
			break;
		case DATA_TYPE.DT_SERVANT_EQUIP_UPGRADE_BLESS_CONFIG:
			result = new SERVANT_EQUIP_UPGRADE_BLESS_CONFIG();
			break;
		case DATA_TYPE.DT_SERVANT_EQUIP_UPGRADE_CONFIG:
			result = new SERVANT_EQUIP_UPGRADE_CONFIG();
			break;
		case DATA_TYPE.DT_COMMON_CULTIVATE_STORAGE_OPEN_CONFIG:
			result = new COMMON_CULTIVATE_STORAGE_OPEN_CONFIG();
			break;
		case DATA_TYPE.DT_COMMON_CULTIVATE_STORAGE_CONFIG:
			result = new COMMON_CULTIVATE_STORAGE_CONFIG();
			break;
		case DATA_TYPE.DT_COMMON_CULTIVATE_PACKAGE_CONFIG:
			result = new COMMON_CULTIVATE_PACKAGE_CONFIG();
			break;
		case DATA_TYPE.DT_COMMON_CULTIVATE_STAGE_CONFIG:
			result = new COMMON_CULTIVATE_STAGE_CONFIG();
			break;
		}
		return result;
	}

	public DATA_BASE DecompressData(DATA_BASE data, DATA_TYPE dt)
	{
		DATA_COMPRESSED dATA_COMPRESSED = data as DATA_COMPRESSED;
		if (dATA_COMPRESSED == null)
		{
			return null;
		}
		int dataTypeSize = GetDataTypeSize(dt);
		byte[] array = new byte[dataTypeSize];
		UEZLibError uEZLibError;
		lock (_decompLock)
		{
			uEZLibError = UEZLib.zLibUnCompress(array, dATA_COMPRESSED.data);
		}
		if (uEZLibError == UEZLibError.GZ_OK)
		{
			DATA_BASE dATA_BASE = CreateTypeData(dt);
			if (dATA_BASE != null)
			{
				dATA_BASE.dataman = this;
				try
				{
					dATA_BASE.load(new MemoryStream(array));
					return dATA_BASE;
				}
				catch (Exception)
				{
					UELogMan.LogError("Data Decompress Error: " + dt);
					return null;
				}
			}
		}
		return null;
	}

	public string GetPathByID(uint idpath)
	{
		return mDataPath.GetStringByID(idpath);
	}

	public string GetTextByID(uint idtext)
	{
		return mDataText.GetStringByID(idtext);
	}

	public string GetNameByID(ID_SPACE space, uint idName)
	{
		switch (space)
		{
		case ID_SPACE.ID_SPACE_ESSENCE:
			return mDataNameEssence.GetStringByID(idName);
		case ID_SPACE.ID_SPACE_ADDON:
			return mDataNameAddon.GetStringByID(idName);
		case ID_SPACE.ID_SPACE_CONFIG:
			return mDataNameConfig.GetStringByID(idName);
		default:
			return string.Empty;
		}
	}

	public string GetTalkTextByID(uint idtext)
	{
		return mTalkText.GetStringByID(idtext);
	}

	public string GetSkillTextByID(uint idtext)
	{
		return mSkillText.GetStringByID(idtext);
	}
}
