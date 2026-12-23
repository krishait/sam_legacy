using System;
using System.Collections.Generic;
using System.IO;
using UEEngine;
using UnityEngine;

public class UETaskDef
{
	public enum EFinishState
	{
		FS_NOT_FINISHED = -1,
		FS_FINISH_FAIL = 0,
		FS_FINISH_SUCCESS = 1
	}

	public enum TaskFinishType
	{
		DIRECT = 0,
		CLIENT = 1,
		NPC = 2
	}

	public enum ServerNotification
	{
		TASK_SVR_NOTIFY_ERROR_CODE = 1,
		TASK_SVR_NOTIFY_NEW = 2,
		TASK_SVR_NOTIFY_COMPLETE = 3,
		TASK_SVR_NOTIFY_GIVE_UP = 4,
		TASK_SVR_NOTIFY_SLOT_SET_NUM = 5,
		TASK_SVR_NOTIFY_FINISHED = 6,
		TASK_SVR_NOTIFY_SUB_FINISHED = 7,
		TASK_SVR_NOTIFY_COMPLETE_AWARD = 8,
		TASK_SVR_NOTIFY_REMOVE_FINISH_RECORD = 9,
		TASK_SVR_NOTIFY_FINISH_TIME = 10,
		TASK_SVR_NOTIFY_CLEAR_FIN_REC = 11,
		TASK_SVR_NOTIFY_CAMERA_MOVE = 12,
		TASK_SVR_NOTIFY_PROTECT_OBJ = 13,
		TASK_SVR_NOTIFY_SUMMON_OBJ = 14,
		TASK_SVR_NOTIFY_FOLLOW_TALK = 15,
		TASK_SVR_NOTIFY_SPECIAL_AWARD = 16,
		TASK_SVR_NOTIFY_DEBUG_MESSAGE = 200,
		TASK_SVR_NOTIFY_DEBUG_ACTIVE_LIST = 201
	}

	public enum ClientNotification
	{
		TASK_CLT_NOTIFY_GET_AWARD = 1,
		TASK_CLT_NOTIFY_REFRESH_BOUNTY_TASK = 2,
		TASK_CLT_NOTIFY_WIPEOUT_BOUNTY_TASK = 3,
		TASK_CLT_NOTIFY_MANUALLY_DELV = 4,
		TASK_CLT_NOTIFY_CHECK_FINISH = 5,
		TASK_CLT_NOTIFY_CHECK_GIVEUP = 6,
		TASK_CLT_NOTIFY_REACH_SITE = 7,
		TASK_CLT_NOTIFY_AUTO_DELV = 8,
		TASK_CLT_NOTIFY_REFRESH_STATE = 9,
		TASK_CLT_NOTIFY_DYN_TIMEMARK = 10,
		TASK_CLT_NOTIFY_DYN_DATA = 11,
		TASK_CLT_NOTIFY_SPECIAL_AWARD = 12,
		TASK_CLT_NOTIFY_CHECK_UPDATE_STORAGE = 13,
		TASK_CLT_NOTIFY_CHECK_FAILED = 14,
		TASK_CLT_NOTIFY_DEBUG_ONLY = 200,
		TASK_CLT_NOTIFY_DEBUG_REMOVE_FINISH_TASK = TASK_CLT_NOTIFY_DEBUG_ONLY,
		TASK_CLT_NOTIFY_DEBUG_MANUAL_TRIG = 201,
		TASK_CLT_NOTIFY_DEBUG_FORCE_GIVEUP = 202,
		TASK_CLT_NOTIFY_DEBUG_FORCE_TRIG = 203,
		TASK_CLT_NOTIFY_DEBUG_FORCE_FIN_AWARD = 204,
		TASK_CLT_NOTIFY_DEBUG_REMOVE_ALL_FINISH_TASK = 205,
		TASK_CLT_NOTIFY_DEBUG_GET_ACTIVE_TASK = 206
	}

	public enum TaskErrorCode
	{
		TASK_ERR_NONE = -1,
		TASK_ERR_SUCCESS = 0,
		TASK_ERR_INDETERMINATE = 1,
		TASK_ERR_SAME_TASK = 2,
		TASK_ERR_FULL = 3,
		TASK_ERR_CANT_REDO = 4,
		TASK_ERR_FINISH_COUNT = 5,
		TASK_ERR_WRONG_TIME = 6,
		TASK_ERR_LEVEL = 7,
		TASK_ERR_FIGHT = 8,
		TASK_ERR_TITLE = 9,
		TASK_ERR_VITAL = 10,
		TASK_ERR_BATTLE_SCORE = 11,
		TASK_ERR_REPU = 12,
		TASK_ERR_PREV_TASK = 13,
		TASK_ERR_PROF = 14,
		TASK_ERR_PK_VALUE = 15,
		TASK_ERR_SKILL = 16,
		TASK_ERR_BUFF = 17,
		TASK_ERR_ITEM = 18,
		TASK_ERR_REGION = 19,
		TASK_ERR_ZONE = 20,
		TASK_ERR_ACHIEVEMENT_POINT = 21,
		TASK_ERR_GLOBAL_KEYVAL = 22,
		TASK_ERR_CARD = 23,
		TASK_ERR_LEAGUE_MEMBER = 24,
		TASK_ERR_MONEY = 25,
		TASK_ERR_CASH = 26,
		TASK_ERR_GENDER = 27,
		TASK_ERR_BIND_STATE = 28,
		TASK_ERR_VIP_LEVEL = 29,
		TASK_ERR_MARRY_STATUS = 30,
		TASK_ERR_INTIMACY = 31,
		TASK_ERR_FACTION = 32,
		TASK_ERR_LUA_CALL = 37,
		TASK_ERR_DEAD_UNRECEIVE = 38,
		TASK_ERR_NOT_IN_TIME_LIMIT = 39,
		TASK_ERR_FREQUENCY_TIMEOUT = 40,
		TASK_ERR_MAX_RCV = 41,
		TASK_ERR_NO_TASK_TEMPL = 42,
		TASK_ERR_NOT_CAPTAIN = 43,
		TASK_ERR_IN_INSTANCE = 44,
		TASK_ERR_INSTANCE_NOT_EXIST = 45,
		TASK_ERR_INSTANCE_VITAL = 46,
		TASK_ERR_INSTANCE_COUNT = 47,
		TASK_ERR_ENTER_INSTANCE = 48,
		TASK_ERR_CREATE_INSTANCE = 49,
		TASK_ERR_CREATE_DAY = 50,
		TASK_ERR_ONLYCASH = 51
	}

	public enum TaskType
	{
		TASK_DELETED = -1,
		TASK_KEY = 0,
		TASK_REGION = 1,
		TASK_ACHIEVEMENT = 2,
		TASK_ADVENTURE = 3,
		TASK_BOUNTY = 4,
		TASK_DAILY = 5,
		TASK_ACTIVITY = 6,
		TASK_TREASURE = 7,
		TASK_BRANCH = 8,
		TASK_RANDOM_INST = 9,
		TASK_AWARD = 10,
		TASK_TOTAL_BASIC_TYPES = 11
	}

	public enum ETaskCondition
	{
		enumTCNone = 0,
		enumTCLevel = 1,
		enumTCFight = 2,
		enumTCTilte = 3,
		enumTCVital = 4,
		enumTCBattleScore = 5,
		enumTCRepu = 6,
		enumTCTask = 7,
		enumTCFinishTaskCount = 8,
		enumTCCls = 9,
		enumTCPKValue = 10,
		enumTCSkill = 11,
		enumTCBuff = 12,
		enumTCAchievementPoint = 13,
		enumTCItem = 14,
		enumTCOpenTime = 15,
		enumTCOpenRegion = 16,
		enumTCOpenZone = 17,
		enumTCKeyValue = 18,
		enumTCCard = 19,
		enumTCLeagueMember = 20,
		enumTCMoney = 21,
		enumTCCash = 22,
		enumTCGender = 23,
		enumTCBindState = 24,
		enumTCVIPLevel = 25,
		enumTCMarry = 26,
		enumTCIntimacy = 27,
		enumTCFaction = 28,
		enumTCLua = 29,
		enumTCCreateDays = 30,
		enumTCOnlyCash = 31
	}

	public enum ETaskOperation
	{
		enumTONone = 0,
		enumTOExp = 1,
		enumTOBindMoney = 2,
		enumTOBindCash = 3,
		enumTOItem = 4,
		enumTOPKValue = 5,
		enumTORepu = 6,
		enumTOVital = 7,
		enumTOAchievementPoint = 8,
		enumTOTitle = 9,
		enumTOBuff = 10,
		enumTOSkill = 11,
		enumTOBattleFieldScore = 12,
		enumTODoubleExpTime = 13,
		enumTOMonster = 14,
		enumTOUnitSummon = 15,
		enumTOMineSummon = 16,
		enumTOCameraMove = 17,
		enumTOTrans = 18,
		enumTOTransBack = 19,
		enumTOForceMove = 20,
		enumTOSendMsg = 21,
		enumTONewTask = 22,
		enumTOTerminateTask = 23,
		enumTOIncTaskCount = 24,
		enumTOClearTaskCount = 25,
		enumTOClearTaskRecord = 26,
		enumTOSystemMail = 27,
		enumTOFollowTalk = 28,
		enumTOSetStageVar = 29,
		enmuToHP = 30,
		enumToHPGen = 31,
		enumToDamage = 32,
		enumToPKProtectTime = 33,
		enumToGainExpRate = 34,
		enumToGainMoneyRate = 35,
		enumToQTELevel = 36,
		enumToStartMountSpeed = 37,
		enumToMineSpeed = 38,
		enumToIntimacy = 39,
		enumToHome = 40,
		enumTOTLua = 41,
		enumTOIntegral = 42,
		enumTOUpgradeLv = 43
	}

	public enum EFinishMethod
	{
		enumTMNone = 0,
		enumTMMonster = 1,
		enumTMItem = 2,
		enumTMMine = 3,
		enumTMReachRegion = 4,
		enumTMReachZone = 5,
		enumTMNPCReachSite = 6,
		enumTMWaitTime = 7,
		enumTMTitle = 8,
		enumTMFinishedTask = 9,
		enumTMFinishTask = 10,
		enumTMKillPlayer = 11,
		enumTMBuff = 12,
		enumTMPlayerLevel = 13,
		enumTMWipeOut = 14,
		enumTMConsumeNormalCash = 15,
		enumTMConsumeBindCash = 16,
		enumTMFightValue = 17,
		enumTMMeetPremiseOfTask = 18,
		enumTMUI = 19,
		enumTMStageVar = 20,
		enumTMSummonMonsterPolicy = 21,
		enumTMRename = 22,
		enumTMEquip = 23,
		enumTMLearnSkill = 24,
		enumTransfer = 25,
		enumTMActivateRuneTime = 26,
		enumTMServant = 27,
		enumTMActivateServant = 28,
		enumTMMount = 29,
		enumTMMountLevel = 30,
		enumTMWing = 31,
		enumTMWingLevel = 32,
		enumTMInstanceTime = 33,
		enumTMLoginTime = 34,
		enumTMFriend = 35,
		enumTMEnemy = 36,
		enumTMEnhanceEquip = 37,
		enumTMRefineEquip = 38,
		enumTMLearnSkillTime = 39,
		enumTMServantStarLevelUp = 40,
		enumTMServantLevelUp = 41,
		enumTMAchievementPoint = 42,
		enumTMVIPLevel = 43,
		enumTMMidas = 44,
		enumTMLeague = 45,
		enumTMBindState = 46,
		enumTMLuckDraw = 47,
		enumTMExchange = 48,
		enumTMServantUnlockLucky = 49,
		enumTMEnhanceLevel = 50,
		enumTMGemLevel = 51,
		enumTMIntimacy = 52,
		enumTMMountEquip = 53,
		enumTMMLadderRanking = 54,
		enumTMShareCount = 55,
		enumTMMinEnhanceLevel = 56,
		enumTMGemNum = 57,
		enumTMAccCharge = 58,
		enumTMSingleCharge = 59,
		enumTMConsumeVital = 60,
		enumTMSendFlowers = 61,
		enumTMInlayEquipSoul = 62,
		enumTMUnlockHorcrux = 63,
		enumTMAwakeLucky = 64
	}

	public enum ClearType
	{
		enumCTNone = 0,
		enumCTCountWeekly = 1,
		enumCTCountDaily = 2,
		enumCTRecodeWeekly = 3,
		enumCTRecodeDaily = 4
	}

	public enum ETaskTmType
	{
		enumTaskTimeDate = 0,
		enumTaskTimeMonth = 1,
		enumTaskTimeWeek = 2,
		enumTaskTimeDay = 3
	}

	public enum ReginShowMode
	{
		enumShowInRegin = 0,
		enumShowInOther = 1
	}

	public enum RegionMode
	{
		enumDoNotIgnore = 0,
		enumIgnore = 1
	}

	public enum CreateTMType
	{
		enumCreateRole = 0,
		enumOpenServer = 1,
		enumMergeServer = 2,
		enumReturn = 3
	}

	public enum TaskQuality
	{
		D = 1,
		C = 2,
		B = 3,
		A = 4,
		S = 5
	}

	public class TaskItemAward
	{
		public uint itemId;

		public uint count;
	}

	public class UETask
	{
		public enum ETaskTriggerTiming
		{
			enumTTTNone = 0,
			enumTTTSlowAuto = 1,
			enumTTTFastAuto = 2
		}

		public struct TaskTm
		{
			public int year;

			public int month;

			public int day;

			public int hour;

			public int min;

			public int wday;

			public void ReadData(BinaryReader br)
			{
				year = br.ReadInt32();
				month = br.ReadInt32();
				day = br.ReadInt32();
				hour = br.ReadInt32();
				min = br.ReadInt32();
				wday = br.ReadInt32();
			}

			public bool After(DateTime time)
			{
				if (year < time.Year)
				{
					return false;
				}
				if (year > time.Year)
				{
					return true;
				}
				if (month < time.Month)
				{
					return false;
				}
				if (month > time.Month)
				{
					return true;
				}
				if (day < time.Day)
				{
					return false;
				}
				if (day > time.Day)
				{
					return true;
				}
				if (hour < time.Hour)
				{
					return false;
				}
				return hour > time.Hour || min > time.Minute;
			}

			public bool Before(DateTime time)
			{
				if (year > time.Year)
				{
					return false;
				}
				if (year < time.Year)
				{
					return true;
				}
				if (month > time.Month)
				{
					return false;
				}
				if (month < time.Month)
				{
					return true;
				}
				if (day > time.Day)
				{
					return false;
				}
				if (day < time.Day)
				{
					return true;
				}
				if (hour > time.Hour)
				{
					return false;
				}
				return hour < time.Hour || min <= time.Minute;
			}

			public bool AfterPerDay(DateTime time)
			{
				if (hour < time.Hour)
				{
					return false;
				}
				return hour > time.Hour || min > time.Minute;
			}

			public bool BeforePerDay(DateTime time)
			{
				if (hour > time.Hour)
				{
					return false;
				}
				return hour < time.Hour || min <= time.Minute;
			}

			public bool AfterPerMonth(DateTime time, bool isLastDay)
			{
				if (day < time.Day)
				{
					return false;
				}
				if (!isLastDay && day > time.Day)
				{
					return true;
				}
				if (hour < time.Hour)
				{
					return false;
				}
				return hour > time.Hour || min > time.Minute;
			}

			public bool BeforePerMonth(DateTime time, bool isLastDay)
			{
				if (day < time.Day)
				{
					return true;
				}
				if (!isLastDay && day > time.Day)
				{
					return false;
				}
				if (hour > time.Hour)
				{
					return false;
				}
				return hour < time.Hour || min <= time.Minute;
			}

			public bool AfterPerWeek(DateTime time)
			{
				int num = task_week_map[(int)time.DayOfWeek];
				if (wday < num)
				{
					return false;
				}
				if (wday > num)
				{
					return true;
				}
				if (hour < time.Hour)
				{
					return false;
				}
				return hour > time.Hour || min > time.Minute;
			}

			public bool BeforePerWeek(DateTime time)
			{
				int num = task_week_map[(int)time.DayOfWeek];
				if (wday > num)
				{
					return false;
				}
				if (wday < num)
				{
					return true;
				}
				if (hour > time.Hour)
				{
					return false;
				}
				return hour < time.Hour || min <= time.Minute;
			}
		}

		public struct ZoneVert
		{
			public Vector3 pos;

			public void ReadData(BinaryReader br)
			{
				pos.x = br.ReadSingle();
				pos.y = br.ReadSingle();
				pos.z = br.ReadSingle();
			}
		}

		public struct PremRepuInfo
		{
			public int type;

			public int incType;

			public uint id;

			public uint min;

			public uint max;

			public void ReadData(BinaryReader br)
			{
				type = br.ReadInt32();
				incType = br.ReadInt32();
				id = br.ReadUInt32();
				min = br.ReadUInt32();
				max = br.ReadUInt32();
			}
		}

		public struct TaskProcessInfo
		{
			public uint taskId;

			public sbyte state;

			public void ReadData(BinaryReader br)
			{
				taskId = br.ReadUInt32();
				state = br.ReadSByte();
			}
		}

		public struct FinishTaskCountInfo
		{
			public uint taskId;

			public uint count;

			public void ReadData(BinaryReader br)
			{
				taskId = br.ReadUInt32();
				count = br.ReadUInt32();
			}
		}

		public struct PremSkillInfo
		{
			public uint skillId;

			public uint skillLv;

			public void ReadData(BinaryReader br)
			{
				skillId = br.ReadUInt32();
				skillLv = br.ReadUInt32();
			}
		}

		public struct PremBuffInfo
		{
			public uint buffId;

			public uint minBuffStack;

			public bool premExistMeet;

			public bool taken;

