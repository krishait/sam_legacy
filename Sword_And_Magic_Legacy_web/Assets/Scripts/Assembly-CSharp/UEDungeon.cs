using System;
using System.Collections.Generic;
using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UEDungeon
{
	public enum DUNGEON_GRADE
	{
		DUNGEON_GRADE_DEFULT = 0,
		DUNGEON_GRADE_COMMON = 1,
		DUNGEON_GRADE_HARD = 2,
		DUNGEON_GRADE_HELL = 3,
		DUNGEON_GRADE_INFERNO = 4
	}

	public enum DUNGEON_TYPE
	{
		ERROR = -1,
		SINGLE = 0,
		TEAM = 1,
		NEWBIE = 2,
		TASK = 3,
		LEAGUE = 4,
		PVP = 5,
		ARENA3V3 = 6,
		BATTLE = 7,
		CHAOS_WAR = 8,
		HOME_HOUSE = 9,
		BLOODARENA = 10,
		TOWER = 12,
		PLAYER_TRANSFORM = 13,
		APOCALYPSE_MAZE = 14,
		COUNT = 15
	}

	public enum DUNGEON_REGISTE_TYPE
	{
		SINGE = 0,
		SINGE_LEADER = 1
	}

	public enum DUNGEON_REGISTE_RESULT
	{
		REGISTE_OK = 0,
		IN_DUNGEON = 1,
		ONLY_LEADER = 2,
		ERRO_LV = 3,
		NO_OPEN = 4,
		NOT_INT_OPEN_TIME = 5,
		TICKET_NOT_ENOUGH = 6,
		VITAL_NOT_ENOUGH = 7,
		DAILY_COUNTER_NOT_ENOUGH = 8,
		OTHER = 9
	}

	public enum DUNGEON_OPEN_TIME_TYPE
	{
		TIME_INVALID = 0,
		TIME_DATE = 1,
		TIME_MONTH = 2,
		TIME_WEEK = 3,
		TIME_DAY = 4
	}

	public enum DUNGEON_TOWER_MODE
	{
		Invalid = -1,
		Normal = 0,
		Challenge = 1,
		Count = 2
	}

	public enum DUNGEON_TOWER_CHALLENGE_TICKET_BUY_WAY
	{
		Item = 0,
		Diamond = 1
	}

	public enum DUNGEON_TOWER_RESULT
	{
		NotValid = -1,
		Normal = 0,
		RefreshSelfRecord = 1,
		RefreshServerRecord = 2
	}

	public enum DUNGEON_UI_TYPE
	{
		InValid = -1,
		Normal = 0,
		Hell = 2,
		Purgatory = 3
	}

	public class DungeonCounter
	{
		public int dailyCounter;

		public int dailyMaxCounter;

		public DungeonCounter()
		{
			dailyCounter = 0;
			dailyMaxCounter = 0;
		}
	}

	public class BattleInfo
	{
		public long roleid;

		public byte prof;

		public byte gender;

		public long damage;
	}

	public const int EVERY_SECOND_COUNTER = 1000;

	public uint LastTemplID;

	public uint CurTemplID;

	public uint CountDownTime;

	public uint DyingTimes;

	public float UsedTime;

	public int used_time_Battle;

	public short count;

	public long allDamage;

	public List<BattleInfo> battleInfos;

	private Dictionary<uint, DungeonCounter> mMapDungeonTimes;

	private Dictionary<int, int> mMapDifficultyResetTimes;

	private Dictionary<uint, int> mMapInstanceIDStarNum;

	private UECounter mStayCounter;

	private UECounter mSecondCounter;

	private int mLastToStringTime = -1;

	private Dictionary<uint, DUNGEON_TYPE> mWaitRegisteDic;

	private static int mWaitRegisteTimeOut = 1000;

	private bool isInChaosMaze;

	public int RealDamageRatio;

	private const string AUTOMATCH_SELECT_KEY = "AUTOMATCHSELECT";

	private List<uint> mAutoMatch_SelectIds;

	private const string AUTOMATCH_DELETE_KEY = "AUTOMATCHDELETE";

	private List<uint> mAutoMatch_DeleteIds;

	private Dictionary<DUNGEON_TOWER_MODE, List<UEGSS2CTowerRe.TowerLayerInfo>> mTowerinfo = new Dictionary<DUNGEON_TOWER_MODE, List<UEGSS2CTowerRe.TowerLayerInfo>>();

	private UEGSS2CTowerRe[] mTowerserverData = new UEGSS2CTowerRe[2];

	private bool isShowTowerResult;

	private int serverTopTime = -1;

	private int hostPassTime = -1;

	private int hostRecordTime = -1;

	private int selectTowerlayer = -1;

	private DUNGEON_TOWER_MODE selectedTowerMode = DUNGEON_TOWER_MODE.Invalid;

	private UEGSS2CInstanceGrade towerResultInfo;

	private List<UEIvtrItem> dropItems = new List<UEIvtrItem>();

	public List<List<UIDataDungeon>> LstsDungeon { get; set; }

	public bool is_FastTween_First_Play { get; set; }

	public bool is_dyingTween_First_Play { get; set; }

	public UEDungeon()
	{
		mStayCounter = new UECounter();
		mStayCounter.period = 10000u;
		mStayCounter.pause = true;
		mSecondCounter = new UECounter();
		mSecondCounter.period = 1000u;
		mSecondCounter.Reset();
		mMapDungeonTimes = new Dictionary<uint, DungeonCounter>();
		mMapDifficultyResetTimes = new Dictionary<int, int>();
		mMapInstanceIDStarNum = new Dictionary<uint, int>();
		is_FastTween_First_Play = true;
		is_dyingTween_First_Play = true;
		mLastToStringTime = -1;
		ResetTowerRecordInfo();
	}

	public void Release()
	{
		battleInfos = null;
		mMapDungeonTimes = null;
		mMapDifficultyResetTimes = null;
		mMapInstanceIDStarNum = null;
		mTowerserverData = null;
		mTowerinfo = null;
	}

	public bool Init()
	{
		LstsDungeon = UIDataUtil.GetLstDungeons();
		return true;
	}

	public void Tick(uint deltaTime)
	{
		uint realTickTime = UEGlobal.GetRealTickTime();
		if (!mStayCounter.pause)
		{
			if (mStayCounter.IncCounter(realTickTime))
			{
				EndDungeon();
			}
			else if (mSecondCounter.IncCounter(realTickTime))
			{
				mSecondCounter.Reset();
				uint num = (mStayCounter.period - mStayCounter.counter) / 1000;
				if (mLastToStringTime != num)
				{
					mLastToStringTime = (int)num;
					string counterInfo = UIUtility.TimeToString2((int)num);
					if (GetDungeonType() == DUNGEON_TYPE.BATTLE)
					{
						DlgBattleResult dialog = UEGlobal.GetUIMan().GetDialog<DlgBattleResult>();
						if (dialog != null)
						{
							dialog.SetCounterInfo(counterInfo);
						}
					}
					else if (GetDungeonType() == DUNGEON_TYPE.CHAOS_WAR)
					{
						DlgChaosBattleResult dialog2 = UEGlobal.GetUIMan().GetDialog<DlgChaosBattleResult>();
						if (dialog2 != null)
						{
							dialog2.SetCounterInfo(counterInfo);
						}
					}
					else if (GetDungeonType() == DUNGEON_TYPE.PLAYER_TRANSFORM)
					{
						DlgBattleResult dialog3 = UEGlobal.GetUIMan().GetDialog<DlgBattleResult>();
						if (dialog3 != null)
						{
							dialog3.SetCounterInfo(counterInfo);
						}
					}
					else
					{
						DlgInstanceResult dialog4 = UEGlobal.GetUIMan().GetDialog<DlgInstanceResult>();
						if (dialog4 != null)
						{
							dialog4.SetCounterInfo(counterInfo);
						}
					}
				}
			}
		}
		if ((UEPlayerUtil.IsHostInInstance() || isInChaosMaze) && CountDownTime != 0)
		{
			UsedTime += (float)realTickTime * 0.001f;
		}
	}

	public void Clear()
	{
	}

	public void SetBattleResultDPSInfo(UEGSS2CInstanceBattleInfo cmd)
	{
		count = cmd.count;
		used_time_Battle = cmd.used_time;
		battleInfos = new List<BattleInfo>();
		allDamage = 0L;
		long num = 0L;
		for (int i = 0; i < count; i++)
		{
			BattleInfo battleInfo = new BattleInfo();
			battleInfo.damage = cmd.battleInfos[i].damage;
			battleInfo.prof = cmd.battleInfos[i].prof;
			battleInfo.roleid = cmd.battleInfos[i].roleid;
			battleInfo.gender = cmd.battleInfos[i].gender;
			allDamage += battleInfo.damage;
			battleInfos.Add(battleInfo);
			long hostPlayerID = UEGlobal.GetHostPlayerID();
			if (cmd.battleInfos[i].roleid == hostPlayerID)
			{
				num = cmd.battleInfos[i].damage;
			}
		}
		DlgInstanceTime dialog = UEGlobal.GetUIMan().GetDialog<DlgInstanceTime>();
		if (dialog != null)
		{
			if (allDamage == 0)
			{
				dialog.UpdateDamageRatio(0);
				return;
			}
			RealDamageRatio = (int)((float)num * 100f / (float)allDamage);
			dialog.UpdateDamageRatio(RealDamageRatio);
		}
	}

	public void SortBattleInfo()
	{
		battleInfos.Sort(sortBattleInfo);
	}

	private int sortBattleInfo(BattleInfo a, BattleInfo b)
	{
		if (a.damage > b.damage)
		{
			return -1;
		}
		if (a.damage < b.damage)
		{
			return 1;
		}
		return 0;
	}

	public void SetCounterInfoByTime(bool needCounter, uint staytime)
	{
		if (needCounter)
		{
			mStayCounter.period = staytime;
			mStayCounter.Reset();
			mStayCounter.pause = false;
			mSecondCounter.Reset();
		}
	}

	public void SetCounterInfo(bool needCounter, uint tempID)
	{
		if (needCounter)
		{
			CurTemplID = tempID;
			DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(CurTemplID);
			if (dungeonConfig != null)
			{
				mStayCounter.period = dungeonConfig.count_down_on_finish * 1000;
			}
			mStayCounter.Reset();
			mStayCounter.pause = false;
			mSecondCounter.Reset();
		}
	}

	public DUNGEON_TYPE GetDungeonType()
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(CurTemplID);
		if (dungeonConfig != null)
		{
			return (DUNGEON_TYPE)dungeonConfig.type;
		}
		return DUNGEON_TYPE.ERROR;
	}

	public DungeonCounter GetDailyCounter(uint templId)
	{
		if (templId == 0)
		{
			return null;
		}
		DungeonCounter value;
		if (mMapDungeonTimes != null && mMapDungeonTimes.TryGetValue(templId, out value))
		{
			return value;
		}
		value = new DungeonCounter();
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(templId);
		if (dungeonConfig != null)
		{
			value.dailyMaxCounter = (int)dungeonConfig.daily_limit;
		}
		return value;
	}

	public int GetDifficultyResetTime(int difficulty)
	{
		int value = -1;
		mMapDifficultyResetTimes.TryGetValue(difficulty, out value);
		return value;
	}

	public int GetDifficultyMaxResetTime(int difficulty)
	{
		int result = 0;
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig != null)
		{
			int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
			if (num < vipConfig.level_conf.Length)
			{
				switch (difficulty)
				{
				case 1:
				case 2:
					result = vipConfig.level_conf[num].max_dungeon_buy_times;
					break;
				case 3:
					result = vipConfig.level_conf[num].hell_instance_reset_time;
					break;
				case 4:
					result = vipConfig.level_conf[num].inferno_instance_reset_time;
					break;
				}
			}
		}
		return result;
	}

	public void OnDataReceived(UEGSS2CPlayerInstanceTimesData data)
	{
		for (int i = 0; i < data.count1; i++)
		{
			DungeonCounter value;
			if (!mMapDungeonTimes.TryGetValue(data.InstTimes[i].instance_tid, out value))
			{
				value = new DungeonCounter();
				mMapDungeonTimes.Add(data.InstTimes[i].instance_tid, value);
			}
			value.dailyCounter = data.InstTimes[i].daily_times;
			value.dailyMaxCounter = (int)UEDataUtil.GetDungeonConfig(data.InstTimes[i].instance_tid).daily_limit;
		}
		for (int j = 0; j < data.count2; j++)
		{
			int value2 = -1;
			if (!mMapDifficultyResetTimes.TryGetValue(data.ResetTimes[j].difficulty, out value2))
			{
				mMapDifficultyResetTimes.Add(data.ResetTimes[j].difficulty, data.ResetTimes[j].reset_times);
			}
			else
			{
				mMapDifficultyResetTimes[data.ResetTimes[j].difficulty] = data.ResetTimes[j].reset_times;
			}
		}
		DlgDungeon dialog = UEGlobal.GetUIMan().GetDialog<DlgDungeon>();
		if (dialog != null && dialog.gameObject.activeSelf)
		{
			if (dialog._vitalLabel != null && UEGlobal.GetHostTreasure() != null)
			{
				dialog._vitalLabel.text = UEGlobal.GetHostTreasure().GetVitalStr();
			}
			DlgDungeonCell currentSelectCell = dialog.GetCurrentSelectCell();
			if (currentSelectCell != null)
			{
				currentSelectCell.UpdateUI();
			}
		}
	}

	public void OnEnterDungeon(int templId, uint countDownTime, uint usedTime, uint dyingTimes, bool isChaosMaze = false)
	{
		LastTemplID = CurTemplID;
		CurTemplID = (uint)templId;
		DyingTimes = dyingTimes;
		is_FastTween_First_Play = true;
		is_dyingTween_First_Play = true;
		RealDamageRatio = 0;
		if (UEGlobal.GetHostPlayer() != null)
		{
			UEGlobal.GetHostPlayer().RecordPlayerLevel();
		}
		if (!isChaosMaze)
		{
			isInChaosMaze = false;
			CountDownTime = countDownTime;
			UsedTime = usedTime;
			return;
		}
		isInChaosMaze = true;
		UESpecialMapMan specialMapMan = UEGlobal.GetSpecialMapMan();
		if (specialMapMan != null)
		{
			CountDownTime = (uint)specialMapMan.GetChaosMazeLeftTime();
			UsedTime = 0f;
		}
		else
		{
			CountDownTime = 0u;
			UsedTime = 0f;
		}
	}

	public void OnEnterWorld()
	{
		if (UEPlayerUtil.IsHostInInstance() || UEPlayerUtil.IsHostInChaosMazeMap())
		{
			return;
		}
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(LastTemplID);
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (dungeonConfig == null || clientSpecialConf == null || hostPlayer == null)
		{
			return;
		}
		if (dungeonConfig.type == 5)
		{
			if (hostPlayer.Level >= clientSpecialConf.OpenArenaOffLinelevel)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgArenaOffLine>();
			}
		}
		else if (dungeonConfig.type == 14)
		{
			UEHostApocalypseMaze apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
			if (apocalypseMazeMan != null)
			{
				apocalypseMazeMan.OnBackToGlobalWorld();
			}
		}
	}

	public void SetInstanceStarMap(UEGSS2CPlayerInstanceGradesData data)
	{
		if (data == null)
		{
			return;
		}
		for (int i = 0; i < data.count; i++)
		{
			int value;
			if (!mMapInstanceIDStarNum.TryGetValue(data.grades[i].instance_tid, out value))
			{
				mMapInstanceIDStarNum.Add(data.grades[i].instance_tid, data.grades[i].grade);
			}
			else
			{
				mMapInstanceIDStarNum[data.grades[i].instance_tid] = data.grades[i].grade;
			}
		}
	}

	public int GetStarByInstanceID(int iInstanceID)
	{
		int value;
		mMapInstanceIDStarNum.TryGetValue((uint)iInstanceID, out value);
		return value;
	}

	public void EndDungeon()
	{
		mStayCounter.pause = true;
		is_FastTween_First_Play = true;
		is_dyingTween_First_Play = true;
		ResetTowerRecordInfo();
		DlgInstanceResult dialog = UEGlobal.GetUIMan().GetDialog<DlgInstanceResult>();
		if (dialog != null)
		{
			dialog.Close();
		}
		DlgArenaResult dialog2 = UEGlobal.GetUIMan().GetDialog<DlgArenaResult>();
		if (dialog2 != null)
		{
			dialog2.Close();
		}
		DlgHundredTowerTime dialog3 = UIManager.Instance.GetDialog<DlgHundredTowerTime>();
		if (dialog3 != null)
		{
			dialog3.Close();
		}
		DlgApocalypseMazeResult dialog4 = UIManager.Instance.GetDialog<DlgApocalypseMazeResult>();
		if (dialog4 != null)
		{
			dialog4.Close();
		}
		if (battleInfos != null)
		{
			battleInfos.Clear();
		}
	}

	public int GetResetPrice(DUNGEON_GRADE difficult, int times)
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		int result = 0;
		if (specialIDConfig != null)
		{
			DUNGEON_TIMES_PRICE_CONFIG dUNGEON_TIMES_PRICE_CONFIG = null;
			DATA_TYPE dt;
			if (difficult == DUNGEON_GRADE.DUNGEON_GRADE_COMMON)
			{
				dUNGEON_TIMES_PRICE_CONFIG = UEGlobal.GetDataMan().GetData((uint)specialIDConfig.reset_normal_instanc_cash_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as DUNGEON_TIMES_PRICE_CONFIG;
			}
			if (difficult == DUNGEON_GRADE.DUNGEON_GRADE_HARD)
			{
				dUNGEON_TIMES_PRICE_CONFIG = UEGlobal.GetDataMan().GetData((uint)specialIDConfig.reset_hero_instance_cash_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as DUNGEON_TIMES_PRICE_CONFIG;
			}
			if (difficult == DUNGEON_GRADE.DUNGEON_GRADE_HELL)
			{
				dUNGEON_TIMES_PRICE_CONFIG = UEGlobal.GetDataMan().GetData((uint)specialIDConfig.reset_hell_instance_cash_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as DUNGEON_TIMES_PRICE_CONFIG;
			}
			if (difficult == DUNGEON_GRADE.DUNGEON_GRADE_INFERNO)
			{
				dUNGEON_TIMES_PRICE_CONFIG = UEGlobal.GetDataMan().GetData((uint)specialIDConfig.reset_inferno_instance_cash_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as DUNGEON_TIMES_PRICE_CONFIG;
			}
			if (dUNGEON_TIMES_PRICE_CONFIG != null && times > 0 && times <= dUNGEON_TIMES_PRICE_CONFIG.price_conf.Length)
			{
				result = dUNGEON_TIMES_PRICE_CONFIG.price_conf[times - 1];
			}
		}
		return result;
	}

	public string GetDifficultyStr(DUNGEON_GRADE difficulty)
	{
		switch (difficulty)
		{
		case DUNGEON_GRADE.DUNGEON_GRADE_COMMON:
			return UEGlobal.GetString("NORMAL");
		case DUNGEON_GRADE.DUNGEON_GRADE_HARD:
			return UEGlobal.GetString("HARD");
		case DUNGEON_GRADE.DUNGEON_GRADE_HELL:
			return UEGlobal.GetString("HELL");
		case DUNGEON_GRADE.DUNGEON_GRADE_INFERNO:
			return UEGlobal.GetString("INFERNO");
		default:
			return string.Empty;
		}
	}

	public string GetNameWithDiffculty(DYNAMIC_INSTANCE_CONFIG config)
	{
		if (config == null)
		{
			return string.Empty;
		}
		if (config.difficulty != 0 && (config.type == 0 || config.type == 1))
		{
			return string.Format(UEGlobal.GetString("TEAM_MATCH_DIFFICULT_NAME"), config.name, GetDifficultyStr((DUNGEON_GRADE)config.difficulty));
		}
		return config.name;
	}

	public bool CheckDungeonReset(uint dungeonId, bool showNotify)
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(dungeonId);
		if (dungeonConfig == null || dungeonConfig.difficulty == 0)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_RESET_ERRO"));
			}
			return false;
		}
		DungeonCounter dailyCounter = GetDailyCounter(dungeonId);
		if (dailyCounter.dailyCounter < dailyCounter.dailyMaxCounter)
		{
			return false;
		}
		int difficultyResetTime = GetDifficultyResetTime(dungeonConfig.difficulty);
		int difficultyMaxResetTime = GetDifficultyMaxResetTime(dungeonConfig.difficulty);
		if (difficultyResetTime >= difficultyMaxResetTime)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_NUM"));
			}
			return false;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return false;
		}
		long needcash = GetResetPrice((DUNGEON_GRADE)dungeonConfig.difficulty, GetDifficultyResetTime(dungeonConfig.difficulty) + 1);
		long unbindcost = 0L;
		if (!hostTreasure.CheckCash(needcash, ref unbindcost, true, showNotify))
		{
			return false;
		}
		return true;
	}

	public bool CheckDungeonEnterState(int dungeonId, bool showNotify)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (hostPlayer.BindMode != BIND_MODE.BIND_NONE)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_BIND_MODE_ERROR"));
			}
			return false;
		}
		UEHostState uEHostState = hostPlayer.FSM.curState as UEHostState;
		if (uEHostState.idState == STATE_ID.STATE_PATHMOVE)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_PATH_MOVE_ERROR"));
			}
			return false;
		}
		return true;
	}

	public bool CheckDungeonVital(uint dungeonId, bool showNotify)
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(dungeonId);
		return CheckDungeonVital(dungeonConfig, showNotify, true);
	}

	public bool CheckDungeonVital(DYNAMIC_INSTANCE_CONFIG config, bool showNotify, bool popUp)
	{
		if (config == null)
		{
			return false;
		}
		COPY_WIPEOUT_CONFIG dungeonWipeoutConfig = UEDataUtil.GetDungeonWipeoutConfig(config.copy_wipeout_id);
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (dungeonWipeoutConfig != null && hostTreasure != null && dungeonWipeoutConfig.require_vital > hostTreasure.CurVital)
		{
			if (showNotify)
			{
				if (popUp)
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("BUY_VITAL"), GetNameWithDiffculty(config)), string.Empty, CallbackVital);
				}
				else
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUNGEON_ERRO_NOT_VITAL"), GetNameWithDiffculty(config)));
				}
			}
			return false;
		}
		return true;
	}

	public bool CheckDungeonTicket(uint dungeonId, bool showNotify)
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(dungeonId);
		return CheckDungeonTicket(dungeonConfig, showNotify);
	}

	public bool CheckDungeonTicket(DYNAMIC_INSTANCE_CONFIG config, bool showNotify)
	{
		if (config == null)
		{
			return false;
		}
		if (config.premise_item != null)
		{
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)config.premise_item.id) : 0);
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)config.premise_item.id);
			if (ivrtInfo != null && config.premise_item.count > num)
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("NOT_ENOUGH_PREMISE"), ivrtInfo.Name, config.premise_item.count, GetNameWithDiffculty(config)));
				}
				return false;
			}
		}
		return true;
	}

	public void CallbackVital(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgStrengthPoint>();
		}
	}

	public bool CheckDungeonOpen(int dungeonId, bool showNotify)
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig((uint)dungeonId);
		return CheckDungeonOpen(dungeonConfig, showNotify);
	}

	public bool CheckDungeonOpen(DYNAMIC_INSTANCE_CONFIG config, bool showNotify)
	{
		if (config == null)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (config.level > hostPlayer.Level)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUNGEON_ERRO_MIN_LEVEL_SELF"), GetNameWithDiffculty(config), config.min_player_level));
			}
			return false;
		}
		bool isReached = false;
		string notifyStr = string.Empty;
		PreDungeonStarReach(config, ref isReached, ref notifyStr);
		if (!isReached)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(notifyStr);
			}
			return false;
		}
		return true;
	}

	public bool CheckDungeonInOpenTime(uint dungeonId, bool showNotify)
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(dungeonId);
		return CheckDungeonInOpenTime(dungeonConfig, showNotify);
	}

	public bool CheckDungeonInOpenTime(DYNAMIC_INSTANCE_CONFIG config, bool showNotify)
	{
		if (UEGlobal.GetGame() == null)
		{
			return false;
		}
		DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
		int waitTime = 0;
		bool flag = UETimeUtil.InOpenTime(servLocalTime, config.openTimes, ref waitTime);
		if (!flag && showNotify)
		{
			if (waitTime == 0)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUNGEON_ERRO_TIME_CLOSE"), GetNameWithDiffculty(config)));
			}
			else
			{
				string arg = UIUtility.TimeToString2(waitTime);
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUNGEON_ERRO_TIME_NOT_OPEN"), GetNameWithDiffculty(config), arg));
			}
		}
		return flag;
	}

	public void PreDungeonStarReach(int dungeonId, ref bool isReached, ref string notifyStr)
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig((uint)dungeonId);
		if (dungeonConfig != null)
		{
			PreDungeonStarReach(dungeonConfig, ref isReached, ref notifyStr);
		}
	}

	public void PreDungeonStarReach(DYNAMIC_INSTANCE_CONFIG config, ref bool isReached, ref string notifyStr)
	{
		if (config == null)
		{
			return;
		}
		isReached = true;
		if (config.premise_dungeon == null)
		{
			return;
		}
		for (int i = 0; i < config.premise_dungeon.Length; i++)
		{
			if (config.premise_dungeon[i].premise_dungeon_id != 0)
			{
				DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig((uint)config.premise_dungeon[i].premise_dungeon_id);
				if (dungeonConfig != null)
				{
					notifyStr = string.Format(UEGlobal.GetString("TEAM_PRE_INSTANCE_STAR_LESS"), GetNameWithDiffculty(config), GetNameWithDiffculty(dungeonConfig));
				}
				int starByInstanceID = GetStarByInstanceID(config.premise_dungeon[i].premise_dungeon_id);
				if (starByInstanceID < config.premise_dungeon[i].premise_dungeon_score)
				{
					isReached = false;
					break;
				}
			}
		}
	}

	public bool CheckDungeonLv(DYNAMIC_INSTANCE_CONFIG config, bool showNotify)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (config == null && hostPlayer == null)
		{
			return false;
		}
		string empty = string.Empty;
		if (hostPlayer.Level < config.min_player_level)
		{
			if (showNotify)
			{
				empty = string.Format(UEGlobal.GetString("DUNGEON_ERRO_MIN_LEVEL_SELF"), GetNameWithDiffculty(config), config.min_player_level);
				UEGlobal.ShowNotify(empty);
			}
			return false;
		}
		if (config.max_player_level > 0 && hostPlayer.Level > config.max_player_level)
		{
			if (showNotify)
			{
				empty = string.Format(UEGlobal.GetString("DUNGEON_ERRO_MAX_LEVEL_SELF"), GetNameWithDiffculty(config), config.max_player_level);
				UEGlobal.ShowNotify(empty);
			}
			return false;
		}
		if ((config.type == 1 || config.type == 6 || config.type == 10) && hostPlayer.Team != null)
		{
			for (int i = 0; i < hostPlayer.Team.memberList.Count; i++)
			{
				if (hostPlayer.Team.memberList[i].level < config.min_player_level)
				{
					if (showNotify)
					{
						empty = string.Format(UEGlobal.GetString("DUNGEON_ERRO_MIN_LEVEL_MEMBER"), hostPlayer.Team.memberList[i].name.getString("UNICODE"), GetNameWithDiffculty(config), config.min_player_level);
						UEGlobal.ShowNotify(empty);
					}
					return false;
				}
				if (config.max_player_level > 0 && hostPlayer.Team.memberList[i].level > config.max_player_level)
				{
					if (showNotify)
					{
						empty = string.Format(UEGlobal.GetString("DUNGEON_ERRO_MAX_LEVEL_MEMBER"), hostPlayer.Team.memberList[i].name.getString("UNICODE"), GetNameWithDiffculty(config), config.max_player_level);
						UEGlobal.ShowNotify(empty);
					}
					return false;
				}
			}
		}
		return true;
	}

	public bool CheckDungeonCount(uint dungeonId, bool showNotify)
	{
		DungeonCounter dailyCounter = GetDailyCounter(dungeonId);
		if (dailyCounter.dailyCounter >= dailyCounter.dailyMaxCounter)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_ERRO_COUNT"));
			}
			return false;
		}
		return true;
	}

	public DUNGEON_REGISTE_RESULT CheckRegister(uint dungeonId, bool showNotify, bool popBuyVital = true)
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(dungeonId);
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (dungeonConfig == null || hostPlayer == null)
		{
			return DUNGEON_REGISTE_RESULT.OTHER;
		}
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_ERRO_IN_DUNGEON"));
			return DUNGEON_REGISTE_RESULT.IN_DUNGEON;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_CURRENT_PLACE_REGISTER_FORBID"));
			return DUNGEON_REGISTE_RESULT.OTHER;
		}
		if (hostPlayer.IsInParade())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_ERRO_PARADE"));
			return DUNGEON_REGISTE_RESULT.OTHER;
		}
		if (GetDungeonReisterType((DUNGEON_TYPE)dungeonConfig.type) == DUNGEON_REGISTE_TYPE.SINGE_LEADER && dungeonConfig.min_team_members > 1 && hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() != hostPlayer.CID)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUNGEON_ERRO_LEADER_CAN"), GetNameWithDiffculty(dungeonConfig)));
			}
			return DUNGEON_REGISTE_RESULT.ONLY_LEADER;
		}
		if (!CheckDungeonOpen(dungeonConfig, showNotify))
		{
			return DUNGEON_REGISTE_RESULT.NO_OPEN;
		}
		if (!CheckDungeonInOpenTime(dungeonConfig, showNotify))
		{
			return DUNGEON_REGISTE_RESULT.NOT_INT_OPEN_TIME;
		}
		if (!CheckDungeonLv(dungeonConfig, showNotify))
		{
			return DUNGEON_REGISTE_RESULT.ERRO_LV;
		}
		if (dungeonConfig.type == 7)
		{
			if (!CheckDungeonTicket(dungeonConfig, false) && !CheckDungeonVital(dungeonConfig, showNotify, popBuyVital))
			{
				return DUNGEON_REGISTE_RESULT.VITAL_NOT_ENOUGH;
			}
		}
		else
		{
			if (!CheckDungeonTicket(dungeonConfig, showNotify))
			{
				return DUNGEON_REGISTE_RESULT.TICKET_NOT_ENOUGH;
			}
			if (!CheckDungeonVital(dungeonConfig, showNotify, popBuyVital))
			{
				return DUNGEON_REGISTE_RESULT.VITAL_NOT_ENOUGH;
			}
		}
		if (!CheckDungeonCount(dungeonConfig.id, showNotify))
		{
			return DUNGEON_REGISTE_RESULT.DAILY_COUNTER_NOT_ENOUGH;
		}
		UEHostInteratorMan hostInteratorMan = UEGlobal.GetHostInteratorMan();
		if ((hostInteratorMan == null || hostInteratorMan.IsInPVPInteraction()) && (dungeonConfig.type == 0 || dungeonConfig.type == 12))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_ERRO_PVP"));
			return DUNGEON_REGISTE_RESULT.OTHER;
		}
		return DUNGEON_REGISTE_RESULT.REGISTE_OK;
	}

	public DUNGEON_REGISTE_TYPE GetDungeonReisterType(DUNGEON_TYPE dungeonType)
	{
		if (dungeonType == DUNGEON_TYPE.TEAM || dungeonType == DUNGEON_TYPE.ARENA3V3 || dungeonType == DUNGEON_TYPE.BLOODARENA)
		{
			return DUNGEON_REGISTE_TYPE.SINGE_LEADER;
		}
		return DUNGEON_REGISTE_TYPE.SINGE;
	}

	public void AddAutoMatchDungeon(uint dungeonId, DUNGEON_TYPE type)
	{
		if (mWaitRegisteDic == null)
		{
			mWaitRegisteDic = new Dictionary<uint, DUNGEON_TYPE>();
		}
		if (!mWaitRegisteDic.ContainsKey(dungeonId))
		{
			mWaitRegisteDic[dungeonId] = type;
		}
	}

	public void ReduceAutoMathDungeon(uint dungeonId)
	{
		if (mWaitRegisteDic != null && mWaitRegisteDic.ContainsKey(dungeonId))
		{
			mWaitRegisteDic.Remove(dungeonId);
		}
	}

	public void AutoMatchDungeon()
	{
		if (mWaitRegisteDic == null || mWaitRegisteDic.Count <= 0)
		{
			return;
		}
		Dictionary<uint, DUNGEON_TYPE>.Enumerator enumerator = mWaitRegisteDic.GetEnumerator();
		enumerator.MoveNext();
		switch (CheckRegister(enumerator.Current.Key, true, false))
		{
		case DUNGEON_REGISTE_RESULT.REGISTE_OK:
		{
			UETeamPlatformBaseMan teamPlatformManByDungeon = UETeamPlatformBaseMan.GetTeamPlatformManByDungeon(enumerator.Current.Value);
			if (teamPlatformManByDungeon != null)
			{
				if (teamPlatformManByDungeon.RegisterContain(enumerator.Current.Key))
				{
					mWaitRegisteDic.Remove(enumerator.Current.Key);
					AutoMatchDungeon();
				}
				else
				{
					teamPlatformManByDungeon.DoRegister(enumerator.Current.Key);
				}
			}
			return;
		}
		case DUNGEON_REGISTE_RESULT.DAILY_COUNTER_NOT_ENOUGH:
		{
			DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(enumerator.Current.Key);
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUNGEON_COUNT_LIMTI"), GetNameWithDiffculty(dungeonConfig)));
			break;
		}
		}
		mWaitRegisteDic.Remove(enumerator.Current.Key);
		AutoMatchDungeon();
	}

	public int GetCurDungeonDifficult()
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(CurTemplID);
		if (dungeonConfig != null)
		{
			return dungeonConfig.type;
		}
		return -1;
	}

	public static string GetDungeonIcon(DUNGEON_TYPE dungeonType, bool isRandom)
	{
		if (isRandom)
		{
			return "menu_random_ico";
		}
		string empty = string.Empty;
		switch (dungeonType)
		{
		case DUNGEON_TYPE.TASK:
			empty = "menu_leftblock_activity_btn_fg";
			break;
		case DUNGEON_TYPE.TEAM:
			empty = "menu_rightblock_dungeon_btn_fg";
			break;
		case DUNGEON_TYPE.ARENA3V3:
			empty = "menu_rightblock_pvp_btn_fg";
			break;
		case DUNGEON_TYPE.BATTLE:
			empty = "menu_rightblock_pvp_btn_fg";
			break;
		case DUNGEON_TYPE.CHAOS_WAR:
			empty = "menu_rightblock_pvp_btn_fg";
			break;
		case DUNGEON_TYPE.BLOODARENA:
			empty = "menu_rightblock_pvp_btn_fg";
			break;
		}
		return string.Empty;
	}

	public void AddAutoMatchSelectPref(uint dungeonId)
	{
		if (mAutoMatch_SelectIds == null)
		{
			GetAutoMatchSelectPref();
		}
		if (!mAutoMatch_SelectIds.Contains(dungeonId))
		{
			mAutoMatch_SelectIds.Add(dungeonId);
		}
		if (mAutoMatch_DeleteIds != null)
		{
			GetAutoMatchDeletePref();
		}
		if (mAutoMatch_DeleteIds.Contains(dungeonId))
		{
			mAutoMatch_DeleteIds.Remove(dungeonId);
		}
	}

	public void ReduceAutoDeletePref(uint dungeonId)
	{
		if (mAutoMatch_SelectIds == null)
		{
			GetAutoMatchSelectPref();
		}
		if (mAutoMatch_SelectIds.Contains(dungeonId))
		{
			mAutoMatch_SelectIds.Remove(dungeonId);
		}
		if (mAutoMatch_DeleteIds == null)
		{
			GetAutoMatchDeletePref();
		}
		if (!mAutoMatch_DeleteIds.Contains(dungeonId))
		{
			mAutoMatch_DeleteIds.Add(dungeonId);
		}
	}

	public List<uint> GetAutoMatchSelectPref()
	{
		if (mAutoMatch_SelectIds == null)
		{
			mAutoMatch_SelectIds = new List<uint>();
			if (PlayerPrefs.HasKey("AUTOMATCHSELECT"))
			{
				string text = PlayerPrefs.GetString("AUTOMATCHSELECT", string.Empty);
				string[] array = text.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					uint result = 0u;
					if (uint.TryParse(array[i], out result))
					{
						mAutoMatch_SelectIds.Add(result);
					}
				}
			}
		}
		return mAutoMatch_SelectIds;
	}

	public List<uint> GetAutoMatchDeletePref()
	{
		if (mAutoMatch_DeleteIds == null)
		{
			mAutoMatch_DeleteIds = new List<uint>();
			if (PlayerPrefs.HasKey("AUTOMATCHDELETE"))
			{
				string text = PlayerPrefs.GetString("AUTOMATCHDELETE", string.Empty);
				string[] array = text.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					uint result = 0u;
					if (uint.TryParse(array[i], out result))
					{
						mAutoMatch_DeleteIds.Add(result);
					}
				}
			}
		}
		return mAutoMatch_DeleteIds;
	}

	public void SetAutoMatchPref()
	{
		string text = string.Empty;
		if (mAutoMatch_SelectIds != null)
		{
			for (int i = 0; i < mAutoMatch_SelectIds.Count; i++)
			{
				text = ((i != mAutoMatch_SelectIds.Count - 1) ? (text + mAutoMatch_SelectIds[i] + ",") : (text + mAutoMatch_SelectIds[i]));
			}
			PlayerPrefs.SetString("AUTOMATCHSELECT", text);
		}
		string text2 = string.Empty;
		if (mAutoMatch_DeleteIds != null)
		{
			for (int j = 0; j < mAutoMatch_DeleteIds.Count; j++)
			{
				text2 = ((j != mAutoMatch_DeleteIds.Count - 1) ? (text2 + mAutoMatch_DeleteIds[j] + ",") : (text2 + mAutoMatch_DeleteIds[j]));
			}
			PlayerPrefs.SetString("AUTOMATCHDELETE", text2);
		}
	}

	public void OnTowerInfoRe(UEGSS2CTowerRe cmd)
	{
		if (cmd == null || mTowerinfo == null || cmd.mode >= 2)
		{
			return;
		}
		List<UEGSS2CTowerRe.TowerLayerInfo> list = null;
		if (mTowerinfo.ContainsKey((DUNGEON_TOWER_MODE)cmd.mode))
		{
			list = mTowerinfo[(DUNGEON_TOWER_MODE)cmd.mode];
		}
		if (list == null)
		{
			list = new List<UEGSS2CTowerRe.TowerLayerInfo>();
			mTowerinfo.Add((DUNGEON_TOWER_MODE)cmd.mode, list);
		}
		mTowerserverData[cmd.mode] = cmd;
		if (cmd.Layer_num <= 0 || cmd.TowerInfos == null || cmd.TowerInfos.Length <= 0)
		{
			return;
		}
		int num = 0;
		if (cmd.mode == 1)
		{
			for (int i = 0; i < cmd.TowerInfos.Length; i++)
			{
				if (cmd.TowerInfos[i] != null && cmd.TowerInfos[i].fasttime > 0)
				{
					num = i;
					break;
				}
			}
		}
		list.Clear();
		if (num < 0 || num >= cmd.TowerInfos.Length)
		{
			return;
		}
		for (int num2 = cmd.TowerInfos.Length - 1; num2 >= num; num2--)
		{
			if (cmd.TowerInfos[num2] != null)
			{
				list.Add(cmd.TowerInfos[num2]);
			}
		}
	}

	public void OnBuyTowerTicketRe(UEGSS2CBuyTowerChallengeTimeRe cmd)
	{
		if (cmd != null && cmd.retcode == 0 && mTowerserverData != null && mTowerserverData.Length > 1)
		{
			mTowerserverData[1].challenge_buy_limit = cmd.challenge_buy_limit;
			mTowerserverData[1].challenge_resist_time = cmd.challenge_resist_time;
		}
	}

	public UEGSS2CTowerRe GetTowerServerData(DUNGEON_TOWER_MODE mode = DUNGEON_TOWER_MODE.Normal)
	{
		if (mTowerserverData == null || mTowerserverData.Length <= (int)mode || mode <= DUNGEON_TOWER_MODE.Invalid || mode >= DUNGEON_TOWER_MODE.Count)
		{
			return null;
		}
		return mTowerserverData[(int)mode];
	}

	public int GetHostPlayerTowerMostLayer(DUNGEON_TOWER_MODE mode = DUNGEON_TOWER_MODE.Normal)
	{
		if (mTowerinfo == null)
		{
			return -1;
		}
		if (!mTowerinfo.ContainsKey(mode))
		{
			return -1;
		}
		List<UEGSS2CTowerRe.TowerLayerInfo> list = mTowerinfo[mode];
		if (list == null)
		{
			return -1;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list[num] != null && list[num].fasttime > 0)
			{
				return num;
			}
		}
		return -1;
	}

	public int GetHostPlayerTowerLayerPassTime(int layer, DUNGEON_TOWER_MODE mode = DUNGEON_TOWER_MODE.Normal)
	{
		if (mTowerinfo == null)
		{
			return 0;
		}
		if (!mTowerinfo.ContainsKey(mode))
		{
			return 0;
		}
		List<UEGSS2CTowerRe.TowerLayerInfo> list = mTowerinfo[mode];
		if (list == null)
		{
			return 0;
		}
		if (layer < 0 || layer >= list.Count)
		{
			return 0;
		}
		return list[layer].fasttime;
	}

	public bool CheckPassTowerLayer(int layer, DUNGEON_TOWER_MODE mode = DUNGEON_TOWER_MODE.Challenge)
	{
		return GetHostPlayerTowerLayerPassTime(layer, mode) > 0;
	}

	public int GetHundredTowerMaxLayer(DUNGEON_TOWER_MODE mode = DUNGEON_TOWER_MODE.Normal)
	{
		TOWER_CONFIG tOWER_CONFIG = null;
		switch (mode)
		{
		case DUNGEON_TOWER_MODE.Normal:
			tOWER_CONFIG = UEDataUtil.GetTowerConfig();
			break;
		case DUNGEON_TOWER_MODE.Challenge:
			tOWER_CONFIG = UEDataUtil.GetTowerChallengeConfig();
			break;
		}
		int result = 0;
		if (tOWER_CONFIG != null && tOWER_CONFIG.layerInfos != null)
		{
			DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = null;
			for (int num = tOWER_CONFIG.layerInfos.Length - 1; num >= 0; num--)
			{
				if (tOWER_CONFIG.layerInfos[num] != null && tOWER_CONFIG.layerInfos[num].inst_tid > 0)
				{
					dYNAMIC_INSTANCE_CONFIG = UEDataUtil.GetDungeonConfig((uint)tOWER_CONFIG.layerInfos[num].inst_tid);
					if (dYNAMIC_INSTANCE_CONFIG != null)
					{
						result = num + 1;
						break;
					}
				}
			}
			return result;
		}
		return result;
	}

	public int GetHundredTowerExpAdd()
	{
		int num = 0;
		int hostPlayerTowerMostLayer = GetHostPlayerTowerMostLayer();
		int num2 = hostPlayerTowerMostLayer + 1;
		int result = -1;
		if (hostPlayerTowerMostLayer >= 0)
		{
			num = GetHostPlayerTowerLayerPassTime(hostPlayerTowerMostLayer);
			if (num > 0 && num2 > 0)
			{
				float num3 = num;
				float num4 = num2;
				result = UEMathUtil.FloatToInt(num4 * 16f * (1f + 0.3f * (300f - num3) / 300f));
			}
		}
		return result;
	}

	public void ResetTowerRecordInfo()
	{
		isShowTowerResult = false;
		serverTopTime = -1;
		hostPassTime = -1;
		hostRecordTime = -1;
		selectTowerlayer = -1;
		selectedTowerMode = DUNGEON_TOWER_MODE.Invalid;
		towerResultInfo = null;
		dropItems.Clear();
	}

	public void OnDropItemInfo(UEGSS2CInstanceItemDrop cmd)
	{
		if (cmd != null)
		{
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem((uint)cmd.itemInfo.tid, (uint)cmd.itemInfo.expire_date, (int)cmd.itemInfo.count);
			uEIvtrItem.SetItemInfo(cmd.itemInfo.content);
			uEIvtrItem.BindState = (uint)cmd.itemInfo.state;
			dropItems.Add(uEIvtrItem);
		}
	}

	public void SetShowTowerResult()
	{
		isShowTowerResult = true;
		if (selectTowerlayer >= 0 && selectedTowerMode > DUNGEON_TOWER_MODE.Invalid && selectedTowerMode < DUNGEON_TOWER_MODE.Count)
		{
			UEC2SCmd.GetTowerLayerInfo(selectTowerlayer, (byte)selectedTowerMode);
		}
		else
		{
			ResetTowerRecordInfo();
		}
	}

	public void SaveTowerHostRecord(int record, UEGSS2CInstanceGrade cmd)
	{
		hostRecordTime = record;
		towerResultInfo = cmd;
	}

	public void ShowTowerResult(UEGSS2CTowerLayerRe cmd)
	{
		if (!isShowTowerResult || cmd == null || cmd.layer - 1 != selectTowerlayer)
		{
			return;
		}
		DUNGEON_TOWER_RESULT towerPassResult = GetTowerPassResult(cmd);
		if (towerPassResult != DUNGEON_TOWER_RESULT.NotValid && towerResultInfo != null)
		{
			DlgHundredTowerTime dlgHundredTowerTime = UIManager.Instance.OpenDialog<DlgHundredTowerTime>();
			if (dlgHundredTowerTime != null)
			{
				dlgHundredTowerTime.ShowVictory(towerPassResult, selectedTowerMode, dropItems, towerResultInfo);
			}
		}
		ResetTowerRecordInfo();
	}

	public DUNGEON_TOWER_RESULT GetTowerPassResult(UEGSS2CTowerLayerRe cmd)
	{
		serverTopTime = cmd.short_time;
		if (isShowTowerResult && hostRecordTime > 0 && cmd.mode == (byte)selectedTowerMode)
		{
			if (serverTopTime <= 0)
			{
				return DUNGEON_TOWER_RESULT.RefreshServerRecord;
			}
			if (hostRecordTime < serverTopTime)
			{
				return DUNGEON_TOWER_RESULT.RefreshServerRecord;
			}
			if (hostRecordTime == serverTopTime && cmd.short_roleid == UEGlobal.GetHostPlayerID() && (hostPassTime <= 0 || (hostPassTime > 0 && hostRecordTime < hostPassTime)))
			{
				return DUNGEON_TOWER_RESULT.RefreshServerRecord;
			}
			if (hostRecordTime == serverTopTime && cmd.short_roleid != UEGlobal.GetHostPlayerID() && (hostPassTime <= 0 || (hostPassTime > 0 && hostRecordTime < hostPassTime)))
			{
				return DUNGEON_TOWER_RESULT.RefreshSelfRecord;
			}
			if (hostRecordTime > serverTopTime && (hostPassTime <= 0 || (hostPassTime > 0 && hostRecordTime < hostPassTime)))
			{
				return DUNGEON_TOWER_RESULT.RefreshSelfRecord;
			}
			return DUNGEON_TOWER_RESULT.Normal;
		}
		return DUNGEON_TOWER_RESULT.NotValid;
	}

	public void RecordTowerInfo(int layer, DUNGEON_TOWER_MODE mode = DUNGEON_TOWER_MODE.Normal)
	{
		int hundredTowerMaxLayer = GetHundredTowerMaxLayer(mode);
		if (layer >= 0 && layer < hundredTowerMaxLayer && mode > DUNGEON_TOWER_MODE.Invalid && mode < DUNGEON_TOWER_MODE.Count)
		{
			selectTowerlayer = layer;
			selectedTowerMode = mode;
			hostPassTime = GetHostPlayerTowerLayerPassTime(layer, mode);
		}
	}
}