			public void ReadData(BinaryReader br)
			{
				buffId = br.ReadUInt32();
				minBuffStack = br.ReadUInt32();
				premExistMeet = br.ReadByte() != 0;
				taken = br.ReadByte() != 0;
			}
		}

		public struct PremItemInfo
		{
			public uint itemTemplID;

			public uint itemNum;

			public bool checkEquipment;

			public bool deposit;

			public void ReadData(BinaryReader br)
			{
				itemTemplID = br.ReadUInt32();
				itemNum = br.ReadUInt32();
				checkEquipment = br.ReadByte() != 0;
				deposit = br.ReadByte() != 0;
			}
		}

		public struct TaskOpenTime
		{
			public ETaskTmType type;

			public TaskTm start;

			public TaskTm end;

			public void ReadData(BinaryReader br)
			{
				type = (ETaskTmType)br.ReadInt32();
				start = default(TaskTm);
				start.ReadData(br);
				end = default(TaskTm);
				end.ReadData(br);
			}
		}

		public class TaskCond
		{
			public class LVParam
			{
				public uint premLvMin;

				public uint premLvMax;

				public void ReadData(BinaryReader br)
				{
					premLvMin = br.ReadUInt32();
					premLvMax = br.ReadUInt32();
				}
			}

			public class FightParam
			{
				public uint premFightMin;

				public uint premFightMax;

				public void ReadData(BinaryReader br)
				{
					premFightMin = br.ReadUInt32();
					premFightMax = br.ReadUInt32();
				}
			}

			public class TitleParam
			{
				public bool premTitleCond;

				public uint premTitleNum;

				public uint[] premTitles;

				public void ReadData(BinaryReader br)
				{
					premTitleCond = br.ReadByte() != 0;
					premTitleNum = br.ReadUInt32();
					premTitles = new uint[premTitleNum];
					for (int i = 0; i < premTitleNum; i++)
					{
						premTitles[i] = br.ReadUInt32();
					}
				}
			}

			public class VitalParam
			{
				public bool premVitalDeposit;

				public uint premVital;

				public void ReadData(BinaryReader br)
				{
					premVitalDeposit = br.ReadByte() != 0;
					premVital = br.ReadUInt32();
				}
			}

			public class BattleScoreParam
			{
				public uint premBattleScoreMin;

				public uint premBattleScoreMax;

				public bool premBattleScoreDeposite;

				public void ReadData(BinaryReader br)
				{
					premBattleScoreMin = br.ReadUInt32();
					premBattleScoreMax = br.ReadUInt32();
					premBattleScoreDeposite = br.ReadByte() != 0;
				}
			}

			public class RepuParam
			{
				public bool premRepuCond;

				public bool premRepuDeposit;

				public uint premRepuNum;

				public PremRepuInfo[] premRepus;

				public void ReadData(BinaryReader br)
				{
					premRepuCond = br.ReadByte() != 0;
					premRepuDeposit = br.ReadByte() != 0;
					premRepuNum = br.ReadUInt32();
					premRepus = new PremRepuInfo[premRepuNum];
					for (int i = 0; i < premRepuNum; i++)
					{
						premRepus[i] = default(PremRepuInfo);
						premRepus[i].ReadData(br);
					}
				}
			}

			public class TaskParam
			{
				public bool premTaskCond;

				public uint premTaskNum;

				public TaskProcessInfo[] premTasks = new TaskProcessInfo[16];

				public void ReadData(BinaryReader br)
				{
					premTaskCond = br.ReadByte() != 0;
					premTaskNum = br.ReadUInt32();
					for (int i = 0; i < premTaskNum; i++)
					{
						premTasks[i] = default(TaskProcessInfo);
						premTasks[i].ReadData(br);
					}
				}
			}

			public class FinishTaskParam
			{
				public bool premFinishTaskCond;

				public uint premFinishTaskNum;

				public FinishTaskCountInfo[] premFinishTasks;

				public void ReadData(BinaryReader br)
				{
					premFinishTaskCond = br.ReadByte() != 0;
					premFinishTaskNum = br.ReadUInt32();
					premFinishTasks = new FinishTaskCountInfo[premFinishTaskNum];
					for (int i = 0; i < premFinishTaskNum; i++)
					{
						premFinishTasks[i] = default(FinishTaskCountInfo);
						premFinishTasks[i].ReadData(br);
					}
				}
			}

			public class ClsParam
			{
				public uint premProfNum;

				public uint[] premProf = new uint[7];

				public void ReadData(BinaryReader br)
				{
					premProfNum = br.ReadUInt32();
					for (int i = 0; i < premProfNum; i++)
					{
						premProf[i] = br.ReadUInt32();
					}
				}
			}

			public class PKValueParam
			{
				public uint premPKValueMin;

				public uint premPKValueMax;

				public void ReadData(BinaryReader br)
				{
					premPKValueMin = br.ReadUInt32();
					premPKValueMax = br.ReadUInt32();
				}
			}

			public class SkillParam
			{
				public bool premSkillCond;

				public uint premSkillNum;

				public PremSkillInfo[] premSkills;

				public void ReadData(BinaryReader br)
				{
					premSkillCond = br.ReadByte() != 0;
					premSkillNum = br.ReadUInt32();
					premSkills = new PremSkillInfo[premSkillNum];
					for (int i = 0; i < premSkillNum; i++)
					{
						premSkills[i] = default(PremSkillInfo);
						premSkills[i].ReadData(br);
					}
				}
			}

			public class BuffParam
			{
				public bool premBuffCond;

				public uint premBuffNum;

				public PremBuffInfo[] premBuffs;

				public void ReadData(BinaryReader br)
				{
					premBuffCond = br.ReadByte() != 0;
					premBuffNum = br.ReadUInt32();
					premBuffs = new PremBuffInfo[premBuffNum];
					for (int i = 0; i < premBuffNum; i++)
					{
						premBuffs[i] = default(PremBuffInfo);
						premBuffs[i].ReadData(br);
					}
				}
			}

			public class AchievementParam
			{
				public uint achievementPoint;

				public void ReadData(BinaryReader br)
				{
					achievementPoint = br.ReadUInt32();
				}
			}

			public class ItemParam
			{
				public bool premItemCond;

				public uint premItemNum;

				public PremItemInfo[] premItems;

				public void ReadData(BinaryReader br)
				{
					premItemCond = br.ReadByte() != 0;
					premItemNum = br.ReadUInt32();
					premItems = new PremItemInfo[premItemNum];
					for (int i = 0; i < premItemNum; i++)
					{
						premItems[i] = default(PremItemInfo);
						premItems[i].ReadData(br);
					}
				}
			}

			public class OpenTimeParam
			{
				public uint premOpenTimeNum;

				public TaskOpenTime[] premOpenTime;

				public void ReadData(BinaryReader br)
				{
					premOpenTimeNum = br.ReadUInt32();
					premOpenTime = new TaskOpenTime[premOpenTimeNum];
					for (int i = 0; i < premOpenTimeNum; i++)
					{
						premOpenTime[i] = default(TaskOpenTime);
						premOpenTime[i].ReadData(br);
					}
				}

				public bool IsInOpenTime(ref int leftTime)
				{
					UEGame game = UEGlobal.GetGame();
					if (game == null)
					{
						return false;
					}
					if (premOpenTimeNum != 0)
					{
						DateTime servLocalTime = game.GetServLocalTime();
						bool isLastDay = servLocalTime.AddDays(1.0).Month != servLocalTime.Month;
						for (int i = 0; i < premOpenTimeNum; i++)
						{
							bool flag = false;
							TaskOpenTime taskOpenTime = premOpenTime[i];
							switch (taskOpenTime.type)
							{
							case ETaskTmType.enumTaskTimeDate:
								flag = taskOpenTime.start.Before(servLocalTime) && taskOpenTime.end.After(servLocalTime);
								if (flag)
								{
									leftTime = (int)new TimeSpan(new DateTime(taskOpenTime.end.year, taskOpenTime.end.month, taskOpenTime.end.day, taskOpenTime.end.hour, taskOpenTime.end.min, 0).Ticks - servLocalTime.Ticks).TotalSeconds;
								}
								break;
							case ETaskTmType.enumTaskTimeDay:
								if (taskOpenTime.end.hour >= taskOpenTime.start.hour)
								{
									flag = taskOpenTime.start.BeforePerDay(servLocalTime) && taskOpenTime.end.AfterPerDay(servLocalTime);
									if (flag)
									{
										leftTime = (taskOpenTime.end.hour - servLocalTime.Hour) * 3600 + (taskOpenTime.end.min - servLocalTime.Minute) * 60 - servLocalTime.Second;
									}
									break;
								}
								flag = taskOpenTime.start.BeforePerDay(servLocalTime) || taskOpenTime.end.AfterPerDay(servLocalTime);
								if (flag)
								{
									if (taskOpenTime.end.AfterPerDay(servLocalTime))
									{
										leftTime = (taskOpenTime.end.hour - servLocalTime.Hour) * 3600 + (taskOpenTime.end.min - servLocalTime.Minute) * 60 - servLocalTime.Second;
									}
									else
									{
										leftTime = (23 - servLocalTime.Hour) * 3600 + (60 - servLocalTime.Minute) * 60 - servLocalTime.Second + taskOpenTime.end.hour * 3600 + taskOpenTime.end.min * 60;
									}
								}
								break;
							case ETaskTmType.enumTaskTimeMonth:
								flag = taskOpenTime.start.BeforePerMonth(servLocalTime, isLastDay) && taskOpenTime.end.AfterPerMonth(servLocalTime, isLastDay);
								if (flag)
								{
									int num = DateTime.DaysInMonth(servLocalTime.Year, servLocalTime.Month);
									if (num > taskOpenTime.end.day)
									{
										num = taskOpenTime.end.day;
									}
									leftTime = (num - servLocalTime.Day) * 3600 * 24 + (taskOpenTime.end.hour - servLocalTime.Hour) * 3600 + (taskOpenTime.end.min + 1 - servLocalTime.Minute) * 60 - servLocalTime.Second;
								}
								break;
							case ETaskTmType.enumTaskTimeWeek:
								flag = taskOpenTime.start.BeforePerWeek(servLocalTime) && taskOpenTime.end.AfterPerWeek(servLocalTime);
								if (flag)
								{
									leftTime = (taskOpenTime.end.wday - task_week_map[(int)servLocalTime.DayOfWeek]) * 3600 * 24 + (taskOpenTime.end.hour - servLocalTime.Hour) * 3600 + (taskOpenTime.end.min + 1 - servLocalTime.Minute) * 60 - servLocalTime.Second;
								}
								break;
							}
							if (flag)
							{
								return true;
							}
						}
					}
					return false;
				}

				public bool GetNextOpenTime(out DateTime nextOpenTime)
				{
					nextOpenTime = default(DateTime);
					UEGame game = UEGlobal.GetGame();
					if (game == null)
					{
						return false;
					}
					bool result = false;
					DateTime servLocalTime = game.GetServLocalTime();
					bool flag = false;
					bool isLastDay = servLocalTime.AddDays(1.0).Month != servLocalTime.Month;
					for (int i = 0; i < premOpenTimeNum; i++)
					{
						TaskOpenTime taskOpenTime = premOpenTime[i];
						DateTime dateTime = default(DateTime);
						switch (taskOpenTime.type)
						{
						case ETaskTmType.enumTaskTimeDate:
							dateTime = new DateTime(taskOpenTime.start.year, taskOpenTime.start.month, taskOpenTime.start.day, taskOpenTime.start.hour, taskOpenTime.start.min, 0);
							if (taskOpenTime.start.Before(servLocalTime))
							{
								dateTime = dateTime.AddDays(1.0);
								result = true;
							}
							break;
						case ETaskTmType.enumTaskTimeDay:
							dateTime = new DateTime(servLocalTime.Year, servLocalTime.Month, servLocalTime.Day, taskOpenTime.start.hour, taskOpenTime.start.min, 0);
							if (taskOpenTime.start.BeforePerDay(servLocalTime))
							{
								dateTime = dateTime.AddDays(1.0);
							}
							result = true;
							break;
						case ETaskTmType.enumTaskTimeMonth:
							dateTime = new DateTime(servLocalTime.Year, taskOpenTime.start.month, taskOpenTime.start.day, taskOpenTime.start.hour, taskOpenTime.start.min, 0);
							if (taskOpenTime.start.BeforePerMonth(servLocalTime, isLastDay))
							{
								dateTime = dateTime.AddMonths(1);
							}
							result = true;
							break;
						case ETaskTmType.enumTaskTimeWeek:
						{
							dateTime = new DateTime(servLocalTime.Year, servLocalTime.Month, servLocalTime.Day, taskOpenTime.start.hour, taskOpenTime.start.min, 0);
							int num = task_week_map[(int)servLocalTime.DayOfWeek];
							int num2 = taskOpenTime.start.wday - num;
							if (taskOpenTime.start.BeforePerWeek(servLocalTime))
							{
								num2 += 7;
							}
							dateTime = dateTime.AddDays(num2);
							result = true;
							break;
						}
						}
						if (!flag || nextOpenTime > dateTime)
						{
							nextOpenTime = dateTime;
							flag = true;
						}
					}
					return result;
				}
			}

			public class WorldParam
			{
				public uint regionNum;

				public uint[] regionIDS;

				public void ReadData(BinaryReader br)
				{
					regionNum = br.ReadUInt32();
					regionIDS = new uint[regionNum];
					for (int i = 0; i < regionNum; i++)
					{
						regionIDS[i] = br.ReadUInt32();
					}
				}
			}

			public class ZoneParam
			{
				public MapZone zone;

				public void ReadData(BinaryReader br)
				{
					zone = new MapZone();
					zone.ReadData(br);
				}
			}

			public class SceneParam
			{
				public int opType;

				public int varType;

				public int key;

				public int num;

				public void ReadData(BinaryReader br)
				{
					opType = br.ReadInt32();
					varType = br.ReadInt32();
					key = br.ReadInt32();
					num = br.ReadInt32();
				}
			}

			public class CardParam
			{
				public uint cardID;

				public void ReadData(BinaryReader br)
				{
					cardID = br.ReadUInt32();
				}
			}

			public class LeagueMemberParam
			{
				public bool isLeagueMember;

				public int leagueCaste;

				public bool checkLeagueOwnMap;

				public void ReadData(BinaryReader br)
				{
					isLeagueMember = br.ReadByte() != 0;
					leagueCaste = br.ReadInt32();
					checkLeagueOwnMap = br.ReadByte() != 0;
				}
			}

			public class MoneyParam
			{
				public int money;

				public void ReadData(BinaryReader br)
				{
					money = br.ReadInt32();
				}
			}

			public class CashParam
			{
				public int cash;

				public void ReadData(BinaryReader br)
				{
					cash = br.ReadInt32();
				}
			}

			public class GenderParam
			{
				public byte gender;

				public void ReadData(BinaryReader br)
				{
					gender = br.ReadByte();
				}
			}

			public class BindParam
			{
				public byte bindState;

				public void ReadData(BinaryReader br)
				{
					bindState = br.ReadByte();
				}
			}

			public class VipParam
			{
				public uint vipLevel;

				public void ReadData(BinaryReader br)
				{
					vipLevel = br.ReadUInt32();
				}
			}

			public class MarryParam
			{
				public int marryStatus;

				public void ReadData(BinaryReader br)
				{
					marryStatus = br.ReadInt32();
				}
			}

			public class IntimacyParam
			{
				public int intimacyMin;

				public int intimacyMax;

				public void ReadData(BinaryReader br)
				{
					intimacyMin = br.ReadInt32();
					intimacyMax = br.ReadInt32();
				}
			}

			public class FactionParam
			{
				public int faction;

				public void ReadData(BinaryReader br)
				{
					faction = br.ReadInt32();
				}
			}

			public class CreateTimeParam
			{
				public CreateTMType CreateType;

				public int CreateDay;

				public int EndDay;

				public void ReadData(BinaryReader br)
				{
					CreateType = (CreateTMType)br.ReadInt32();
					CreateDay = br.ReadInt32();
					EndDay = br.ReadInt32();
				}
			}

			public class CashNumParam
			{
				public int originalCash;

				public int currentCash;

				public void ReadData(BinaryReader br)
				{
					originalCash = br.ReadInt32();
					currentCash = br.ReadInt32();
				}
			}

			public ETaskCondition deliverCondType;

			public LVParam lvParam;

			public FightParam fightParam;

			public TitleParam titleParam;

			public VitalParam vitalParam;

			public BattleScoreParam battleScoreParam;

			public RepuParam repuParam;

			public TaskParam taskParam;

			public FinishTaskParam finishTaskParam;

			public ClsParam clsParam;

			public PKValueParam pkValueParam;

			public SkillParam skillParam;

			public BuffParam buffParam;

			public AchievementParam achievementParam;

			public ItemParam itemParam;

			public OpenTimeParam openTimeParam;

			public WorldParam worldParam;

			public ZoneParam zoneParam;

			public SceneParam sceneParam;

			public CardParam cardParam;

			public LeagueMemberParam leagueMemberParam;

			public MoneyParam moneyParam;

			public CashParam cashParam;

			public GenderParam genderParam;

			public BindParam bindParam;

			public VipParam vipParam;

			public MarryParam marryParam;

			public IntimacyParam intimacyParam;

			public FactionParam factionParam;

			public CreateTimeParam createTimeParam;

			public CashNumParam cashNumParam;

			public void ReadData(BinaryReader br)
			{
				deliverCondType = (ETaskCondition)br.ReadInt32();
				switch (deliverCondType)
				{
				case ETaskCondition.enumTCLevel:
					lvParam = new LVParam();
					lvParam.ReadData(br);
					break;
				case ETaskCondition.enumTCFight:
					fightParam = new FightParam();
					fightParam.ReadData(br);
					break;
				case ETaskCondition.enumTCTilte:
					titleParam = new TitleParam();
					titleParam.ReadData(br);
					break;
				case ETaskCondition.enumTCVital:
					vitalParam = new VitalParam();
					vitalParam.ReadData(br);
					break;
				case ETaskCondition.enumTCBattleScore:
					battleScoreParam = new BattleScoreParam();
					battleScoreParam.ReadData(br);
					break;
				case ETaskCondition.enumTCRepu:
					repuParam = new RepuParam();
					repuParam.ReadData(br);
					break;
				case ETaskCondition.enumTCTask:
					taskParam = new TaskParam();
					taskParam.ReadData(br);
					break;
				case ETaskCondition.enumTCFinishTaskCount:
					finishTaskParam = new FinishTaskParam();
					finishTaskParam.ReadData(br);
					break;
				case ETaskCondition.enumTCCls:
					clsParam = new ClsParam();
					clsParam.ReadData(br);
					break;
				case ETaskCondition.enumTCPKValue:
					pkValueParam = new PKValueParam();
					pkValueParam.ReadData(br);
					break;
				case ETaskCondition.enumTCSkill:
					skillParam = new SkillParam();
					skillParam.ReadData(br);
					break;
				case ETaskCondition.enumTCBuff:
					buffParam = new BuffParam();
					buffParam.ReadData(br);
					break;
				case ETaskCondition.enumTCAchievementPoint:
					achievementParam = new AchievementParam();
					achievementParam.ReadData(br);
					break;
				case ETaskCondition.enumTCItem:
					itemParam = new ItemParam();
					itemParam.ReadData(br);
					break;
				case ETaskCondition.enumTCOpenTime:
					openTimeParam = new OpenTimeParam();
					openTimeParam.ReadData(br);
					break;
				case ETaskCondition.enumTCOpenRegion:
					worldParam = new WorldParam();
					worldParam.ReadData(br);
					break;
				case ETaskCondition.enumTCOpenZone:
					zoneParam = new ZoneParam();
					zoneParam.ReadData(br);
					break;
				case ETaskCondition.enumTCKeyValue:
					sceneParam = new SceneParam();
					sceneParam.ReadData(br);
					break;
				case ETaskCondition.enumTCCard:
					cardParam = new CardParam();
					cardParam.ReadData(br);
					break;
				case ETaskCondition.enumTCLeagueMember:
					leagueMemberParam = new LeagueMemberParam();
					leagueMemberParam.ReadData(br);
					break;
				case ETaskCondition.enumTCMoney:
					moneyParam = new MoneyParam();
					moneyParam.ReadData(br);
					break;
				case ETaskCondition.enumTCCash:
					cashParam = new CashParam();
					cashParam.ReadData(br);
					break;
				case ETaskCondition.enumTCGender:
					genderParam = new GenderParam();
					genderParam.ReadData(br);
					break;
				case ETaskCondition.enumTCBindState:
					bindParam = new BindParam();
					bindParam.ReadData(br);
					break;
				case ETaskCondition.enumTCVIPLevel:
					vipParam = new VipParam();
					vipParam.ReadData(br);
					break;
				case ETaskCondition.enumTCMarry:
					marryParam = new MarryParam();
					marryParam.ReadData(br);
					break;
				case ETaskCondition.enumTCIntimacy:
					intimacyParam = new IntimacyParam();
					intimacyParam.ReadData(br);
					break;
				case ETaskCondition.enumTCFaction:
					factionParam = new FactionParam();
					factionParam.ReadData(br);
					break;
				case ETaskCondition.enumTCCreateDays:
					createTimeParam = new CreateTimeParam();
					createTimeParam.ReadData(br);
					break;
				case ETaskCondition.enumTCOnlyCash:
					cashNumParam = new CashNumParam();
					cashNumParam.ReadData(br);
					break;
				case ETaskCondition.enumTCLua:
					break;
				}
			}
		}

		public struct MonCtrlInfo
		{
			public uint monCtrlID;

			public float getProb;

			public bool openClose;

			public void ReadData(BinaryReader br)
			{
				monCtrlID = br.ReadUInt32();
				getProb = br.ReadSingle();
				openClose = br.ReadByte() != 0;
			}
		}

		public struct MapPos
		{
			public int mapID;

			public ZoneVert pos;

			public bool isValidMap;

			public bool isSkipPathFind;

			public void ReadData(BinaryReader br)
			{
				mapID = br.ReadInt32();
				pos = default(ZoneVert);
				pos.ReadData(br);
				if (mapID > 0)
				{
					isValidMap = true;
				}
				else
				{
					isValidMap = false;
				}
				if (mapID == -1)
				{
					isSkipPathFind = true;
				}
				else
				{
					isSkipPathFind = false;
				}
			}
		}

		public class MapZone
		{
			public int mapID;

			public ZoneVert pos;

			public float radius;

			public bool isValidMap;

			public void ReadData(BinaryReader br)
			{
				mapID = br.ReadInt32();
				pos = default(ZoneVert);
				pos.ReadData(br);
				radius = br.ReadSingle();
				if (mapID > 0)
				{
					isValidMap = true;
				}
				else
				{
					isValidMap = false;
				}
			}
		}

		public struct TaskUnitSummonInfo
		{
			public uint unitSummonPackID;

			public float range;

			public uint relatedTaskID;

			public MapPos pos;

			public void ReadData(BinaryReader br)
			{
				unitSummonPackID = br.ReadUInt32();
				range = br.ReadSingle();
				relatedTaskID = br.ReadUInt32();
				pos = default(MapPos);
				pos.ReadData(br);
			}
		}

		public struct TargetUnitProtectInfo
		{
			public bool summonNew;

			public MapPos summonPos;

			public float summonRange;

			public uint unitTemplID;

			public uint regionID;

			public void ReadData(BinaryReader br)
			{
				summonNew = br.ReadByte() != 0;
				summonPos = default(MapPos);
				summonPos.ReadData(br);
				summonRange = br.ReadSingle();
				unitTemplID = br.ReadUInt32();
				regionID = br.ReadUInt32();
			}
		}

		public class TaskTarget
		{
			public class TargetMonParam
			{
				public uint[] targetMonTIDs;

				public uint targetMonNum;

				public uint targetMonMax;

				public uint lvlCheckMode;

				public bool shareKill;

				public bool IsTaskMonster(uint monTID)
				{
					if (targetMonTIDs == null)
					{
						return false;
					}
					for (int i = 0; i < targetMonTIDs.Length; i++)
					{
						if (targetMonTIDs[i] == monTID)
						{
							return true;
						}
					}
					return false;
				}

				public void ReadData(BinaryReader br)
				{
					int num = br.ReadInt32();
					targetMonTIDs = new uint[num];
					for (int i = 0; i < targetMonTIDs.Length; i++)
					{
						targetMonTIDs[i] = br.ReadUInt32();
					}
					targetMonNum = br.ReadUInt32();
					targetMonMax = br.ReadUInt32();
					lvlCheckMode = br.ReadUInt32();
					shareKill = br.ReadByte() != 0;
				}
			}

			public class TargetItemParam
			{
				public uint targetItemTID;

				public uint targetItemNum;

				public uint targetItemMax;

				public void ReadData(BinaryReader br)
				{
					targetItemTID = br.ReadUInt32();
					targetItemNum = br.ReadUInt32();
					targetItemMax = br.ReadUInt32();
				}
			}

			public class TargetMineParam
			{
				public uint targetMineTID;

				public uint targetMineNum;

				public uint targetMineMax;

				public bool shareKill;

				public void ReadData(BinaryReader br)
				{
					targetMineTID = br.ReadUInt32();
					targetMineNum = br.ReadUInt32();
					targetMineMax = br.ReadUInt32();
					shareKill = br.ReadByte() != 0;
				}
			}

			public class ReachSiteParam
			{
				public uint reachRegionID;

				public void ReadData(BinaryReader br)
				{
					reachRegionID = br.ReadUInt32();
				}
			}

			public class ReachZoneParam
			{
				public MapZone zone;

				public void ReadData(BinaryReader br)
				{
					zone = new MapZone();
					zone.ReadData(br);
				}
			}

			public class UnitProtectParam
			{
				public TargetUnitProtectInfo unitProtect;

				public float unitProtectWarningDist;

				public float unitProtectFailDist;

				public void ReadData(BinaryReader br)
				{
					unitProtect = default(TargetUnitProtectInfo);
					unitProtect.ReadData(br);
					unitProtectWarningDist = br.ReadSingle();
					unitProtectFailDist = br.ReadSingle();
				}
			}

			public class WaitParam
			{
				public uint waitTime;

				public void ReadData(BinaryReader br)
				{
					waitTime = br.ReadUInt32();
				}
			}

			public class TitleParam
			{
				public uint titleID;

				public void ReadData(BinaryReader br)
				{
					titleID = br.ReadUInt32();
				}
			}

			public class FinishedTaskParam
			{
				public uint finishedTaskID;

				public uint finishedTaskTimes;

				public void ReadData(BinaryReader br)
				{
					finishedTaskID = br.ReadUInt32();
					finishedTaskTimes = br.ReadUInt32();
				}
			}

			public class FinishTaskParam
			{
				public uint finishTaskID;

				public uint finishTaskTimes;

				public uint finishTaskMaxTimes;

				public void ReadData(BinaryReader br)
				{
					finishTaskID = br.ReadUInt32();
					finishTaskTimes = br.ReadUInt32();
					finishTaskMaxTimes = br.ReadUInt32();
				}
			}

			public class KillPlayerParam
			{
				public uint killPlayerRegionID;

				public uint killPlayerTimes;

				public uint killPlayerType;

				public void ReadData(BinaryReader br)
				{
					killPlayerRegionID = br.ReadUInt32();
					killPlayerTimes = br.ReadUInt32();
					killPlayerType = br.ReadUInt32();
				}
			}

			public class BuffParam
			{
				public uint buffID;

				public uint minBuffStack;

				public void ReadData(BinaryReader br)
				{
					buffID = br.ReadUInt32();
					minBuffStack = br.ReadUInt32();
				}
			}

			public class PlayerLevelParam
			{
				public uint playerLevel;

				public void ReadData(BinaryReader br)
				{
					playerLevel = br.ReadUInt32();
				}
			}

			public class WipeOutParam
			{
				public uint wipeOutNum;

				public void ReadData(BinaryReader br)
				{
					wipeOutNum = br.ReadUInt32();
				}
			}

			public class ConsumeNormalCashParam
			{
				public uint consumeNormalCash;

				public void ReadData(BinaryReader br)
				{
					consumeNormalCash = br.ReadUInt32();
				}
			}

			public class ConsumeBindCashParam
			{
				public uint consumeBindCash;

				public void ReadData(BinaryReader br)
				{
					consumeBindCash = br.ReadUInt32();
				}
			}

			public class TargetFightParam
			{
				public uint targetFightValue;

				public void ReadData(BinaryReader br)
				{
					targetFightValue = br.ReadUInt32();
				}
			}

			public class TargetPremNeedMeetParam
			{
				public uint targetPremNeedMeet;

				public void ReadData(BinaryReader br)
				{
					targetPremNeedMeet = br.ReadUInt32();
				}
			}

			public class TargetUIParam
			{
				public uint targetUIID;

				public void ReadData(BinaryReader br)
				{
					targetUIID = br.ReadUInt32();
				}
			}

			public class SceneParam
			{
				public int opType;

				public int varType;

				public int key;

				public int num;

				public void ReadData(BinaryReader br)
				{
					opType = br.ReadInt32();
					varType = br.ReadInt32();
					key = br.ReadInt32();
					num = br.ReadInt32();
				}
			}

			public class EquipmentParam
			{
				public uint equipmentID;

				public void ReadData(BinaryReader br)
				{
					equipmentID = br.ReadUInt32();
				}
			}

			public class LearnSkillParam
			{
				public uint skillID;

				public uint skillLV;

				public void ReadData(BinaryReader br)
				{
					skillID = br.ReadUInt32();
					skillLV = br.ReadUInt32();
				}
			}

			public class ActivateRuneParam
			{
				public uint activateRuneTimes;

				public void ReadData(BinaryReader br)
				{
					activateRuneTimes = br.ReadUInt32();
				}
			}

			public class ServantParam
			{
				public uint servantLV;

				public uint servantStar;

				public uint servantNum;

				public void ReadData(BinaryReader br)
				{
					servantLV = br.ReadUInt32();
					servantStar = br.ReadUInt32();
					servantNum = br.ReadUInt32();
				}
			}

			public class ActivateServantParam
			{
				public uint activateServantNum;

				public void ReadData(BinaryReader br)
				{
					activateServantNum = br.ReadUInt32();
				}
			}

			public class MountParam
			{
				public uint mountNum;

				public void ReadData(BinaryReader br)
				{
					mountNum = br.ReadUInt32();
				}
			}

			public class MountLVParam
			{
				public uint mountLV;

				public void ReadData(BinaryReader br)
				{
					mountLV = br.ReadUInt32();
				}
			}

			public class WingParam
			{
				public uint wingNum;

				public void ReadData(BinaryReader br)
				{
					wingNum = br.ReadUInt32();
				}
			}

			public class WingLVParam
			{
				public uint wingLV;

				public void ReadData(BinaryReader br)
				{
					wingLV = br.ReadUInt32();
				}
			}

			public class InstanceFinishParam
			{
				public bool wipeout;

				public int random;

				public uint instanceIDNum;

				public uint[] instanceIDs;

				public uint instanceStar;

				public uint instanceTimes;

				public uint instanceMaxTimes;

				public void ReadData(BinaryReader br)
				{
					wipeout = br.ReadByte() != 0;
					random = br.ReadInt32();
					instanceIDNum = br.ReadUInt32();
					instanceIDs = new uint[instanceIDNum];
					for (int i = 0; i < instanceIDNum; i++)
					{
						instanceIDs[i] = br.ReadUInt32();
					}
					instanceStar = br.ReadUInt32();
					instanceTimes = br.ReadUInt32();
					instanceMaxTimes = br.ReadUInt32();
				}
			}

			public class LoginTimeParam
			{
				public uint loginTimes;

				public void ReadData(BinaryReader br)
				{
					loginTimes = br.ReadUInt32();
				}
			}

			public class FriendParam
			{
				public uint friendNum;

				public void ReadData(BinaryReader br)
				{
					friendNum = br.ReadUInt32();
				}
			}

			public class EnemyParam
			{
				public uint enemyParam;

				public void ReadData(BinaryReader br)
				{
					enemyParam = br.ReadUInt32();
				}
			}

			public class EnhanceTimeParam
			{
				public uint enhanceTimes;

				public uint enchanceMaxTimes;

				public void ReadData(BinaryReader br)
				{
					enhanceTimes = br.ReadUInt32();
					enchanceMaxTimes = br.ReadUInt32();
				}
			}

			public class RefineParam
			{
				public uint refineTimes;

				public uint refineMaxTimes;

				public void ReadData(BinaryReader br)
				{
					refineTimes = br.ReadUInt32();
					refineMaxTimes = br.ReadUInt32();
				}
			}

			public class SkillTimeParam
			{
				public uint learnSkillTimes;

				public uint learnSkillMaxTimes;

				public void ReadData(BinaryReader br)
				{
					learnSkillTimes = br.ReadUInt32();
					learnSkillMaxTimes = br.ReadUInt32();
				}
			}

			public class ServantStarLvUpParam
			{
				public uint servvantStarLvUpTimes;

				public uint servantStarLvUpMaxTimes;

				public void ReadData(BinaryReader br)
				{
					servvantStarLvUpTimes = br.ReadUInt32();
					servantStarLvUpMaxTimes = br.ReadUInt32();
				}
			}

			public class ServantLvUpParam
			{
				public uint servantLvUpTimes;

				public uint servantLvUpMaxTimes;

				public void ReadData(BinaryReader br)
				{
					servantLvUpTimes = br.ReadUInt32();
					servantLvUpMaxTimes = br.ReadUInt32();
				}
			}

			public class AchievementParam
			{
				public uint achievementPoint;

				public void ReadData(BinaryReader br)
				{
					achievementPoint = br.ReadUInt32();
				}
			}

			public class VIPParam
			{
				public uint vipLevel;

				public void ReadData(BinaryReader br)
				{
					vipLevel = br.ReadUInt32();
				}
			}

			public class MidasParam
			{
				public uint midasTimes;

				public uint midasMaxTimes;

				public void ReadData(BinaryReader br)
				{
					midasTimes = br.ReadUInt32();
					midasMaxTimes = br.ReadUInt32();
				}
			}

			public class BindParam
			{
				public int bindState;

				public void ReadData(BinaryReader br)
				{
					bindState = br.ReadInt32();
				}
			}

			public class LuckDrawParam
			{
				public int luckDrawType;

				public uint luckDrawTimes;

				public uint luckDrawMaxTimes;

				public void ReadData(BinaryReader br)
				{
					luckDrawType = br.ReadInt32();
					luckDrawTimes = br.ReadUInt32();
					luckDrawMaxTimes = br.ReadUInt32();
				}
			}

			public class ExchangeParam
			{
				public uint exchangeTID;

				public uint exchangeTimes;

				public uint exchangeMaxTimes;

				public void ReadData(BinaryReader br)
				{
					exchangeTID = br.ReadUInt32();
					exchangeTimes = br.ReadUInt32();
					exchangeMaxTimes = br.ReadUInt32();
				}
			}

			public class ServantUnlockParam
			{
				public uint servantUnlockTid;

				public void ReadData(BinaryReader br)
				{
					servantUnlockTid = br.ReadUInt32();
				}
			}

			public class EnhanceLevel
			{
				public uint enhanceLevel;

				public void ReadData(BinaryReader br)
				{
					enhanceLevel = br.ReadUInt32();
				}
			}

			public class GemLevel
			{
				public uint gemLevel;

				public void ReadData(BinaryReader br)
				{
					gemLevel = br.ReadUInt32();
				}
			}

			public class IntimacyParam
			{
				public int intimacy;

				public void ReadData(BinaryReader br)
				{
					intimacy = br.ReadInt32();
				}
			}

			public class MountEquipParam
			{
				public uint mountEquipQuality;

				public uint mountEquipNum;

				public void ReadData(BinaryReader br)
				{
					mountEquipQuality = br.ReadUInt32();
					mountEquipNum = br.ReadUInt32();
				}
			}

			public class LadderRankParam
			{
				public int rank;

				public void ReadData(BinaryReader br)
				{
					rank = br.ReadInt32();
				}
			}

			public class ShareCountParam
			{
				public int shareCount;

				public void ReadData(BinaryReader br)
				{
					shareCount = br.ReadInt32();
				}
			}

			public class MinEnhanceLevelParam
			{
				public int lv;

				public void ReadData(BinaryReader br)
				{
					lv = br.ReadInt32();
				}
			}

			public class GemNumParam
			{
				public int lv;

				public int num;

				public void ReadData(BinaryReader br)
				{
					lv = br.ReadInt32();
					num = br.ReadInt32();
				}
			}

			public class EquipSoulInlayParam
			{
				public uint equipsoulLevel;

				public uint equipsoulStar;

				public uint equipsoulCount;

				public void ReadData(BinaryReader br)
				{
					equipsoulLevel = br.ReadUInt32();
					equipsoulStar = br.ReadUInt32();
					equipsoulCount = br.ReadUInt32();
				}
			}

			public EFinishMethod finishMethod;

			public uint score;

			public byte level;

			public uint weight;

			public bool repeat;

			public uint descriptID;

			public MapPos navPos;

			public float navRadius;

			public uint navConfigTID;

			public uint operationID;

			public TargetMonParam targetMonParam;

			public TargetItemParam targetItemParam;

			public TargetMineParam targetMineParam;

			public ReachSiteParam reachSiteParam;

			public ReachZoneParam reachZoneParam;

			public UnitProtectParam unitProtectParam;

			public WaitParam waitParam;

			public TitleParam titleParam;

			public FinishedTaskParam finishedTaskParam;

			public FinishTaskParam finishTaskParam;

			public KillPlayerParam killPlayerParam;

			public BuffParam buffParam;

			public PlayerLevelParam playerLevelParam;

			public WipeOutParam wipeOurParam;

			public ConsumeNormalCashParam consumeNormalCashParam;

			public ConsumeBindCashParam consumeBindCashParam;

			public TargetFightParam targetFightParam;

			public TargetPremNeedMeetParam targetPremNeedMeetParam;

			public TargetUIParam targetUIParam;

			public SceneParam sceneParam;

			public EquipmentParam equipmentParam;

			public LearnSkillParam learnSkillParam;

			public ActivateRuneParam activateRuneParam;

			public ServantParam servantParam;

			public ActivateServantParam activateServantParam;

			public MountParam mountParam;

			public MountLVParam mountLVParam;

			public WingParam wingParam;

			public WingLVParam wingLvParam;

			public InstanceFinishParam instanceFinishParam;

			public LoginTimeParam loginTimeParam;

			public FriendParam friendParam;

			public EnemyParam enemyParam;

			public EnhanceTimeParam enhanceTimeParam;

			public RefineParam refineParam;

			public SkillTimeParam skillTimeParam;

			public ServantStarLvUpParam servantStarParam;

			public ServantLvUpParam servantLVParam;

			public AchievementParam achievementParam;

			public VIPParam vipParam;

			public MidasParam midasParam;

			public BindParam bindParam;

			public LuckDrawParam luckDrawParam;

			public ExchangeParam exchangeParam;

			public ServantUnlockParam servantUnlockParam;

			public EnhanceLevel enhanceLevelParam;

			public GemLevel gemLevelParam;

			public IntimacyParam intimacyParam;

			public MountEquipParam mountEquipParam;

			public LadderRankParam ladderRankParam;

			public ShareCountParam shareCountParam;

			public MinEnhanceLevelParam minEnhancelLevelParm;

			public GemNumParam gemNumParam;

			public uint CumulativeCharge;

			public uint SingleCharge;

			public uint ConsumeVital;

			public uint SendFlower;

			public EquipSoulInlayParam equipSoulParam;

			public uint UnlockHorcruxID;

			public uint AwarkLuckID;

			public List<TaskOperation> targetFinishOps = new List<TaskOperation>();

			public new string ToString()
			{
				string text = finishMethod.ToString() + " ,";
				switch (finishMethod)
				{
				case EFinishMethod.enumTMMonster:
					if (targetMonParam != null)
					{
						text += targetMonParam.targetMonNum;
					}
					break;
				case EFinishMethod.enumTMItem:
					if (targetItemParam != null)
					{
						text = text + targetItemParam.targetItemTID + ", " + targetItemParam.targetItemNum;
					}
					break;
				case EFinishMethod.enumTMMine:
					if (targetMineParam != null)
					{
						text = text + targetMineParam.targetMineTID + ", " + targetMineParam.targetMineNum;
					}
					break;
				case EFinishMethod.enumTMReachRegion:
					if (reachSiteParam != null)
					{
						text += reachSiteParam.reachRegionID;
					}
					break;
				case EFinishMethod.enumTMReachZone:
					if (reachZoneParam != null)
					{
						text = text + reachZoneParam.zone.mapID + ", " + reachZoneParam.zone.pos.pos.ToString();
					}
					break;
				case EFinishMethod.enumTMNPCReachSite:
					if (unitProtectParam != null)
					{
						text += unitProtectParam.unitProtect;
					}
					break;
				case EFinishMethod.enumTMWaitTime:
					if (waitParam != null)
					{
						text += waitParam.waitTime;
					}
					break;
				case EFinishMethod.enumTMTitle:
					if (titleParam != null)
					{
						text += titleParam.titleID;
					}
					break;
				case EFinishMethod.enumTMFinishedTask:
					if (finishedTaskParam != null)
					{
						text = text + finishedTaskParam.finishedTaskID + ", " + finishedTaskParam.finishedTaskTimes;
					}
					break;
				case EFinishMethod.enumTMFinishTask:
					if (finishTaskParam != null)
					{
						text = text + finishTaskParam.finishTaskID + ", " + finishTaskParam.finishTaskTimes;
					}
					break;
				case EFinishMethod.enumTMKillPlayer:
					if (killPlayerParam != null)
					{
						text = text + killPlayerParam.killPlayerRegionID + ", " + killPlayerParam.killPlayerTimes;
					}
					break;
				case EFinishMethod.enumTMBuff:
					if (buffParam != null)
					{
						text += buffParam.buffID;
					}
					break;
				case EFinishMethod.enumTMPlayerLevel:
					if (playerLevelParam != null)
					{
						text += playerLevelParam.playerLevel;
					}
					break;
				case EFinishMethod.enumTMWipeOut:
					if (wipeOurParam != null)
					{
						text += wipeOurParam.wipeOutNum;
					}
					break;
				case EFinishMethod.enumTMConsumeNormalCash:
					if (consumeNormalCashParam != null)
					{
						text += consumeNormalCashParam.consumeNormalCash;
					}
					break;
				case EFinishMethod.enumTMConsumeBindCash:
					if (consumeBindCashParam != null)
					{
						text += consumeBindCashParam.consumeBindCash;
					}
					break;
				case EFinishMethod.enumTMFightValue:
					if (targetFightParam != null)
					{
						text += targetFightParam.targetFightValue;
					}
					break;
				case EFinishMethod.enumTMMeetPremiseOfTask:
					if (targetPremNeedMeetParam != null)
					{
						text += targetPremNeedMeetParam.targetPremNeedMeet;
					}
					break;
				case EFinishMethod.enumTMUI:
					if (targetUIParam != null)
					{
						text += targetUIParam.targetUIID;
					}
					break;
				case EFinishMethod.enumTMStageVar:
					if (sceneParam == null)
					{
					}
					break;
				case EFinishMethod.enumTMEquip:
					if (equipmentParam != null)
					{
						text += equipmentParam.equipmentID;
					}
					break;
				case EFinishMethod.enumTMLearnSkill:
					if (learnSkillParam != null)
					{
						text += learnSkillParam.skillID;
					}
					break;
				case EFinishMethod.enumTMActivateRuneTime:
					if (activateRuneParam != null)
					{
						text += activateRuneParam.activateRuneTimes;
					}
					break;
				case EFinishMethod.enumTMServant:
					if (servantParam != null)
					{
						text += servantParam.servantNum;
					}
					break;
				case EFinishMethod.enumTMActivateServant:
					if (activateServantParam != null)
					{
						text += activateServantParam.activateServantNum;
					}
					break;
				case EFinishMethod.enumTMMount:
					if (mountParam != null)
					{
						text += mountParam.mountNum;
					}
					break;
				case EFinishMethod.enumTMMountLevel:
					if (mountLVParam != null)
					{
						text += mountLVParam.mountLV;
					}
					break;
				case EFinishMethod.enumTMWing:
					if (wingParam != null)
					{
						text += wingParam.wingNum;
					}
					break;
				case EFinishMethod.enumTMWingLevel:
					if (wingLvParam != null)
					{
						text += wingLvParam.wingLV;
					}
					break;
				case EFinishMethod.enumTMInstanceTime:
					if (instanceFinishParam != null)
					{
						for (int i = 0; i < instanceFinishParam.instanceIDs.Length; i++)
						{
							text = text + instanceFinishParam.instanceIDs[i] + ",";
						}
					}
					break;
				case EFinishMethod.enumTMLoginTime:
					if (loginTimeParam != null)
					{
						text += loginTimeParam.loginTimes;
					}
					break;
				case EFinishMethod.enumTMFriend:
					if (friendParam != null)
					{
						text += friendParam.friendNum;
					}
					break;
				case EFinishMethod.enumTMEnemy:
					if (enemyParam != null)
					{
						text += enemyParam.enemyParam;
					}
					break;
				case EFinishMethod.enumTMEnhanceEquip:
					if (enhanceTimeParam != null)
					{
						text += enhanceTimeParam.enhanceTimes;
					}
					break;
				case EFinishMethod.enumTMRefineEquip:
					if (refineParam != null)
					{
						text += refineParam.refineTimes;
					}
					break;
				case EFinishMethod.enumTMLearnSkillTime:
					if (skillTimeParam != null)
					{
						text += skillTimeParam.learnSkillTimes;
					}
					break;
				case EFinishMethod.enumTMServantStarLevelUp:
					if (servantStarParam != null)
					{
						text += servantStarParam.servvantStarLvUpTimes;
					}
					break;
				case EFinishMethod.enumTMServantLevelUp:
					if (servantLVParam != null)
					{
						text += servantLVParam.servantLvUpTimes;
					}
					break;
				case EFinishMethod.enumTMAchievementPoint:
					if (achievementParam != null)
					{
						text += achievementParam.achievementPoint;
					}
					break;
				case EFinishMethod.enumTMVIPLevel:
					if (vipParam != null)
					{
						text += vipParam.vipLevel;
					}
					break;
				case EFinishMethod.enumTMMidas:
					if (midasParam != null)
					{
						text += midasParam.midasTimes;
					}
					break;
				case EFinishMethod.enumTMLeague:
					text += EFinishMethod.enumTMLeague;
					break;
				case EFinishMethod.enumTMBindState:
					if (bindParam != null)
					{
						text += bindParam.bindState;
					}
					break;
				case EFinishMethod.enumTMLuckDraw:
					if (luckDrawParam != null)
					{
						text += luckDrawParam.luckDrawType;
					}
					break;
				case EFinishMethod.enumTMExchange:
					if (exchangeParam != null)
					{
						text += exchangeParam.exchangeTID;
					}
					break;
				case EFinishMethod.enumTMServantUnlockLucky:
					if (servantUnlockParam != null)
					{
						text += servantUnlockParam.servantUnlockTid;
					}
					break;
				case EFinishMethod.enumTMEnhanceLevel:
					if (enhanceLevelParam != null)
					{
						text += enhanceLevelParam.enhanceLevel;
					}
					break;
				case EFinishMethod.enumTMGemLevel:
					if (gemLevelParam != null)
					{
						text += gemLevelParam.gemLevel;
					}
					break;
				case EFinishMethod.enumTMIntimacy:
					if (intimacyParam != null)
					{
						text += intimacyParam.intimacy;
					}
					break;
				case EFinishMethod.enumTMMountEquip:
					if (mountEquipParam != null)
					{
						text += mountEquipParam.mountEquipNum;
					}
					break;
				case EFinishMethod.enumTMMLadderRanking:
					if (ladderRankParam != null)
					{
						text += ladderRankParam.rank;
					}
					break;
				case EFinishMethod.enumTMShareCount:
					if (shareCountParam != null)
					{
						text += shareCountParam.shareCount;
					}
					break;
				case EFinishMethod.enumTMMinEnhanceLevel:
					if (enhanceLevelParam != null)
					{
						text += enhanceLevelParam.enhanceLevel;
					}
					break;
				case EFinishMethod.enumTMGemNum:
					if (gemNumParam != null)
					{
						text += gemNumParam.num;
					}
					break;
				case EFinishMethod.enumTMAccCharge:
					if (CumulativeCharge != 0)
					{
						text += CumulativeCharge;
					}
					break;
				case EFinishMethod.enumTMSingleCharge:
					if (SingleCharge != 0)
					{
						text += SingleCharge;
					}
					break;
				case EFinishMethod.enumTMConsumeVital:
					if (ConsumeVital != 0)
					{
						text += ConsumeVital;
					}
					break;
				case EFinishMethod.enumTMSendFlowers:
					if (SendFlower != 0)
					{
						text += SendFlower;
					}
					break;
				}
				return text;
			}

			public bool IsShowCurProgress(ref uint requiredNum)
			{
				if (repeat)
				{
					return false;
				}
				switch (finishMethod)
				{
				case EFinishMethod.enumTMMonster:
					if (targetMonParam != null)
					{
						requiredNum = targetMonParam.targetMonNum;
						return true;
					}
					break;
				case EFinishMethod.enumTMItem:
					if (targetItemParam != null)
					{
						requiredNum = targetItemParam.targetItemNum;
						return true;
					}
					break;
				case EFinishMethod.enumTMMine:
					if (targetMineParam != null)
					{
						requiredNum = targetMineParam.targetMineNum;
						return true;
					}
					break;
				case EFinishMethod.enumTMFinishTask:
					if (finishTaskParam != null)
					{
						requiredNum = finishTaskParam.finishTaskTimes;
						return true;
					}
					break;
				case EFinishMethod.enumTMKillPlayer:
					if (killPlayerParam != null)
					{
						requiredNum = killPlayerParam.killPlayerTimes;
						return true;
					}
					break;
				case EFinishMethod.enumTMWipeOut:
					if (wipeOurParam != null)
					{
						requiredNum = wipeOurParam.wipeOutNum;
						return true;
					}
					break;
				case EFinishMethod.enumTMInstanceTime:
					if (instanceFinishParam != null)
					{
						requiredNum = instanceFinishParam.instanceTimes;
						return true;
					}
					break;
				case EFinishMethod.enumTMEnhanceEquip:
					if (enhanceTimeParam != null)
					{
						requiredNum = enhanceTimeParam.enhanceTimes;
						return true;
					}
					break;
				case EFinishMethod.enumTMLearnSkillTime:
					if (skillTimeParam != null)
					{
						requiredNum = skillTimeParam.learnSkillTimes;
						return true;
					}
					break;
				case EFinishMethod.enumTMServantLevelUp:
					if (servantLVParam != null)
					{
						requiredNum = servantLVParam.servantLvUpTimes;
						return true;
					}
					break;
				case EFinishMethod.enumTMFightValue:
					if (targetFightParam != null)
					{
						requiredNum = targetFightParam.targetFightValue;
						return true;
					}
					break;
				case EFinishMethod.enumTMAchievementPoint:
					if (achievementParam != null)
					{
						requiredNum = achievementParam.achievementPoint;
						return true;
					}
					break;
				}
				return false;
			}

			public void ReadData(BinaryReader br)
			{
				finishMethod = (EFinishMethod)br.ReadInt32();
				score = br.ReadUInt32();
				level = br.ReadByte();
				weight = br.ReadUInt32();
				repeat = br.ReadByte() != 0;
				descriptID = br.ReadUInt32();
				navPos = default(MapPos);
				navPos.ReadData(br);
				navRadius = br.ReadSingle();
				navConfigTID = br.ReadUInt32();
				operationID = br.ReadUInt32();
				switch (finishMethod)
				{
				case EFinishMethod.enumTMMonster:
					targetMonParam = new TargetMonParam();
					targetMonParam.ReadData(br);
					break;
				case EFinishMethod.enumTMItem:
					targetItemParam = new TargetItemParam();
					targetItemParam.ReadData(br);
					break;
				case EFinishMethod.enumTMMine:
					targetMineParam = new TargetMineParam();
					targetMineParam.ReadData(br);
					break;
				case EFinishMethod.enumTMReachRegion:
					reachSiteParam = new ReachSiteParam();
					reachSiteParam.ReadData(br);
					break;
				case EFinishMethod.enumTMReachZone:
					reachZoneParam = new ReachZoneParam();
					reachZoneParam.ReadData(br);
					break;
				case EFinishMethod.enumTMNPCReachSite:
					unitProtectParam = new UnitProtectParam();
					unitProtectParam.ReadData(br);
					break;
				case EFinishMethod.enumTMWaitTime:
					waitParam = new WaitParam();
					waitParam.ReadData(br);
					break;
				case EFinishMethod.enumTMTitle:
					titleParam = new TitleParam();
					titleParam.ReadData(br);
					break;
				case EFinishMethod.enumTMFinishedTask:
					finishedTaskParam = new FinishedTaskParam();
					finishedTaskParam.ReadData(br);
					break;
				case EFinishMethod.enumTMFinishTask:
					finishTaskParam = new FinishTaskParam();
					finishTaskParam.ReadData(br);
					break;
				case EFinishMethod.enumTMKillPlayer:
					killPlayerParam = new KillPlayerParam();
					killPlayerParam.ReadData(br);
					break;
				case EFinishMethod.enumTMBuff:
					buffParam = new BuffParam();
					buffParam.ReadData(br);
					break;
				case EFinishMethod.enumTMPlayerLevel:
					playerLevelParam = new PlayerLevelParam();
					playerLevelParam.ReadData(br);
					break;
				case EFinishMethod.enumTMWipeOut:
					wipeOurParam = new WipeOutParam();
					wipeOurParam.ReadData(br);
					break;
				case EFinishMethod.enumTMConsumeNormalCash:
					consumeNormalCashParam = new ConsumeNormalCashParam();
					consumeNormalCashParam.ReadData(br);
					break;
				case EFinishMethod.enumTMConsumeBindCash:
					consumeBindCashParam = new ConsumeBindCashParam();
					consumeBindCashParam.ReadData(br);
					break;
				case EFinishMethod.enumTMFightValue:
					targetFightParam = new TargetFightParam();
					targetFightParam.ReadData(br);
					break;
				case EFinishMethod.enumTMMeetPremiseOfTask:
					targetPremNeedMeetParam = new TargetPremNeedMeetParam();
					targetPremNeedMeetParam.ReadData(br);
					break;
				case EFinishMethod.enumTMUI:
					targetUIParam = new TargetUIParam();
					targetUIParam.ReadData(br);
					break;
				case EFinishMethod.enumTMStageVar:
					sceneParam = new SceneParam();
					sceneParam.ReadData(br);
					break;
				case EFinishMethod.enumTMEquip:
					equipmentParam = new EquipmentParam();
					equipmentParam.ReadData(br);
					break;
				case EFinishMethod.enumTMLearnSkill:
					learnSkillParam = new LearnSkillParam();
					learnSkillParam.ReadData(br);
					break;
				case EFinishMethod.enumTMActivateRuneTime:
					activateRuneParam = new ActivateRuneParam();
					activateRuneParam.ReadData(br);
					break;
				case EFinishMethod.enumTMServant:
					servantParam = new ServantParam();
					servantParam.ReadData(br);
					break;
				case EFinishMethod.enumTMActivateServant:
					activateServantParam = new ActivateServantParam();
					activateServantParam.ReadData(br);
					break;
				case EFinishMethod.enumTMMount:
					mountParam = new MountParam();
					mountParam.ReadData(br);
					break;
				case EFinishMethod.enumTMMountLevel:
					mountLVParam = new MountLVParam();
					mountLVParam.ReadData(br);
					break;
				case EFinishMethod.enumTMWing:
					wingParam = new WingParam();
					wingParam.ReadData(br);
					break;
				case EFinishMethod.enumTMWingLevel:
					wingLvParam = new WingLVParam();
					wingLvParam.ReadData(br);
					break;
				case EFinishMethod.enumTMInstanceTime:
					instanceFinishParam = new InstanceFinishParam();
					instanceFinishParam.ReadData(br);
					break;
				case EFinishMethod.enumTMLoginTime:
					loginTimeParam = new LoginTimeParam();
					loginTimeParam.ReadData(br);
					break;
				case EFinishMethod.enumTMFriend:
					friendParam = new FriendParam();
					friendParam.ReadData(br);
					break;
				case EFinishMethod.enumTMEnemy:
					enemyParam = new EnemyParam();
					enemyParam.ReadData(br);
					break;
				case EFinishMethod.enumTMEnhanceEquip:
					enhanceTimeParam = new EnhanceTimeParam();
					enhanceTimeParam.ReadData(br);
					break;
				case EFinishMethod.enumTMRefineEquip:
					refineParam = new RefineParam();
					refineParam.ReadData(br);
					break;
				case EFinishMethod.enumTMLearnSkillTime:
					skillTimeParam = new SkillTimeParam();
					skillTimeParam.ReadData(br);
					break;
				case EFinishMethod.enumTMServantStarLevelUp:
					servantStarParam = new ServantStarLvUpParam();
					servantStarParam.ReadData(br);
					break;
				case EFinishMethod.enumTMServantLevelUp:
					servantLVParam = new ServantLvUpParam();
					servantLVParam.ReadData(br);
					break;
				case EFinishMethod.enumTMAchievementPoint:
					achievementParam = new AchievementParam();
					achievementParam.ReadData(br);
					break;
				case EFinishMethod.enumTMVIPLevel:
					vipParam = new VIPParam();
					vipParam.ReadData(br);
					break;
				case EFinishMethod.enumTMMidas:
					midasParam = new MidasParam();
					midasParam.ReadData(br);
					break;
				case EFinishMethod.enumTMBindState:
					bindParam = new BindParam();
					bindParam.ReadData(br);
					break;
				case EFinishMethod.enumTMLuckDraw:
					luckDrawParam = new LuckDrawParam();
					luckDrawParam.ReadData(br);
					break;
				case EFinishMethod.enumTMExchange:
					exchangeParam = new ExchangeParam();
					exchangeParam.ReadData(br);
					break;
				case EFinishMethod.enumTMServantUnlockLucky:
					servantUnlockParam = new ServantUnlockParam();
					servantUnlockParam.ReadData(br);
					break;
				case EFinishMethod.enumTMEnhanceLevel:
					enhanceLevelParam = new EnhanceLevel();
					enhanceLevelParam.ReadData(br);
					break;
				case EFinishMethod.enumTMGemLevel:
					gemLevelParam = new GemLevel();
					gemLevelParam.ReadData(br);
					break;
				case EFinishMethod.enumTMIntimacy:
					intimacyParam = new IntimacyParam();
					intimacyParam.ReadData(br);
					break;
				case EFinishMethod.enumTMMountEquip:
					mountEquipParam = new MountEquipParam();
					mountEquipParam.ReadData(br);
					break;
				case EFinishMethod.enumTMMLadderRanking:
					ladderRankParam = new LadderRankParam();
					ladderRankParam.ReadData(br);
					break;
				case EFinishMethod.enumTMShareCount:
					shareCountParam = new ShareCountParam();
					shareCountParam.ReadData(br);
					break;
				case EFinishMethod.enumTMMinEnhanceLevel:
					minEnhancelLevelParm = new MinEnhanceLevelParam();
					minEnhancelLevelParm.ReadData(br);
					break;
				case EFinishMethod.enumTMGemNum:
					gemNumParam = new GemNumParam();
					gemNumParam.ReadData(br);
					break;
				case EFinishMethod.enumTMAccCharge:
					CumulativeCharge = br.ReadUInt32();
					break;
				case EFinishMethod.enumTMSingleCharge:
					SingleCharge = br.ReadUInt32();
					break;
				case EFinishMethod.enumTMConsumeVital:
					ConsumeVital = br.ReadUInt32();
					break;
				case EFinishMethod.enumTMSendFlowers:
					SendFlower = br.ReadUInt32();
					break;
				case EFinishMethod.enumTMInlayEquipSoul:
					equipSoulParam = new EquipSoulInlayParam();
					equipSoulParam.ReadData(br);
					break;
				case EFinishMethod.enumTMUnlockHorcrux:
					UnlockHorcruxID = br.ReadUInt32();
					break;
				case EFinishMethod.enumTMAwakeLucky:
					AwarkLuckID = br.ReadUInt32();
					break;
				}
				int num = br.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					TaskOperation taskOperation = new TaskOperation();
					taskOperation.ReadData(br);
					targetFinishOps.Add(taskOperation);
				}
			}
		}

		public struct AwardItemInfo
		{
			public uint itemTemplID;

			public uint itemNum;

			public bool bind;

			public bool timeTable;

			public sbyte dayOfWeek;

			public sbyte hour;

			public sbyte minute;

			public uint lvMin;

			public uint lvMax;

			public uint prof;

			public float prob;

			public void ReadData(BinaryReader br)
			{
				itemTemplID = br.ReadUInt32();
				itemNum = br.ReadUInt32();
				bind = br.ReadByte() != 0;
				timeTable = br.ReadByte() != 0;
				dayOfWeek = br.ReadSByte();
				hour = br.ReadSByte();
				minute = br.ReadSByte();
				lvMin = br.ReadUInt32();
				lvMax = br.ReadUInt32();
				prof = br.ReadUInt32();
				prob = br.ReadSingle();
			}
		}

		public class TaskOperation
		{
			public class EXPParam
			{
				public long awardExp;

				public uint expReviseTID;

				public bool expDefaultRevise;

				public bool expFix;

				public bool expRevise;

				public uint expReviseLev;

				public void ReadData(BinaryReader br)
				{
					awardExp = br.ReadInt64();
					expReviseTID = br.ReadUInt32();
					expDefaultRevise = br.ReadByte() != 0;
					expFix = br.ReadByte() != 0;
					expRevise = br.ReadByte() != 0;
					expReviseLev = br.ReadUInt32();
				}
			}

			public class MoneyParam
			{
				public long money;

				public uint moneyReviseTID;

				public bool moneyRevise;

				public bool moneyDefaultRevise;

				public uint moneyReviseLev;

				public void ReadData(BinaryReader br)
				{
					money = br.ReadInt64();
					moneyReviseTID = br.ReadUInt32();
					moneyRevise = br.ReadByte() != 0;
					moneyDefaultRevise = br.ReadByte() != 0;
					moneyReviseLev = br.ReadUInt32();
				}
			}

			public class BindCashParam
			{
				public uint awardBindCash;

				public void ReadData(BinaryReader br)
				{
					awardBindCash = br.ReadUInt32();
				}
			}

			public class ItemParam
			{
				public bool normalize;

				public uint awardItemNum;

				public AwardItemInfo[] awardItems;

				public void ReadData(BinaryReader br)
				{
					normalize = br.ReadByte() != 0;
					awardItemNum = br.ReadUInt32();
					awardItems = new AwardItemInfo[awardItemNum];
					for (int i = 0; i < awardItemNum; i++)
					{
						awardItems[i] = default(AwardItemInfo);
						awardItems[i].ReadData(br);
					}
				}
			}

			public class PKParam
			{
				public bool resetPKValue;

				public uint awardPKValue;

				public void ReadData(BinaryReader br)
				{
					resetPKValue = br.ReadByte() != 0;
					awardPKValue = br.ReadUInt32();
				}
			}

			public class RepuParam
			{
				public int awardRepuType;

				public uint awardRepuID;

				public uint awardRepuValue;

				public bool awardRepuSet;

				public bool hidePromote;

				public void ReadData(BinaryReader br)
				{
					awardRepuType = br.ReadInt32();
					awardRepuID = br.ReadUInt32();
					awardRepuValue = br.ReadUInt32();
					awardRepuSet = br.ReadByte() != 0;
					hidePromote = br.ReadByte() != 0;
				}
			}

			public class VitalParam
			{
				public uint awardVital;

				public void ReadData(BinaryReader br)
				{
					awardVital = br.ReadUInt32();
				}
			}

			public class AchievementParam
			{
				public uint awardAchievementPoint;

				public void ReadData(BinaryReader br)
				{
					awardAchievementPoint = br.ReadUInt32();
				}
			}

			public class TitleParam
			{
				public uint awardTitle;

				public void ReadData(BinaryReader br)
				{
					awardTitle = br.ReadUInt32();
				}
			}

			public class BuffParam
			{
				public uint awardBuffID;

				public uint awardBuffLv;

				public uint despellBuffID;

				public void ReadData(BinaryReader br)
				{
					awardBuffID = br.ReadUInt32();
					awardBuffLv = br.ReadUInt32();
					despellBuffID = br.ReadUInt32();
				}
			}

			public class SkillParam
			{
				public uint awardSkillID;

				public uint awardSkillLv;

				public uint delSkillID;

				public void ReadData(BinaryReader br)
				{
					awardSkillID = br.ReadUInt32();
					awardSkillLv = br.ReadUInt32();
					delSkillID = br.ReadUInt32();
				}
			}

			public class BattleFieldParam
			{
				public class BattleFieldScoreInfo
				{
					public uint battleFieldScoreType;

					public uint battleFieldScore;
				}

				public uint battleFieldScoreNum;

				public BattleFieldScoreInfo[] battleFieldScores;

				public void ReadData(BinaryReader br)
				{
					battleFieldScoreNum = br.ReadUInt32();
					battleFieldScores = new BattleFieldScoreInfo[battleFieldScoreNum];
					for (int i = 0; i < battleFieldScoreNum; i++)
					{
						battleFieldScores[i] = new BattleFieldScoreInfo();
						battleFieldScores[i].battleFieldScoreType = br.ReadUInt32();
						battleFieldScores[i].battleFieldScore = br.ReadUInt32();
					}
				}
			}

			public class DoubleExpParam
			{
				public uint awardDoubleExpTime;

				public void ReadData(BinaryReader br)
				{
					awardDoubleExpTime = br.ReadUInt32();
				}
			}

			public class MonCtrlParam
			{
				public bool randMonCtrl;

				public uint monCtrlNum;

				public MonCtrlInfo[] monCtrls;

				public void ReadData(BinaryReader br)
				{
					randMonCtrl = br.ReadByte() != 0;
					monCtrlNum = br.ReadUInt32();
					monCtrls = new MonCtrlInfo[monCtrlNum];
					for (int i = 0; i < monCtrlNum; i++)
					{
						monCtrls[i] = default(MonCtrlInfo);
						monCtrls[i].ReadData(br);
					}
				}
			}

			public class SummonParam
			{
				public TaskUnitSummonInfo unitSummonInfo;

				public void ReadData(BinaryReader br)
				{
					unitSummonInfo = default(TaskUnitSummonInfo);
					unitSummonInfo.ReadData(br);
				}
			}

			public class MineSummonParam
			{
				public uint mineSummonID;

				public void ReadData(BinaryReader br)
				{
					mineSummonID = br.ReadUInt32();
				}
			}

			public class CameraParam
			{
				public uint cameraAnimNum;

				public uint[] cameraAniArray;

				public bool isHideElseplayer;

				public void ReadData(BinaryReader br)
				{
					cameraAnimNum = br.ReadUInt32();
					cameraAniArray = new uint[cameraAnimNum];
					for (int i = 0; i < cameraAnimNum; i++)
					{
						cameraAniArray[i] = br.ReadUInt32();
					}
					isHideElseplayer = br.ReadByte() != 0;
				}
			}

			public class TransParam
			{
				public bool onlyInSameMap;

				public uint uiTransWldTID;

				public ZoneVert transPt;

				public byte transDir;

				public void ReadData(BinaryReader br)
				{
					onlyInSameMap = br.ReadByte() != 0;
					uiTransWldTID = br.ReadUInt32();
					transPt = default(ZoneVert);
					transPt.ReadData(br);
					transDir = br.ReadByte();
				}
			}

			public class TransBackParam
			{
				public uint transBackWldTID;

				public ZoneVert transBackPt;

				public byte transBackDir;

				public void ReadData(BinaryReader br)
				{
					transBackWldTID = br.ReadUInt32();
					transBackPt = default(ZoneVert);
					transBackPt.ReadData(br);
					transBackDir = br.ReadByte();
				}
			}

			public class ForceMoveParam
			{
				public uint forceMovePathID;

				public void ReadData(BinaryReader br)
				{
					forceMovePathID = br.ReadUInt32();
				}
			}

			public class MsgParam
			{
				public int msgChannelOnDeliver;

				public uint msgID;

				public void ReadData(BinaryReader br)
				{
					msgChannelOnDeliver = br.ReadInt32();
					msgID = br.ReadUInt32();
				}
			}

			public class NewTaskParam
			{
				public uint newTaskID;

				public void ReadData(BinaryReader br)
				{
					newTaskID = br.ReadUInt32();
				}
			}

			public class TerminaterMaskParam
			{
				public uint terminaterMask;

				public void ReadData(BinaryReader br)
				{
					terminaterMask = br.ReadUInt32();
				}
			}

			public class IncTaskParam
			{
				public uint incTaskCount;

				public void ReadData(BinaryReader br)
				{
					incTaskCount = br.ReadUInt32();
				}
			}

			public class ClearTaskCountParam
			{
				public uint clearTaskCount;

				public void ReadData(BinaryReader br)
				{
					clearTaskCount = br.ReadUInt32();
				}
			}

			public class ClearTaskRecordParam
			{
				public uint clearTaskRecord;

				public void ReadData(BinaryReader br)
				{
					clearTaskRecord = br.ReadUInt32();
				}
			}

			public class SystemMailParam
			{
				public uint systemMail;

				public void ReadData(BinaryReader br)
				{
					systemMail = br.ReadUInt32();
				}
			}

			public class FollowTaskParam
			{
				public uint followTalk;

				public void ReadData(BinaryReader br)
				{
					followTalk = br.ReadUInt32();
				}
			}

			public class StageParam
			{
				public int stageChangeKey;

				public int stageChangeNum;

				public bool stageChangeByInc;

				public void ReadData(BinaryReader br)
				{
					stageChangeKey = br.ReadInt32();
					stageChangeNum = br.ReadInt32();
					stageChangeByInc = br.ReadByte() != 0;
				}
			}

			public class HPParam
			{
				public uint hp;

				public void ReadData(BinaryReader br)
				{
					hp = br.ReadUInt32();
				}
			}

			public class HPGenParam
			{
				public uint hpGen;

				public bool combat;

				public void ReadData(BinaryReader br)
				{
					hpGen = br.ReadUInt32();
					combat = br.ReadByte() != 0;
				}
			}

			public class DamageParam
			{
				public uint damage;

				public void ReadData(BinaryReader br)
				{
					damage = br.ReadUInt32();
				}
			}

			public class PKProtectParam
			{
				public float pkProtectTime;

				public void ReadData(BinaryReader br)
				{
					pkProtectTime = br.ReadSingle();
				}
			}

			public class GainEXPRateParam
			{
				public float gainExpRate;

				public void ReadData(BinaryReader br)
				{
					gainExpRate = br.ReadSingle();
				}
			}

			public class GainMoneyRateParam
			{
				public float gainMoneyRate;

				public void ReadData(BinaryReader br)
				{
					gainMoneyRate = br.ReadSingle();
				}
			}

			public class QTEParam
			{
				public uint qteLevel;

				public void ReadData(BinaryReader br)
				{
					qteLevel = br.ReadUInt32();
				}
			}

			public class MountSpeedParam
			{
				public float mountSpeed;

				public void ReadData(BinaryReader br)
				{
					mountSpeed = br.ReadSingle();
				}
			}

			public class MineSpeedParam
			{
				public float mineSpeed;

				public void ReadData(BinaryReader br)
				{
					mineSpeed = br.ReadSingle();
				}
			}

			public class IntimacyParam
			{
				public int intimacy;

				public void ReadData(BinaryReader br)
				{
					intimacy = br.ReadInt32();
				}
			}

			public class HomeParam
			{
				public int homeType;

				public int homeParam;

				public void ReadData(BinaryReader br)
				{
					homeType = br.ReadInt32();
					homeParam = br.ReadInt32();
				}
			}

			public class IntegralParam
			{
				public int intergralType;

				public int selfValue;

				public int partnerValue;

				public void ReadData(BinaryReader br)
				{
					intergralType = br.ReadInt32();
					selfValue = br.ReadInt32();
					partnerValue = br.ReadInt32();
				}
			}

			public ETaskOperation taskOpertaion;

			public EXPParam expParam;

			public MoneyParam moneyParam;

			public BindCashParam bindCashParam;

			public ItemParam itemParam;

			public PKParam pkParam;

			public RepuParam repuParam;

			public VitalParam vitalParam;

			public AchievementParam achievementParam;

			public TitleParam titleParam;

			public BuffParam buffParam;

			public SkillParam skillParam;

			public BattleFieldParam battleFieldParam;

			public DoubleExpParam doubleExpParam;

			public MonCtrlParam monCtrlParam;

			public SummonParam summonParam;

			public MineSummonParam mineSummonParam;

			public CameraParam cameraParam;

			public TransParam transParam;

			public TransBackParam transBackParam;

			public ForceMoveParam forceMoveParam;

			public MsgParam msgParam;

			public NewTaskParam newTaskParam;

			public TerminaterMaskParam terminaterMaskParam;

			public IncTaskParam incTaskParam;

			public ClearTaskCountParam clearTaskCountParam;

			public ClearTaskRecordParam clearTaskRecordParam;

			public SystemMailParam systemMailParam;

			public FollowTaskParam followTalkParam;

			public StageParam stageParam;

			public HPParam hpParam;

			public HPGenParam hpGenParam;

			public DamageParam damageParam;

			public PKProtectParam pkProtectParam;

			public GainEXPRateParam gainExpRateParam;

			public GainMoneyRateParam gainMoneyRateParam;

			public QTEParam qteParam;

			public MountSpeedParam mountSpeedParam;

			public MineSpeedParam mineSpeedParam;

			public IntimacyParam intimacyParam;

			public HomeParam homeParam;

			public IntegralParam integralParam;

			public void ReadData(BinaryReader br)
			{
				taskOpertaion = (ETaskOperation)br.ReadInt32();
				switch (taskOpertaion)
				{
				case ETaskOperation.enumTOExp:
					expParam = new EXPParam();
					expParam.ReadData(br);
					break;
				case ETaskOperation.enumTOBindMoney:
					moneyParam = new MoneyParam();
					moneyParam.ReadData(br);
					break;
				case ETaskOperation.enumTOBindCash:
					bindCashParam = new BindCashParam();
					bindCashParam.ReadData(br);
					break;
				case ETaskOperation.enumTOItem:
					itemParam = new ItemParam();
					itemParam.ReadData(br);
					break;
				case ETaskOperation.enumTOPKValue:
					pkParam = new PKParam();
					pkParam.ReadData(br);
					break;
				case ETaskOperation.enumTORepu:
					repuParam = new RepuParam();
					repuParam.ReadData(br);
					break;
				case ETaskOperation.enumTOVital:
					vitalParam = new VitalParam();
					vitalParam.ReadData(br);
					break;
				case ETaskOperation.enumTOAchievementPoint:
					achievementParam = new AchievementParam();
					achievementParam.ReadData(br);
					break;
				case ETaskOperation.enumTOTitle:
					titleParam = new TitleParam();
					titleParam.ReadData(br);
					break;
				case ETaskOperation.enumTOBuff:
					buffParam = new BuffParam();
					buffParam.ReadData(br);
					break;
				case ETaskOperation.enumTOSkill:
					skillParam = new SkillParam();
					skillParam.ReadData(br);
					break;
				case ETaskOperation.enumTOBattleFieldScore:
					battleFieldParam = new BattleFieldParam();
					battleFieldParam.ReadData(br);
					break;
				case ETaskOperation.enumTODoubleExpTime:
					doubleExpParam = new DoubleExpParam();
					doubleExpParam.ReadData(br);
					break;
				case ETaskOperation.enumTOMonster:
					monCtrlParam = new MonCtrlParam();
					monCtrlParam.ReadData(br);
					break;
				case ETaskOperation.enumTOUnitSummon:
					summonParam = new SummonParam();
					summonParam.ReadData(br);
					break;
				case ETaskOperation.enumTOMineSummon:
					mineSummonParam = new MineSummonParam();
					mineSummonParam.ReadData(br);
					break;
				case ETaskOperation.enumTOCameraMove:
					cameraParam = new CameraParam();
					cameraParam.ReadData(br);
					break;
				case ETaskOperation.enumTOTrans:
					transParam = new TransParam();
					transParam.ReadData(br);
					break;
				case ETaskOperation.enumTOTransBack:
					transBackParam = new TransBackParam();
					transBackParam.ReadData(br);
					break;
				case ETaskOperation.enumTOForceMove:
					forceMoveParam = new ForceMoveParam();
					forceMoveParam.ReadData(br);
					break;
				case ETaskOperation.enumTOSendMsg:
					msgParam = new MsgParam();
					msgParam.ReadData(br);
					break;
				case ETaskOperation.enumTONewTask:
					newTaskParam = new NewTaskParam();
					newTaskParam.ReadData(br);
					break;
				case ETaskOperation.enumTOTerminateTask:
					terminaterMaskParam = new TerminaterMaskParam();
					terminaterMaskParam.ReadData(br);
					break;
				case ETaskOperation.enumTOIncTaskCount:
					incTaskParam = new IncTaskParam();
					incTaskParam.ReadData(br);
					break;
				case ETaskOperation.enumTOClearTaskCount:
					clearTaskCountParam = new ClearTaskCountParam();
					clearTaskCountParam.ReadData(br);
					break;
				case ETaskOperation.enumTOClearTaskRecord:
					clearTaskRecordParam = new ClearTaskRecordParam();
					clearTaskRecordParam.ReadData(br);
					break;
				case ETaskOperation.enumTOSystemMail:
					systemMailParam = new SystemMailParam();
					systemMailParam.ReadData(br);
					break;
				case ETaskOperation.enumTOFollowTalk:
					followTalkParam = new FollowTaskParam();
					followTalkParam.ReadData(br);
					break;
				case ETaskOperation.enumTOSetStageVar:
					stageParam = new StageParam();
					stageParam.ReadData(br);
					break;
				case ETaskOperation.enmuToHP:
					hpParam = new HPParam();
					hpParam.ReadData(br);
					break;
				case ETaskOperation.enumToHPGen:
					hpGenParam = new HPGenParam();
					hpGenParam.ReadData(br);
					break;
				case ETaskOperation.enumToDamage:
					damageParam = new DamageParam();
					damageParam.ReadData(br);
					break;
				case ETaskOperation.enumToPKProtectTime:
					pkProtectParam = new PKProtectParam();
					pkProtectParam.ReadData(br);
					break;
				case ETaskOperation.enumToGainExpRate:
					gainExpRateParam = new GainEXPRateParam();
					gainExpRateParam.ReadData(br);
					break;
				case ETaskOperation.enumToGainMoneyRate:
					gainMoneyRateParam = new GainMoneyRateParam();
					gainMoneyRateParam.ReadData(br);
					break;
				case ETaskOperation.enumToQTELevel:
					qteParam = new QTEParam();
					qteParam.ReadData(br);
					break;
				case ETaskOperation.enumToStartMountSpeed:
					mountSpeedParam = new MountSpeedParam();
					mountSpeedParam.ReadData(br);
					break;
				case ETaskOperation.enumToMineSpeed:
					mineSpeedParam = new MineSpeedParam();
					mineSpeedParam.ReadData(br);
					break;
				case ETaskOperation.enumToIntimacy:
					intimacyParam = new IntimacyParam();
					intimacyParam.ReadData(br);
					break;
				case ETaskOperation.enumToHome:
					homeParam = new HomeParam();
					homeParam.ReadData(br);
					break;
				case ETaskOperation.enumTOIntegral:
					integralParam = new IntegralParam();
					integralParam.ReadData(br);
					break;
				case ETaskOperation.enumTOTLua:
					break;
				}
			}
		}

		private const int TASK_ARRAY_ELEMENT_MAX_NUM = 4;

		private const int MAX_DELIVER_ITEM_COUNT = 16;

		public uint taskId;

		public uint taskName;

		public uint taskDesc;

		public uint taskQuality;

		public bool canBeShown;

		public MapPos navParam = default(MapPos);

		public float navRadius;

		public bool forceTrace;

		public TaskType taskType;

		public uint regionId;

		public int reginShowMode;

		public int isIgnoreRegionAndMap;

		public int subTargetMode;

		public byte randomTargetNum;

		public bool deadUnreceive;

		public bool finishTask;

		public bool deadFail;

		public bool logoutFail;

		public uint timeLimit;

		public bool absTime;

		public uint availFrequency;

		public uint timeInterval;

		public bool canRedo;

		public bool canRedoAfterFailure;

		public bool clearAsGiveUp;

		public bool needRecord;

		public ETaskTriggerTiming tiggerTiming;

		public bool clientTrigManually;

		public bool deathTrig;

		public bool recFinishCount;

		public bool incEvenWhenFail;

		public uint maxFinishCount;

		public TaskTm finishClearTime;

		public ClearType finishTimeType;

		public bool clearSummonedUnitsOnEnd;

		public bool finishWhenSummonMonsterLost;

		public List<TaskCond> taskDeliverConds = new List<TaskCond>();

		public List<TaskCond> taskFailConds = new List<TaskCond>();

		public List<TaskOperation> taskDeliverOps = new List<TaskOperation>();

		public uint targetTotalScore;

		public List<TaskTarget> taskTargets = new List<TaskTarget>();

		public List<TaskOperation> taskFinishOps = new List<TaskOperation>();

		public List<TaskOperation> taskFailOps = new List<TaskOperation>();

		public bool createInstance;

		public int InstanceTemplateID;

		public TaskFinishType finishType;

		public List<int> regionTaskShowCheckDCIdxList = new List<int>();

		public void ReadData(BinaryReader br)
		{
			taskId = br.ReadUInt32();
			taskName = br.ReadUInt32();
			taskDesc = br.ReadUInt32();
			taskQuality = br.ReadUInt32();
			canBeShown = br.ReadByte() != 0;
			navParam.ReadData(br);
			navRadius = br.ReadSingle();
			forceTrace = br.ReadByte() != 0;
			taskType = (TaskType)br.ReadInt32();
			regionId = br.ReadUInt32();
			isIgnoreRegionAndMap = br.ReadInt32();
			reginShowMode = br.ReadInt32();
			subTargetMode = br.ReadInt32();
			randomTargetNum = br.ReadByte();
			deadUnreceive = br.ReadByte() != 0;
			finishTask = br.ReadByte() != 0;
			deadFail = br.ReadByte() != 0;
			logoutFail = br.ReadByte() != 0;
			timeLimit = br.ReadUInt32();
			absTime = br.ReadByte() != 0;
			availFrequency = br.ReadUInt32();
			timeInterval = br.ReadUInt32();
			canRedo = br.ReadByte() != 0;
			canRedoAfterFailure = br.ReadByte() != 0;
			clearAsGiveUp = br.ReadByte() != 0;
			needRecord = br.ReadByte() != 0;
			tiggerTiming = (ETaskTriggerTiming)br.ReadInt32();
			clientTrigManually = br.ReadByte() != 0;
			deathTrig = br.ReadByte() != 0;
			recFinishCount = br.ReadByte() != 0;
			incEvenWhenFail = br.ReadByte() != 0;
			maxFinishCount = br.ReadUInt32();
			finishClearTime = default(TaskTm);
			finishClearTime.ReadData(br);
			finishTimeType = (ClearType)br.ReadInt32();
			clearSummonedUnitsOnEnd = br.ReadByte() != 0;
			finishWhenSummonMonsterLost = br.ReadByte() != 0;
			int num = br.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				TaskCond taskCond = new TaskCond();
				taskCond.ReadData(br);
				if (taskCond.zoneParam != null)
				{
					regionTaskShowCheckDCIdxList.Add(i);
				}
				taskDeliverConds.Add(taskCond);
			}
			num = br.ReadInt32();
			for (int j = 0; j < num; j++)
			{
				TaskCond taskCond2 = new TaskCond();
				taskCond2.ReadData(br);
				taskFailConds.Add(taskCond2);
			}
			num = br.ReadInt32();
			for (int k = 0; k < num; k++)
			{
				TaskOperation taskOperation = new TaskOperation();
				taskOperation.ReadData(br);
				taskDeliverOps.Add(taskOperation);
			}
			targetTotalScore = br.ReadUInt32();
			num = br.ReadInt32();
			for (int l = 0; l < num; l++)
			{
				TaskTarget taskTarget = new TaskTarget();
				taskTarget.ReadData(br);
				taskTargets.Add(taskTarget);
			}
			num = br.ReadInt32();
			for (int m = 0; m < num; m++)
			{
				TaskOperation taskOperation2 = new TaskOperation();
				taskOperation2.ReadData(br);
				taskFinishOps.Add(taskOperation2);
			}
			num = br.ReadInt32();
			for (int n = 0; n < num; n++)
			{
				TaskOperation taskOperation3 = new TaskOperation();
				taskOperation3.ReadData(br);
				taskFailOps.Add(taskOperation3);
			}
			createInstance = br.ReadByte() != 0;
			InstanceTemplateID = br.ReadInt32();
			finishType = (TaskFinishType)br.ReadUInt32();
		}

		public static float GetLVExpCoef(uint tempID, uint lv)
		{
			DATA_TYPE dt;
			TASK_FIX_CONFIG tASK_FIX_CONFIG = UEGlobal.GetDataMan().GetData(tempID, ID_SPACE.ID_SPACE_CONFIG, out dt) as TASK_FIX_CONFIG;
			if (tASK_FIX_CONFIG != null && lv - 1 < tASK_FIX_CONFIG.task_factor.Length)
			{
				return tASK_FIX_CONFIG.task_factor[lv - 1];
			}
			return 0f;
		}

		public bool IsKeyTask()
		{
			return taskType == TaskType.TASK_KEY;
		}

		public bool IsRegionTask()
		{
			return taskType == TaskType.TASK_REGION;
		}

		public bool IsAchievement()
		{
			return taskType == TaskType.TASK_ACHIEVEMENT;
		}

		public bool IsAdventure()
		{
			return taskType == TaskType.TASK_ADVENTURE;
		}

		public bool IsBounty()
		{
			return taskType == TaskType.TASK_BOUNTY;
		}

		public bool IsDaily()
		{
			return taskType == TaskType.TASK_DAILY;
		}

		public bool IsActivity()
		{
			return taskType == TaskType.TASK_ACTIVITY;
		}

		public bool IsTreature()
		{
			return taskType == TaskType.TASK_TREASURE;
		}

		public bool IsBranch()
		{
			return taskType == TaskType.TASK_BRANCH;
		}

		public bool IsRandomInst()
		{
			return taskType == TaskType.TASK_RANDOM_INST;
		}

		public bool DoNeedFreshSceneVar()
		{
			for (int i = 0; i < taskTargets.Count; i++)
			{
				if (taskTargets[i].finishMethod == EFinishMethod.enumTMStageVar)
				{
					return true;
				}
			}
			return false;
		}

		public uint GetVitalityAwardPoint()
		{
			uint num = 0u;
			num += DoGetVitalityAward(taskFinishOps);
			for (int i = 0; i < taskTargets.Count; i++)
			{
				num += DoGetVitalityAward(taskTargets[i].targetFinishOps);
			}
			return num;
		}

		public static uint DoGetVitalityAward(List<TaskOperation> operationList)
		{
			uint num = 0u;
			if (operationList != null)
			{
				for (int i = 0; i < operationList.Count; i++)
				{
					if (operationList[i].taskOpertaion == ETaskOperation.enumTOVital && operationList[i].vitalParam != null)
					{
						num += operationList[i].vitalParam.awardVital;
					}
				}
			}
			return num;
		}

		public uint GetAchievementAwardPoint()
		{
			uint num = 0u;
			num += DoGetAchievementAward(taskFinishOps);
			for (int i = 0; i < taskTargets.Count; i++)
			{
				num += DoGetAchievementAward(taskTargets[i].targetFinishOps);
			}
			return num;
		}

		public static uint DoGetAchievementAward(List<TaskOperation> operationList)
		{
			uint num = 0u;
			if (operationList != null)
			{
				for (int i = 0; i < operationList.Count; i++)
				{
					if (operationList[i].taskOpertaion == ETaskOperation.enumTOAchievementPoint && operationList[i].achievementParam != null)
					{
						num += operationList[i].achievementParam.awardAchievementPoint;
					}
				}
			}
			return num;
		}

		public long GetGoldAwardPoint()
		{
			long num = 0L;
			num += DoGetGoldAward(taskFinishOps);
			for (int i = 0; i < taskTargets.Count; i++)
			{
				num += DoGetGoldAward(taskTargets[i].targetFinishOps);
			}
			return num;
		}

		public static long DoGetGoldAward(List<TaskOperation> operationList)
		{
			long num = 0L;
			if (operationList != null)
			{
				for (int i = 0; i < operationList.Count; i++)
				{
					if (operationList[i].taskOpertaion == ETaskOperation.enumTOBindMoney && operationList[i].moneyParam != null)
					{
						num += operationList[i].moneyParam.money;
					}
				}
			}
			return num;
		}

		public uint GetDiamondAwardPoint()
		{
			uint num = 0u;
			num += DoGetDiamondAward(taskFinishOps);
			for (int i = 0; i < taskTargets.Count; i++)
			{
				num += DoGetDiamondAward(taskTargets[i].targetFinishOps);
			}
			return num;
		}

		public static uint DoGetDiamondAward(List<TaskOperation> operationList)
		{
			uint num = 0u;
			if (operationList != null)
			{
				for (int i = 0; i < operationList.Count; i++)
				{
					if (operationList[i].taskOpertaion == ETaskOperation.enumTOBindCash && operationList[i].bindCashParam != null)
					{
						num += operationList[i].bindCashParam.awardBindCash;
					}
				}
			}
			return num;
		}

		public long GetExpAwardPoint()
		{
			long num = 0L;
			num += DoGetEXPAward(taskFinishOps);
			for (int i = 0; i < taskTargets.Count; i++)
			{
				num += DoGetEXPAward(taskTargets[i].targetFinishOps);
			}
			return num;
		}

		public static long DoGetEXPAward(List<TaskOperation> operationList)
		{
			long num = 0L;
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			uint num2 = ((specialIDConfig != null) ? ((uint)specialIDConfig.default_task_fix_conf_id) : 0u);
			if (operationList != null)
			{
				for (int i = 0; i < operationList.Count; i++)
				{
					if (operationList[i].taskOpertaion != ETaskOperation.enumTOExp || operationList[i].expParam == null)
					{
						continue;
					}
					long num3 = operationList[i].expParam.awardExp;
					if (operationList[i].expParam.expFix)
					{
						uint expReviseLev = operationList[i].expParam.expReviseLev;
						num3 = (long)((float)operationList[i].expParam.awardExp * GetLVExpCoef(operationList[i].expParam.expReviseTID, expReviseLev));
					}
					else if (operationList[i].expParam.expRevise)
					{
						uint num4 = ((UEGlobal.GetHostPlayer() != null) ? ((uint)UEGlobal.GetHostPlayer().Level) : 0u);
						uint lv = num4;
						if (operationList[i].expParam.expReviseLev != 0)
						{
							lv = (uint)Mathf.Min(num4, operationList[i].expParam.expReviseLev);
						}
						num3 = (long)((float)operationList[i].expParam.awardExp * GetLVExpCoef(operationList[i].expParam.expReviseTID, lv));
					}
					else if (operationList[i].expParam.expDefaultRevise && num2 != 0)
					{
						uint lv2 = ((UEGlobal.GetHostPlayer() != null) ? ((uint)UEGlobal.GetHostPlayer().Level) : 0u);
						num3 = (long)((float)operationList[i].expParam.awardExp * GetLVExpCoef(num2, lv2));
					}
					num += num3;
				}
			}
			return num;
		}

		public uint GetFirstItemAwardID(int prof, ref uint count, int lv = 0)
		{
			uint result = 0u;
			for (int i = 0; i < taskFinishOps.Count; i++)
			{
				if (taskFinishOps[i].taskOpertaion != ETaskOperation.enumTOItem || taskFinishOps[i].itemParam == null)
				{
					continue;
				}
				for (int j = 0; j < taskFinishOps[i].itemParam.awardItemNum; j++)
				{
					if ((taskFinishOps[i].itemParam.awardItems[j].prof == prof || taskFinishOps[i].itemParam.awardItems[j].prof == 0) && (lv == 0 || (lv >= taskFinishOps[i].itemParam.awardItems[j].lvMin && (taskFinishOps[i].itemParam.awardItems[j].lvMax == 0 || lv <= taskFinishOps[i].itemParam.awardItems[j].lvMax))))
					{
						count = taskFinishOps[i].itemParam.awardItems[j].itemNum;
						return taskFinishOps[i].itemParam.awardItems[j].itemTemplID;
					}
				}
			}
			return result;
		}

		public List<TaskItemAward> GetItemAwards(int prof, int armNum, int lv = 0)
		{
			List<TaskItemAward> list = new List<TaskItemAward>();
			for (int i = 0; i < taskFinishOps.Count; i++)
			{
				if (taskFinishOps[i].taskOpertaion != ETaskOperation.enumTOItem || taskFinishOps[i].itemParam == null)
				{
					continue;
				}
				for (int j = 0; j < taskFinishOps[i].itemParam.awardItemNum; j++)
				{
					if ((armNum == 0 || list.Count < armNum) && (taskFinishOps[i].itemParam.awardItems[j].prof == prof || taskFinishOps[i].itemParam.awardItems[j].prof == 0) && (lv == 0 || (lv >= taskFinishOps[i].itemParam.awardItems[j].lvMin && (taskFinishOps[i].itemParam.awardItems[j].lvMax == 0 || lv <= taskFinishOps[i].itemParam.awardItems[j].lvMax))))
					{
						TaskItemAward taskItemAward = new TaskItemAward();
						taskItemAward.count = taskFinishOps[i].itemParam.awardItems[j].itemNum;
						taskItemAward.itemId = taskFinishOps[i].itemParam.awardItems[j].itemTemplID;
						list.Add(taskItemAward);
					}
				}
			}
			return list;
		}

		public bool DoNeedClientGetAward()
		{
			return finishType == TaskFinishType.CLIENT;
		}
	}

	public class ActiveTask
	{
		public enum StateFlag
		{
			TS_NONE = 0,
			TS_FINISHED = 1,
			TS_SUCCESS = 2,
			TS_GIVEUP = 4,
			TS_ERR_REPORTED = 8,
			TS_AWARD_NOTIFY_TEAM = 0x10,
			TS_WAITING_FOR_AWARD = 0x20,
			TS_NEED_CREATE_DUNGEON_ON_AWARD = 0x40,
			TS_FAILED_WAIT = 0x80
		}

		public uint taskTID;

		public int taskState;

		public uint quality;

		public uint timeStampReceiveTask;

		public uint timeStampLastIO;

		public uint timeUsedOnLastIO;

		public uint timeLimit;

		public long NPCID;

		public List<uint> finishedSubTargetList = new List<uint>();

		public List<uint> subTargetIDList = new List<uint>();

		public List<long> summonedUniteList = new List<long>();

		public Dictionary<uint, uint> slotNumMap = new Dictionary<uint, uint>();

		public UETask taskTemp;

		public int endTime;

		public ActiveTask(uint taskTID)
		{
			this.taskTID = taskTID;
			taskTemp = UEGlobal.GetTaskMan().GetTaskTempByID(this.taskTID);
		}

		public bool GetTargetProgressDes(ref string des, int index)
		{
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (taskMan != null)
			{
				uint requiredNum = 0u;
				UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(taskTID, index);
				if (taskTargetTemp != null)
				{
					if (taskTargetTemp.IsShowCurProgress(ref requiredNum))
					{
						int num = 0;
						switch (taskTargetTemp.finishMethod)
						{
						case EFinishMethod.enumTMMonster:
						case EFinishMethod.enumTMItem:
						case EFinishMethod.enumTMMine:
						case EFinishMethod.enumTMFinishTask:
						case EFinishMethod.enumTMKillPlayer:
						case EFinishMethod.enumTMWipeOut:
						case EFinishMethod.enumTMInstanceTime:
						case EFinishMethod.enumTMEnhanceEquip:
						case EFinishMethod.enumTMLearnSkillTime:
						case EFinishMethod.enumTMServantLevelUp:
							if (slotNumMap.ContainsKey((uint)index))
							{
								num = (int)slotNumMap[(uint)index];
							}
							break;
						case EFinishMethod.enumTMFightValue:
						{
							UEHostPlayer hostPlayer2 = UEGlobal.GetHostPlayer();
							if (hostPlayer2 != null)
							{
								num = hostPlayer2.FightPower;
							}
							break;
						}
						case EFinishMethod.enumTMAchievementPoint:
						{
							UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
							if (hostPlayer != null)
							{
								num = hostPlayer.Achievement;
							}
							break;
						}
						}
						des = num + "/" + requiredNum;
						return true;
					}
					return false;
				}
			}
			return false;
		}

		public bool IsTaskHelpTransInstance()
		{
			uint index = subTargetIDList[0];
			UETask.TaskTarget taskTarget = taskTemp.taskTargets[(int)index];
			if (taskTarget == null)
			{
				return false;
			}
			if (taskTarget.navConfigTID != 0)
			{
				DATA_TYPE dt;
				DATA_BASE data = UEGlobal.GetDataMan().GetData(taskTarget.navConfigTID, ID_SPACE.ID_SPACE_CONFIG, out dt);
				if (data != null && dt == DATA_TYPE.DT_DYNAMIC_INSTANCE_CONFIG)
				{
					return true;
				}
			}
			return false;
		}

		public int GetFinishedSubtargetCount()
		{
			int num = 0;
			for (int i = 0; i < taskTemp.taskTargets.Count; i++)
			{
				if (IsSubTargetFinished((uint)i))
				{
					num++;
				}
			}
			return num;
		}

		public bool IsNeedGatherMine()
		{
			for (int i = 0; i < subTargetIDList.Count; i++)
			{
				int num = (int)subTargetIDList[i];
				if (num >= taskTemp.taskTargets.Count)
				{
					UELogMan.LogError("sub target index error! index = " + num + " task id = " + taskTemp.taskId);
					continue;
				}
				UETask.TaskTarget taskTarget = taskTemp.taskTargets[(int)subTargetIDList[i]];
				if (taskTarget != null)
				{
					EFinishMethod finishMethod = taskTarget.finishMethod;
					if (finishMethod == EFinishMethod.enumTMMine && taskTarget.targetMineParam != null)
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool IsTaskMonster(uint monsterTID)
		{
			if (taskTemp == null)
			{
				return false;
			}
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (taskMan == null)
			{
				return false;
			}
			for (int i = 0; i < subTargetIDList.Count; i++)
			{
				int index = (int)subTargetIDList[i];
				UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(taskTID, index);
				if (taskTargetTemp != null)
				{
					EFinishMethod finishMethod = taskTargetTemp.finishMethod;
					if (finishMethod == EFinishMethod.enumTMMonster && taskTargetTemp.targetMonParam != null && taskTargetTemp.targetMonParam.IsTaskMonster(monsterTID))
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool IsRenameTask()
		{
			if (taskTemp == null || taskTemp.IsBounty() || taskTemp.IsTreature())
			{
				return false;
			}
			for (int i = 0; i < subTargetIDList.Count; i++)
			{
				int num = (int)subTargetIDList[i];
				if (num >= taskTemp.taskTargets.Count)
				{
					UELogMan.LogError("task temp is not the same with server! id = " + taskTemp.taskId);
					continue;
				}
				UETask.TaskTarget taskTarget = taskTemp.taskTargets[(int)subTargetIDList[i]];
				if (taskTarget != null && taskTarget.finishMethod == EFinishMethod.enumTMRename)
				{
					return true;
				}
			}
			return false;
		}

		public void HandleTaskFailedOperation()
		{
			if (taskTemp != null)
			{
				HandleListOfOperation(taskTemp.taskFailOps, true);
			}
		}

		public void HandleTaskCompleteOperation()
		{
			if (taskTemp != null)
			{
				HandleListOfOperation(taskTemp.taskFinishOps, true);
			}
		}

		public void HandleSubTargetCompleteOperation(int subIndex)
		{
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (taskTemp == null || taskMan == null)
			{
				return;
			}
			UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(taskTID, subIndex);
			if (taskTargetTemp == null)
			{
				return;
			}
			HandleListOfOperation(taskTargetTemp.targetFinishOps, false);
			if (taskTemp.subTargetMode == 1 || GetCurrentScore() >= taskTemp.targetTotalScore)
			{
				UERobot robot = UEGlobal.GetRobot();
				if (robot != null)
				{
					robot.EndForTask(taskTID);
				}
			}
		}

		public void HandleNewTaskOpertation()
		{
			if (taskTemp != null)
			{
				HandleListOfOperation(taskTemp.taskDeliverOps, true);
			}
		}

		private void HandleListOfOperation(List<UETask.TaskOperation> operationList, bool isTaskOperation)
		{
			if (operationList == null)
			{
				return;
			}
			for (int i = 0; i < operationList.Count; i++)
			{
				UETask.TaskOperation taskOperation = operationList[i];
				switch (taskOperation.taskOpertaion)
				{
				case ETaskOperation.enumTOFollowTalk:
				{
					if (taskOperation.followTalkParam == null)
					{
						break;
					}
					UEDialogMan dialogMan = UEGlobal.GetDialogMan();
					if (dialogMan == null)
					{
						break;
					}
					UETalkType uETalkType = UETalkType.NONE;
					uETalkType = (isTaskOperation ? UETalkType.TASK_FINISH : UETalkType.TASK_SUB_TARGET_FINISH);
					if (!dialogMan.ShowTalk(taskOperation.followTalkParam.followTalk, uETalkType, string.Empty) || !isTaskOperation)
					{
						break;
					}
					DATA_TYPE dt;
					TALK_PROC tALK_PROC = UEGlobal.GetDataMan().GetData(taskOperation.followTalkParam.followTalk, ID_SPACE.ID_SPACE_TALK, out dt) as TALK_PROC;
					if (tALK_PROC != null && tALK_PROC.type == TALK_PROC.TalkType.FULL_SCREEN)
					{
						UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
						if (hostTaskMan != null)
						{
							hostTaskMan.canRefreshTaskUI = false;
						}
					}
					break;
				}
				case ETaskOperation.enumTOCameraMove:
					if (taskOperation.cameraParam != null)
					{
						List<string> list = new List<string>();
						for (int num3 = 0; num3 < taskOperation.cameraParam.cameraAniArray.Length; num3++)
						{
							list.Add(UEGlobal.GetDataMan().GetPathByID(taskOperation.cameraParam.cameraAniArray[num3]));
						}
						UECamCtrlMan camCtrlMan = UEGlobal.GetGameRun().CamCtrlMan;
						if (camCtrlMan != null)
						{
							camCtrlMan.PlayCamAnimation(list, null, false, true);
						}
					}
					break;
				case ETaskOperation.enumTOUpgradeLv:
				{
					UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
					int num = 0;
					if (hostPlayer != null)
					{
						num = hostPlayer.ServerStage;
					}
					int num2 = 0;
					ServerProgressConfig serverProgressConfig = UEDataUtil.GetServerProgressConfig();
					if (serverProgressConfig != null && num >= 0 && num < serverProgressConfig.progress.Length)
					{
						num2 = serverProgressConfig.progress[num].exp_bonus_level_max + 1;
					}
					if (hostPlayer.Level < num2)
					{
						string text = string.Format(UEGlobal.GetString("PLAYER_UPGRADE_DESC"), num2);
						UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, UEGlobal.GetString("PLYAER_UPGRADE_TITLE"), (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
						{
							if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
							{
								UEC2SCmd.PlayerPlaying();
							}
						});
					}
					else
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("PLAYER_UPGRADE_LV"));
					}
					break;
				}
				}
			}
		}

		public bool DoesTaskHasState(StateFlag stateFlag)
		{
			return ((uint)taskState & (uint)stateFlag) != 0;
		}

		public void SetSubTargetFinishedState(uint index)
		{
			if (!finishedSubTargetList.Contains(index))
			{
				finishedSubTargetList.Add(index);
			}
			if (taskTemp.subTargetMode == 1)
			{
				subTargetIDList.Clear();
				if (index + 1 < taskTemp.taskTargets.Count)
				{
					subTargetIDList.Add(index + 1);
				}
			}
		}

		public bool IsSubTargetFinished(uint index)
		{
			return finishedSubTargetList.Contains(index);
		}

		private uint GetSubTargetSlotNum(uint index)
		{
			if (slotNumMap.ContainsKey(index))
			{
				return slotNumMap[index];
			}
			return 0u;
		}

		public float GetCurrentScoreProgress()
		{
			float result = 0f;
			if (taskTemp != null)
			{
				result = (float)GetCurrentScore() / (float)taskTemp.targetTotalScore;
			}
			return result;
		}

		public uint GetCurrentScore()
		{
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (taskTemp == null || taskMan == null)
			{
				return 0u;
			}
			uint num = 0u;
			if (taskTemp.subTargetMode == 1)
			{
				if (DoesTaskHasState(StateFlag.TS_SUCCESS))
				{
					return taskTemp.targetTotalScore;
				}
				if (subTargetIDList.Count <= 0)
				{
					return 0u;
				}
				uint num2 = subTargetIDList[0];
				if (taskTemp.taskTargets.Count <= num2)
				{
					UELogMan.LogError("task template is not new!");
					return 0u;
				}
				for (int i = 0; i < num2; i++)
				{
					num += taskTemp.taskTargets[i].score;
				}
			}
			else
			{
				for (int j = 0; j < subTargetIDList.Count; j++)
				{
					uint index = subTargetIDList[j];
					uint subTargetSlotNum = GetSubTargetSlotNum(index);
					UETask.TaskTarget taskTargetTemp = taskMan.GetTaskTargetTemp(taskTID, (int)index);
					if (taskTargetTemp != null)
					{
						switch (taskTargetTemp.finishMethod)
						{
						case EFinishMethod.enumTMMonster:
							if (taskTargetTemp.targetMonParam != null)
							{
								num += subTargetSlotNum / taskTargetTemp.targetMonParam.targetMonNum * taskTargetTemp.score;
							}
							break;
						case EFinishMethod.enumTMItem:
							if (taskTargetTemp.targetItemParam != null)
							{
								num += subTargetSlotNum / taskTargetTemp.targetItemParam.targetItemNum * taskTargetTemp.score;
							}
							break;
						case EFinishMethod.enumTMMine:
							if (taskTargetTemp.targetMineParam != null)
							{
								num += subTargetSlotNum / taskTargetTemp.targetMineParam.targetMineNum * taskTargetTemp.score;
							}
							break;
						case EFinishMethod.enumTMFinishTask:
							if (taskTargetTemp.finishTaskParam != null)
							{
								num += subTargetSlotNum / taskTargetTemp.finishTaskParam.finishTaskTimes * taskTargetTemp.score;
							}
							break;
						case EFinishMethod.enumTMKillPlayer:
							if (taskTargetTemp.killPlayerParam != null)
							{
								num += subTargetSlotNum / taskTargetTemp.killPlayerParam.killPlayerTimes * taskTargetTemp.score;
							}
							break;
						case EFinishMethod.enumTMWipeOut:
							if (taskTargetTemp.wipeOurParam != null)
							{
								num += subTargetSlotNum / taskTargetTemp.wipeOurParam.wipeOutNum * taskTargetTemp.score;
							}
							break;
						case EFinishMethod.enumTMStageVar:
						{
							UEWorld curWorld = UEGlobal.GetCurWorld();
							if (curWorld != null && taskTargetTemp.sceneParam != null)
							{
								int num4 = 0;
								if (curWorld.sceneVarInfo.ContainsKey(taskTargetTemp.sceneParam.key))
								{
									num4 = curWorld.sceneVarInfo[taskTargetTemp.sceneParam.key];
								}
								num += (uint)(num4 / taskTargetTemp.sceneParam.num * (int)taskTargetTemp.score);
							}
							break;
						}
						case EFinishMethod.enumTMAccCharge:
							num += UEMathUtil.FloatToUInt((float)subTargetSlotNum / (float)taskTargetTemp.CumulativeCharge * (float)taskTargetTemp.score);
							break;
						case EFinishMethod.enumTMConsumeVital:
							num += UEMathUtil.FloatToUInt((float)subTargetSlotNum / (float)taskTargetTemp.ConsumeVital * (float)taskTargetTemp.score);
							break;
						case EFinishMethod.enumTMSendFlowers:
							num += UEMathUtil.FloatToUInt((float)subTargetSlotNum / (float)taskTargetTemp.SendFlower * (float)taskTargetTemp.score);
							break;
						default:
						{
							uint num3 = 0u;
							if (IsSubTargetFinished(index))
							{
								num3 = taskTargetTemp.score;
							}
							if (taskTargetTemp.repeat)
							{
								num3 *= subTargetSlotNum;
							}
							num += num3;
							break;
						}
						}
					}
					else
					{
						UELogMan.LogError("task template is not new!");
					}
				}
			}
			return num;
		}

		public bool IsRegionTaskCanBeShown()
		{
			UEWorld curWorld = UEGlobal.GetCurWorld();
			if (taskTemp != null && curWorld != null && taskTemp.IsRegionTask())
			{
				if (!taskTemp.canBeShown)
				{
					return false;
				}
				if (taskTemp.isIgnoreRegionAndMap == 1)
				{
					return true;
				}
				if (curWorld.IsInRegion(taskTemp.regionId))
				{
					return true;
				}
				if (taskTemp.regionTaskShowCheckDCIdxList != null && taskTemp.regionTaskShowCheckDCIdxList.Count > 0)
				{
					UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
					if (hostPlayer != null)
					{
						for (int i = 0; i < taskTemp.regionTaskShowCheckDCIdxList.Count; i++)
						{
							UETask.TaskCond taskCond = taskTemp.taskDeliverConds[taskTemp.regionTaskShowCheckDCIdxList[i]];
							if (taskCond != null && taskCond.zoneParam != null && taskCond.zoneParam.zone.mapID == curWorld.InstanceID && UEMathUtil.MagnitudeH(hostPlayer.GetPos() - taskCond.zoneParam.zone.pos.pos) <= taskCond.zoneParam.zone.radius)
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}
	}

	public class ActiveTaskList
	{
		private List<uint> achievementAwardList = new List<uint>();

		private List<BountyFinishState> bountyFinishState = new List<BountyFinishState>();

		private List<ActiveTask> taskList = new List<ActiveTask>();

		private List<ActiveTask> list = new List<ActiveTask>();

		public List<uint> GetAwardAchievementList()
		{
			return achievementAwardList;
		}

		public void Clear()
		{
			taskList.Clear();
		}

		public void InitAwardTaskData(List<uint> data)
		{
			if (data != null)
			{
				achievementAwardList = data;
			}
		}

		public void AddBountyFinishData(uint taskID, uint quality, uint subTargetIndex)
		{
			BountyFinishState bountyFinishState = new BountyFinishState();
			bountyFinishState.taskID = taskID;
			bountyFinishState.quality = quality;
			bountyFinishState.subTargetIndex = subTargetIndex;
			this.bountyFinishState.Add(bountyFinishState);
		}

		public BountyFinishState GetBountyFinishState(uint taskID)
		{
			for (int i = 0; i < bountyFinishState.Count; i++)
			{
				if (bountyFinishState[i].taskID == taskID)
				{
					return bountyFinishState[i];
				}
			}
			return null;
		}

		public void CleanBountyFinishState(uint taskID)
		{
			for (int i = 0; i < bountyFinishState.Count; i++)
			{
				if (bountyFinishState[i].taskID == taskID)
				{
					bountyFinishState.Remove(bountyFinishState[i]);
					break;
				}
			}
		}

		public bool CanGetAchievementAward(uint achivementID)
		{
			return achievementAwardList.Contains(achivementID);
		}

		public void AddAwardTask(uint taskID)
		{
			if (!achievementAwardList.Contains(taskID))
			{
				achievementAwardList.Add(taskID);
			}
			else
			{
				UELogMan.LogError("add same achievement!");
			}
		}

		public void RemoveAwardTask(uint taskID)
		{
			if (achievementAwardList.Contains(taskID))
			{
				achievementAwardList.Remove(taskID);
			}
		}

		public void AddActiveTask(ActiveTask newTask)
		{
			for (int i = 0; i < taskList.Count; i++)
			{
				if (taskList[i].taskTID == newTask.taskTID)
				{
					UELogMan.LogError("already has the task, tid = " + newTask.taskTID);
					return;
				}
			}
			taskList.Add(newTask);
		}

		public void RemoveActiveTask(ActiveTask newTask)
		{
			taskList.Remove(newTask);
		}

		public ActiveTask GetActiveTaskByID(uint taskID)
		{
			int count = taskList.Count;
			for (int i = 0; i < count; i++)
			{
				ActiveTask activeTask = taskList[i];
				if (activeTask.taskTID == taskID)
				{
					return activeTask;
				}
			}
			return null;
		}

		public ActiveTask GetActiveMainTask()
		{
			int count = taskList.Count;
			for (int i = 0; i < count; i++)
			{
				ActiveTask activeTask = taskList[i];
				if (activeTask.taskTemp != null && activeTask.taskTemp.taskType == TaskType.TASK_KEY && activeTask.taskTemp.canBeShown)
				{
					return activeTask;
				}
			}
			return null;
		}

		public ActiveTask GetActiveRegionTask()
		{
			int count = taskList.Count;
			for (int i = 0; i < count; i++)
			{
				ActiveTask activeTask = taskList[i];
				if (activeTask.taskTemp != null && activeTask.taskTemp.taskType == TaskType.TASK_REGION && activeTask.IsRegionTaskCanBeShown())
				{
					return activeTask;
				}
			}
			return null;
		}

		public ActiveTask GetActiveRegionTask(ReginShowMode showMode)
		{
			int count = taskList.Count;
			for (int i = 0; i < count; i++)
			{
				ActiveTask activeTask = taskList[i];
				if (activeTask.taskTemp.reginShowMode == (int)showMode && activeTask.taskTemp != null && activeTask.taskTemp.taskType == TaskType.TASK_REGION && activeTask.IsRegionTaskCanBeShown())
				{
					return activeTask;
				}
			}
			return null;
		}

		public List<ActiveTask> GetActiveBranchTask()
		{
			list.Clear();
			List<UIDataFeederTask> lstFeederTask = UIDataUtil.GetLstFeederTask();
			if (lstFeederTask == null)
			{
				for (int i = 0; i < taskList.Count; i++)
				{
					if (taskList[i].taskTemp != null && taskList[i].taskTemp.taskType == TaskType.TASK_BRANCH && taskList[i].taskTemp.canBeShown)
					{
						list.Add(taskList[i]);
					}
				}
			}
			else
			{
				for (int j = 0; j < lstFeederTask.Count; j++)
				{
					ActiveTask activeTaskByID = GetActiveTaskByID((uint)lstFeederTask[j].task_id);
					if (activeTaskByID != null)
					{
						list.Add(activeTaskByID);
					}
				}
			}
			return list;
		}

		public bool IsTaskMonster(uint monsterTID)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null)
			{
				return false;
			}
			if (!UEPlayerUtil.IsHostInInstance() && !UEPlayerUtil.IsHostInChaosMazeMap())
			{
				ActiveTask traceBranchTask = hostTaskMan.GetTraceBranchTask();
				if (traceBranchTask != null)
				{
					if (traceBranchTask.IsTaskMonster(monsterTID))
					{
						return true;
					}
				}
				else
				{
					traceBranchTask = GetActiveMainTask();
					if (traceBranchTask != null && traceBranchTask.IsTaskMonster(monsterTID))
					{
						return true;
					}
				}
			}
			ActiveTask activeRegionTask = GetActiveRegionTask();
			if (activeRegionTask != null && activeRegionTask.IsTaskMonster(monsterTID))
			{
				return true;
			}
			ActiveTask traceTask = hostTaskMan.GetTraceTask();
			if (traceTask != null && traceTask.IsTaskMonster(monsterTID))
			{
				return true;
			}
			return false;
		}

		public int GetTaskCountWithSameType(TaskType type)
		{
			if (taskList != null && taskList.Count > 0)
			{
				if (type == TaskType.TASK_TOTAL_BASIC_TYPES)
				{
					return taskList.Count;
				}
				int num = 0;
				for (int i = 0; i < taskList.Count; i++)
				{
					if (taskList[i] != null && taskList[i].taskTemp != null && taskList[i].taskTemp.taskType == type)
					{
						num++;
					}
				}
				return num;
			}
			return 0;
		}
	}

	public class FinishedTaskList
	{
		public const int VERSION_MAGIC = 14125;

		public const int MAX_TASK_FINISHED_COUNT = 8000;

		public const int TASK_FINISHED_LIST_BIT_ORDER_BUF_SIZE = 16000;

		public const int BITSET_DATA_BYTE_NUMBER = 2000;

		public uint taskCount;

		public byte[] bitSet = new byte[2000];

		public void InitData(uint count, byte[] bitSet)
		{
			taskCount = count;
			this.bitSet = bitSet;
		}

		private int GetBitPosByTaskID(uint taskID)
		{
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (taskMan != null)
			{
				if ((int)taskID <= 0 || (int)taskID > 8000)
				{
					return -1;
				}
				return (int)(2 * (taskID - 1));
			}
			return -1;
		}

		private bool GetBitValue(int bitPos)
		{
			if (bitPos < 0 || bitPos >= 16000)
			{
				return false;
			}
			int num = bitPos / 8;
			int num2 = bitPos % 8;
			byte b = (byte)(1 << num2);
			return ((bitSet[num] & b) > 0) ? true : false;
		}

		private void SetBitValue(int bitPos, bool value)
		{
			if (bitPos >= 0 && bitPos < 16000)
			{
				int num = bitPos / 8;
				int num2 = bitPos % 8;
				byte b = (byte)(1 << num2);
				if (value)
				{
					bitSet[num] |= b;
				}
				else
				{
					bitSet[num] = (byte)(bitSet[num] & ~b);
				}
			}
		}

		public bool SetTaskFinish(uint taskID, bool isSuccess)
		{
			int bitPosByTaskID = GetBitPosByTaskID(taskID);
			if (bitPosByTaskID < 0 || bitPosByTaskID > 15998)
			{
				return false;
			}
			if (!GetBitValue(bitPosByTaskID))
			{
				taskCount++;
			}
			SetBitValue(bitPosByTaskID, true);
			SetBitValue(bitPosByTaskID + 1, isSuccess);
			return true;
		}

		public bool RemoveTask(uint taskID)
		{
			int bitPosByTaskID = GetBitPosByTaskID(taskID);
			if (bitPosByTaskID < 0)
			{
				return false;
			}
			if (GetBitValue(bitPosByTaskID))
			{
				taskCount--;
			}
			SetBitValue(bitPosByTaskID, false);
			SetBitValue(bitPosByTaskID + 1, false);
			return true;
		}

		public void RemoveAll()
		{
			taskCount = 0u;
			bitSet = null;
			bitSet = new byte[2000];
		}

		public EFinishState GetState(uint taskID)
		{
			int bitPosByTaskID = GetBitPosByTaskID(taskID);
			if (bitPosByTaskID < 0 || !GetBitValue(bitPosByTaskID))
			{
				return EFinishState.FS_NOT_FINISHED;
			}
			return GetBitValue(bitPosByTaskID + 1) ? EFinishState.FS_FINISH_SUCCESS : EFinishState.FS_FINISH_FAIL;
		}
	}

	public class TaskFinishCounterEntry
	{
		public uint groupID;

		public uint timeStampDeliver;

		public uint timeStampComplete;

		public uint finishCount;

		public uint updateTime;

		public void IncFinishCount(ushort value = 1)
		{
			if ((uint)(-1 - value) > finishCount)
			{
				finishCount += value;
			}
			else
			{
				finishCount = uint.MaxValue;
			}
		}
	}

	public class TaskFinishCounterMap
	{
		public const int VERSION_MAGIC = 992;

		public const int TASK_FINISH_TIME_MAX_LEN = 1700;

		private Dictionary<uint, TaskFinishCounterEntry> innerData = new Dictionary<uint, TaskFinishCounterEntry>();

		public bool IsFull()
		{
			return innerData.Count >= 1700;
		}

		public bool IsValid()
		{
			return innerData.Count <= 1700;
		}

		public void Remove(uint id)
		{
			if (innerData.ContainsKey(id))
			{
				innerData.Remove(id);
			}
		}

		public void RemoveAll()
		{
			innerData.Clear();
		}

		public TaskFinishCounterEntry Search(uint id)
		{
			if (innerData.ContainsKey(id))
			{
				return innerData[id];
			}
			return null;
		}

		public TaskFinishCounterEntry SearchOrCreate(uint id)
		{
			TaskFinishCounterEntry taskFinishCounterEntry = Search(id);
			if (taskFinishCounterEntry == null)
			{
				taskFinishCounterEntry = AddEntry(id, 0u);
			}
			return taskFinishCounterEntry;
		}

		public void AddDeliverTime(uint id, uint time)
		{
			if (!IsFull())
			{
				TaskFinishCounterEntry taskFinishCounterEntry = SearchOrCreate(id);
				taskFinishCounterEntry.groupID = id;
				taskFinishCounterEntry.timeStampDeliver = time;
				taskFinishCounterEntry.finishCount = 0u;
				taskFinishCounterEntry.updateTime = 0u;
			}
		}

		public void AddOrUpdateDeliverTime(uint id, uint time)
		{
			TaskFinishCounterEntry taskFinishCounterEntry = Search(id);
			if (taskFinishCounterEntry != null)
			{
				taskFinishCounterEntry.timeStampDeliver = time;
			}
			else
			{
				AddDeliverTime(id, time);
			}
		}

		public TaskFinishCounterEntry AddEntry(uint id, uint nextUpdateTime)
		{
			if (IsFull())
			{
				return null;
			}
			TaskFinishCounterEntry taskFinishCounterEntry = new TaskFinishCounterEntry();
			taskFinishCounterEntry.groupID = id;
			taskFinishCounterEntry.timeStampDeliver = 0u;
			taskFinishCounterEntry.finishCount = 0u;
			taskFinishCounterEntry.updateTime = nextUpdateTime;
			innerData.Add(id, taskFinishCounterEntry);
			return taskFinishCounterEntry;
		}
	}

	public class BountyFinishState
	{
		public uint taskID;

		public uint subTargetIndex;

		public uint quality;
	}

	public const uint TASK_DATA_VERSION = 101u;

	public const int MAX_KEY_TASK_COUNT = 5;

	public const int MAX_REGION_TASK_COUNT = 20;

	public const int MAX_ACHIEVEMENT_TASK_COUNT = 50;

	public const int MAX_ADVENTURE_TASK_COUNT = 10;

	public const int MAX_BOUNTY_TASK_COUNT = 5;

	public const int MAX_DAILY_TASK_COUNT = 20;

	public const int MAX_ACTIVITY_TASK_COUNT = 30;

	public const int MAX_TREASURE_TASK_COUNT = 1;

	public const int MAX_TASK_COUNT = 150;

	public static int[] task_week_map = new int[7] { 7, 1, 2, 3, 4, 5, 6 };

	public static float GetBountyTaskExpFactor(TaskQuality quality)
	{
		int vipLevel = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
		switch (quality)
		{
		case TaskQuality.D:
			return 1f;
		case TaskQuality.C:
			return 1.445f;
		case TaskQuality.B:
			return 2.088f;
		case TaskQuality.A:
			return 3.017f;
		case TaskQuality.S:
			return 3.71f * UEHostVip.GetExpAddition(UEHostVip.EXP_RATIO.BOUNTY_EXP_RATIO, vipLevel);
		default:
			return 0f;
		}
	}
}
