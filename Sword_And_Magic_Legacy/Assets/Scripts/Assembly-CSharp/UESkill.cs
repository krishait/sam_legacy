using System;
using System.Collections.Generic;
using GNETSKILL;
using UEEngine;

public class UESkill
{
	public enum Buff_Type
	{
		MUST_FAIL = 0,
		MUST_COVER = 1,
		COVER_IF_LONGER = 2,
		COVER_IF_STRONGER = 3,
		INDEPENDENT = 4,
		COMOLUTIVE = 5,
		RESET_TIME = 6
	}

	public enum ENCHANTBAR_TYPE
	{
		NONE = 0,
		PRAY = 1,
		CHARGE = 2,
		CHANNEL = 3
	}

	public class ENCHANTBAR_INFO
	{
		public ENCHANTBAR_TYPE type;

		public ulong performTime;

		public ulong extraTime;

		public byte positivePrg;
	}

	public class PerfusionSKillData
	{
		public int Tid1;

		public int Tid2;

		public int SkillType;

		public int AddonValue;
	}

	protected class SkillSeq
	{
		public int[] learn_pre_level_sq = new int[64];

		public int[] learn_pre_item_sq = new int[64];

		public int[] learn_exp_force_sq = new int[64];

		public int[] learn_exp_money_sq = new int[64];
	}

	private static PerfusionSKillData[] mPerfusionData;

	protected SkillExpTypes.SKILL_ESSENCE mSkillEssence;

	protected SkillExpTypes.SKILL_PROCESS[] mSkillProcess = new SkillExpTypes.SKILL_PROCESS[16];

	protected int mCurProcessIndex = -1;

	protected SkillSeq mSkillSeq;

	protected int mSkillID;

	protected uint mPhase;

	protected int mBaseLevel;

	protected int mAddonLevel;

	protected int mServerMaxLevel;

	protected int mServerOverlayLevel;

	protected string mDesc;

	protected bool mItemSkill;

	protected static Dictionary<int, int> mPerformTimeMap;

	protected float[] mActParam;

	public static PerfusionSKillData[] perfusionData
	{
		get
		{
			if (mPerfusionData == null)
			{
				InitSkillPerfusionData();
			}
			return mPerfusionData;
		}
	}

	public void SetParam(float[] actParam)
	{
		mActParam = actParam;
	}

	public void SetCurrProcessIndex(int currProcessIndex)
	{
		mCurProcessIndex = currProcessIndex;
	}

	public string GetActName(int processIndex = -1)
	{
		SkillExpTypes.SKILL_PROCESS valideProcess = GetValideProcess(processIndex);
		if (valideProcess != null)
		{
			return valideProcess.action.GetName(mActParam);
		}
		return null;
	}

	public int GetActTime(int processIndex = -1)
	{
		SkillExpTypes.SKILL_PROCESS valideProcess = GetValideProcess(processIndex);
		if (valideProcess != null)
		{
			return valideProcess.action.GetActionTime(mActParam);
		}
		return -1;
	}

	public string GetServantActName(int processIndex = -1)
	{
		SkillExpTypes.SKILL_PROCESS valideProcess = GetValideProcess(processIndex);
		if (valideProcess != null)
		{
			return valideProcess.servant_action.GetName(mActParam);
		}
		return null;
	}

	public int GetServantActTime(int processIndex = -1)
	{
		SkillExpTypes.SKILL_PROCESS valideProcess = GetValideProcess(processIndex);
		if (valideProcess != null)
		{
			return valideProcess.servant_action.GetActionTime(mActParam);
		}
		return -1;
	}

	public string GetFollowingActName(int processIndex = -1)
	{
		SkillExpTypes.SKILL_PROCESS valideProcess = GetValideProcess(processIndex);
		if (valideProcess != null)
		{
			return valideProcess.following_action.GetName(mActParam);
		}
		return null;
	}

	public int GetFollowingActTime(int processIndex = -1)
	{
		SkillExpTypes.SKILL_PROCESS valideProcess = GetValideProcess(processIndex);
		if (valideProcess != null)
		{
			return valideProcess.following_action.GetActionTime(mActParam);
		}
		return -1;
	}

	public string GetVictimActName(int processIndex = -1)
	{
		SkillExpTypes.SKILL_PROCESS valideProcess = GetValideProcess(processIndex);
		if (valideProcess != null)
		{
			return valideProcess.victim_action.GetName(mActParam);
		}
		return null;
	}

	public int GetVictimActTime(int processIndex = -1)
	{
		SkillExpTypes.SKILL_PROCESS valideProcess = GetValideProcess(processIndex);
		if (valideProcess != null)
		{
			return valideProcess.victim_action.GetActionTime(mActParam);
		}
		return -1;
	}

	private SkillExpTypes.SKILL_PROCESS GetValideProcess(int processIndex = -1)
	{
		SkillExpTypes.SKILL_PROCESS sKILL_PROCESS = null;
		if (processIndex >= 0)
		{
			return GetProcessByIndex(processIndex);
		}
		return GetCurrProcess();
	}

	public void LevelUp()
	{
		mBaseLevel++;
	}

	public float GetCoolPercent()
	{
		return GetCoolPercent(mSkillID);
	}

	public static float GetCoolPercent(int idSkill)
	{
		UEHostCoolTime uEHostCoolTime = ((UEGlobal.GetHostUser() == null) ? null : UEGlobal.GetHostUser().CoolTimeMan);
		return (uEHostCoolTime == null) ? 0f : uEHostCoolTime.GetSkillCTPercent(idSkill);
	}

	public int GetCoolTime(ref int maxTime)
	{
		return GetCoolTime(mSkillID, ref maxTime);
	}

	public static int GetCoolTime(int idSkill, ref int maxTime)
	{
		maxTime = 0;
		UEHostCoolTime uEHostCoolTime = ((UEGlobal.GetHostUser() == null) ? null : UEGlobal.GetHostUser().CoolTimeMan);
		UEHostCoolTime.CoolTime skillCT = uEHostCoolTime.GetSkillCT(idSkill);
		if (skillCT != null)
		{
			maxTime = skillCT.MaxTime;
			return skillCT.CurTime;
		}
		return 0;
	}

	public bool ReadyToCast()
	{
		if (mSkillEssence == null)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (mSkillEssence.buff_premise != 0 && !hostPlayer.DoHaveBuff(mSkillEssence.buff_premise))
		{
			return false;
		}
		if (mBaseLevel <= 0)
		{
			return false;
		}
		return GetCoolPercent() <= 0f;
	}

	public static bool ReadyToCast(int idSkill)
	{
		UEHostUserSkill hostUserSkill = UEGlobal.GetHostUserSkill();
		if (hostUserSkill != null)
		{
			UESkill skill = hostUserSkill.GetSkill(idSkill);
			if (skill != null)
			{
				return skill.ReadyToCast();
			}
		}
		return false;
	}

	public int GetSkillID()
	{
		return mSkillID;
	}

	public int GetSkillLevel(bool bIncCommon = true)
	{
		if (mItemSkill)
		{
			return mBaseLevel;
		}
		if (mServerOverlayLevel > 0)
		{
			return mServerOverlayLevel;
		}
		int num = mBaseLevel + mAddonLevel;
		if (bIncCommon && UEGlobal.GetHostUser() != null)
		{
			num += UEGlobal.GetHostUser().UserSkillMan.GetCommonLevel();
		}
		if (mServerMaxLevel > 0 && num > mServerMaxLevel)
		{
			num = mServerMaxLevel;
		}
		return num;
	}

	public int GetCommonLevel()
	{
		return (UEGlobal.GetHostUser() != null) ? UEGlobal.GetHostUser().UserSkillMan.GetCommonLevel() : 0;
	}

	public void SetAddonLevel(int iLevel)
	{
		mAddonLevel = iLevel;
	}

	public int GetAddonLevel()
	{
		return mAddonLevel;
	}

	public void AddAddonLevel(int iLevel)
	{
		mAddonLevel += iLevel;
		if (mAddonLevel < 0)
		{
			mAddonLevel = 0;
		}
	}

	public void SetBaseLevel(int iLevel)
	{
		mBaseLevel = iLevel;
	}

	public int GetBaseLevel()
	{
		return mBaseLevel;
	}

	public void SetServerMaxLevel(int iLevel)
	{
		mServerMaxLevel = iLevel;
	}

	public int GetServerMaxLevel()
	{
		return mServerMaxLevel;
	}

	public void SetServerOverlayLevel(int iLevel)
	{
		mServerOverlayLevel = iLevel;
	}

	public int GetServerOverlayLevel()
	{
		return mServerOverlayLevel;
	}

	public void GetDesc(out string desc, out string compDesc, out string name, out string attackType, out string actionName, out string postion, out bool useDetail, out string descDetail)
	{
		GetDesc(mSkillID, mBaseLevel, out desc, out compDesc, out name, out attackType, out actionName, out postion, out useDetail, out descDetail);
	}

	public string GetSkillName()
	{
		return GetSkillName((uint)mSkillID);
	}

	public static string GetSkillName(uint skillID)
	{
		UIDataSkill uIDataSkill = null;
		List<UIDataSkill> lstSkill = UIDataUtil.GetLstSkill();
		for (int i = 0; i < lstSkill.Count; i++)
		{
			if (lstSkill[i].tid == skillID)
			{
				uIDataSkill = lstSkill[i];
				break;
			}
		}
		if (uIDataSkill != null)
		{
			return uIDataSkill.name;
		}
		SkillExpTypes.SKILL_ESSENCE essence = GetEssence((int)skillID);
		if (essence != null)
		{
			return UEGlobal.GetDataMan().GetSkillTextByID(essence.display_name);
		}
		return string.Empty;
	}

	public static void GetDesc(int idSkill, int level, out string useDesc, out string compDesc, out string name, out string attackType, out string actionName, out string postion, out bool useDetail, out string descDetail, bool AllowLevelZero = false)
	{
		level = ((!AllowLevelZero || level != 0) ? Math.Max(1, level) : 0);
		useDesc = string.Empty;
		compDesc = string.Empty;
		name = string.Empty;
		attackType = string.Empty;
		actionName = string.Empty;
		postion = string.Empty;
		useDetail = false;
		descDetail = string.Empty;
		UIDataSkill uIDataSkill = null;
		List<UIDataSkill> lstSkill = UIDataUtil.GetLstSkill();
		for (int i = 0; i < lstSkill.Count; i++)
		{
			if (lstSkill[i].tid == idSkill)
			{
				uIDataSkill = lstSkill[i];
				break;
			}
		}
		if (uIDataSkill == null)
		{
			return;
		}
		name = GetSkillName(uIDataSkill.tid);
		attackType = uIDataSkill.attackType;
		actionName = uIDataSkill.actionName;
		postion = uIDataSkill.postion;
		useDetail = uIDataSkill.useDetail != 0;
		string exp = "0";
		if (uIDataSkill.descNum != null)
		{
			exp = uIDataSkill.descNum.Replace("level", level.ToString());
			exp = exp.Replace("addon", GetPerfusionDataAddonValue(idSkill).ToString());
		}
		string exp2 = "0";
		if (uIDataSkill.compDescNum != null)
		{
			exp2 = uIDataSkill.compDescNum.Replace("level", level.ToString());
		}
		ExpressionTool.ExprResult exprResult = ExpressionTool.Compute(exp);
		ExpressionTool.ExprResult exprResult2 = ExpressionTool.Compute(exp2);
		try
		{
			if (uIDataSkill.resultType == 1)
			{
				useDesc = string.Format(uIDataSkill.useDesc, (int)exprResult.num);
				descDetail = string.Format(uIDataSkill.useDescDetail, (int)exprResult.num);
				compDesc = string.Format(uIDataSkill.compDesc, (int)exprResult2.num);
			}
			else
			{
				useDesc = string.Format(uIDataSkill.useDesc, exprResult.num.ToString("0.##"));
				descDetail = string.Format(uIDataSkill.useDescDetail, exprResult.num.ToString("0.##"));
				compDesc = string.Format(uIDataSkill.compDesc, exprResult2.num.ToString("0.##"));
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Format skill desc error : " + uIDataSkill.useDesc + " or " + uIDataSkill.compDesc + "," + ex.ToString());
		}
	}

	public static void OnPerfusionAllData(UEGSS2CBloodPerfusionInfoAll cmd)
	{
		if (cmd == null)
		{
			return;
		}
		InitSkillPerfusionData();
		PerfusionSKillData[] array = perfusionData;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && cmd.skill_addons.Length > i)
			{
				array[i].AddonValue = cmd.skill_addons[i];
			}
		}
	}

	public static void OnPerfusionData(UEGSS2CBloodPerfusionInfo cmd)
	{
		if (cmd == null || perfusionData == null)
		{
			return;
		}
		PerfusionSKillData[] array = perfusionData;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && cmd.choose_skill_type == array[i].SkillType)
			{
				array[i].AddonValue = cmd.choose_skill_addon;
			}
		}
	}

	private static int GetPerfusionDataAddonValue(int id)
	{
		if (perfusionData == null)
		{
			return 0;
		}
		PerfusionSKillData[] array = perfusionData;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				int tid = array[i].Tid1;
				int tid2 = array[i].Tid2;
				if (id == tid || id == tid2)
				{
					return array[i].AddonValue;
				}
			}
		}
		return 0;
	}

	private static void InitSkillPerfusionData()
	{
		mPerfusionData = new PerfusionSKillData[5];
		for (int i = 0; i < mPerfusionData.Length; i++)
		{
			mPerfusionData[i] = new PerfusionSKillData();
			mPerfusionData[i].Tid1 = 0;
			mPerfusionData[i].Tid2 = 0;
			mPerfusionData[i].SkillType = i;
			mPerfusionData[i].AddonValue = 0;
		}
		UESkillRune[] perfusionSkillData = GetPerfusionSkillData(1);
		UESkillRune[] perfusionSkillData2 = GetPerfusionSkillData(2);
		for (int j = 0; j < mPerfusionData.Length; j++)
		{
			if (perfusionSkillData != null && perfusionSkillData.Length > j && perfusionSkillData[j] != null)
			{
				mPerfusionData[j].Tid1 = perfusionSkillData[j].GetDefaultSkillID();
			}
			else
			{
				mPerfusionData[j].Tid1 = 0;
			}
			if (perfusionSkillData2 != null && perfusionSkillData2.Length > j && perfusionSkillData2[j] != null)
			{
				mPerfusionData[j].Tid2 = perfusionSkillData2[j].GetDefaultSkillID();
			}
			else
			{
				mPerfusionData[j].Tid2 = 0;
			}
		}
	}

	private static UESkillRune[] GetPerfusionSkillData(int branch)
	{
		UESkillRune[] array = new UESkillRune[5];
		for (int i = 0; i < 5; i++)
		{
			int index = i;
			if (i >= 1)
			{
				index = 3 + (i - 1) * 4;
			}
			UESkillRune uESkillRune = ((UEGlobal.GetSkillRuneMan() == null) ? null : UEGlobal.GetSkillRuneMan().GetSkillRune(branch, index));
			if (uESkillRune == null)
			{
				UELogMan.LogError("skillRune == null, _branch == " + branch);
			}
			array[i] = uESkillRune;
		}
		return array;
	}

	public bool IsItemSkill()
	{
		return mItemSkill;
	}

	public void SetItemSkillFlag(bool bItemSkill)
	{
		mItemSkill = bItemSkill;
	}

	public SKILL_TYPE GetSkillType()
	{
		return (SKILL_TYPE)mSkillEssence.type;
	}

	public SKILL_USEMODE GetUseMode()
	{
		return (SKILL_USEMODE)mSkillEssence.use_type;
	}

	public SKILL_SELECT_TYPE GetSelectType()
	{
		return (SKILL_SELECT_TYPE)mSkillEssence.select_target_type;
	}

	public bool IsSubObjCtrlSkill()
	{
		return IsSubObjCtrlSkill(mSkillEssence);
	}

	public bool IsDirSkill()
	{
		return IsDirSkill(mSkillEssence);
	}

	public bool IsSelfPetSkill()
	{
		return IsSelfPetSkill(mSkillEssence);
	}

	public bool InPassiveClass()
	{
		return InPassiveClass((SKILL_TYPE)mSkillEssence.type);
	}

	public bool InPositiveClass()
	{
		return InPositiveClass((SKILL_TYPE)mSkillEssence.type);
	}

	public bool InDamageClass()
	{
		return InDamageClass((SKILL_TYPE)mSkillEssence.type);
	}

	public bool InBlessClass()
	{
		return InBlessClass((SKILL_TYPE)mSkillEssence.type);
	}

	public string GetIconName()
	{
		return UIUtility.GetIconName(mSkillEssence.icon_path);
	}

	public static string GetIconName(uint skillId)
	{
		SkillExpTypes.SKILL_ESSENCE essence = UEGlobal.GetSkillMan().GetEssence(skillId);
		if (essence != null)
		{
			return UIUtility.GetIconName(essence.icon_path);
		}
		return string.Empty;
	}

	public bool IsAutoAttack()
	{
		return IsAutoAttack(mSkillEssence);
	}

	public bool IsImmovable()
	{
		return mSkillEssence.time_type == 0;
	}

	public bool IsInstant()
	{
		return mSkillEssence.time_type == 1;
	}

	public int GetCooldownID()
	{
		return (mSkillEssence.cooldown_id == 0) ? ((int)mSkillEssence.id) : mSkillEssence.cooldown_id;
	}

	public int GetLearnCharLevelReq(int iSkilllLvl)
	{
		return mSkillSeq.learn_pre_level_sq[iSkilllLvl];
	}

	public int GetLearnItemReq(int iSkilllLvl)
	{
		return mSkillSeq.learn_pre_item_sq[iSkilllLvl];
	}

	public int GetLearnCostForce(int iSkilllLvl)
	{
		return mSkillSeq.learn_exp_force_sq[iSkilllLvl];
	}

	public int GetLearnCostMoney(int iSkilllLvl)
	{
		return mSkillSeq.learn_exp_money_sq[iSkilllLvl];
	}

	public float GetCastMaxDist()
	{
		return (float)GetExprNumValueByIndex(mSkillEssence.exp_pray_max_distance);
	}

	public float GetCastTraceDist()
	{
		return (float)GetExprNumValueByIndex(mSkillEssence.exp_pray_pursue_distance);
	}

	public bool CanCastInFight()
	{
		return true;
	}

	public bool CanCastInStun()
	{
		if (mSkillEssence != null && mSkillEssence.ignore_big_control)
		{
			return true;
		}
		return false;
	}

	public bool CanCastInSilence()
	{
		if (mSkillEssence != null && mSkillEssence.ignore_big_control)
		{
			return true;
		}
		return false;
	}

	public SKILL_RANGE_TYPE GetPerformRangeType(int performIndex)
	{
		if (mSkillProcess == null || performIndex < 0 || performIndex >= 16)
		{
			return SKILL_RANGE_TYPE.RANGE_INVALID;
		}
		return GetPerformRangeType(mSkillProcess[performIndex]);
	}

	public static bool CanSkillMove(int idSkill)
	{
		return GetPerformMoveType(idSkill, 0) != SKILLMOVE_TYPE.MOVE_NONE;
	}

	public static SKILLMOVE_TYPE GetPerformMoveType(int idSkill, int performIndex)
	{
		SkillExpTypes.SKILL_PROCESS process = GetProcess(idSkill, performIndex);
		return GetPerformMoveType(process);
	}

	public static SKILLMOVE_TYPE GetPerformMoveType(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return SKILLMOVE_TYPE.MOVE_NONE;
		}
		return (SKILLMOVE_TYPE)process.move_type;
	}

	public static bool IsMoveTypeToMoveDir(SKILLMOVE_TYPE moveType)
	{
		return moveType == SKILLMOVE_TYPE.MOVE_TO_TARGET_POS || moveType == SKILLMOVE_TYPE.MOVE_TO_TARGET_DIR;
	}

	public static SkillMoveStyle GetPerformMoveStyle(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return SkillMoveStyle.NONE;
		}
		return (SkillMoveStyle)process.move_style;
	}

	public static float GetDirMoveAngle(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return 0f;
		}
		return process.move_param;
	}

	public COMBO_RELATION GetComboRelation(ref int nComboMask)
	{
		return COMBO_RELATION.COMBOREL_NOTCARE;
	}

	public SkillExpTypes.SKILL_ESSENCE GetEssence()
	{
		return mSkillEssence;
	}

	public SkillExpTypes.SKILL_PROCESS GetProcessByIndex(int index)
	{
		if (mSkillProcess == null || index < 0 || index >= 16)
		{
			return null;
		}
		return mSkillProcess[index];
	}

	public SkillExpTypes.SKILL_PROCESS GetCurrProcess()
	{
		return GetProcessByIndex(mCurProcessIndex);
	}

	public int GetPerformTime(int index, bool incChargeTime = false)
	{
		if (index < 0 || index >= 16)
		{
			return 0;
		}
		int num = 0;
		if (incChargeTime && index == 0)
		{
			num = GetMaxChargeTime(index);
		}
		uint exp_duration = GetProcessByIndex(index).exp_duration;
		int num2 = (int)GetExprNumValueByIndex(exp_duration);
		return num2 + num;
	}

	public int GetTotalPerformTime()
	{
		int num = 0;
		for (int i = 0; i < 16 && mSkillEssence.process_id[i] >= 0; i++)
		{
			num += GetPerformTime(i);
		}
		return num;
	}

	public int GetMaxChargeTime(int index)
	{
		uint exp_max_charge_time = GetProcessByIndex(index).exp_max_charge_time;
		return (int)GetExprNumValueByIndex(exp_max_charge_time);
	}

	public static UESkill CreateSkill(int id)
	{
		UESkill uESkill = new UESkill();
		if (!InitSkill(uESkill, id))
		{
			uESkill = null;
		}
		return uESkill;
	}

	public static bool IsAutoAttack(int idSkill)
	{
		SkillExpTypes.SKILL_ESSENCE essence = GetEssence(idSkill);
		if (essence == null)
		{
			return false;
		}
		return IsAutoAttack(essence);
	}

	public static bool IsChannelSkill(int idSkill)
	{
		SkillExpTypes.SKILL_ESSENCE essence = GetEssence(idSkill);
		return IsChannelSkill(essence.time_display_type);
	}

	public static string GetBuffIcon(int idBuff)
	{
		return null;
	}

	public static string GetExprByIndex(uint index)
	{
		return UEGlobal.GetSkillExpMan().GetExpression(index);
	}

	public static double GetExprNumValueByIndex(uint index)
	{
		return UEGlobal.GetSkillExpMan().GetNumByID(index);
	}

	public static string GetExprStringValueByIndex(uint index)
	{
		return UEGlobal.GetSkillExpMan().GetStringByID(index);
	}

	public static uint GetProcessID(int idSkill, int performIndex)
	{
		if (performIndex < 0 || performIndex >= 16)
		{
			return 0u;
		}
		SkillExpTypes.SKILL_ESSENCE essence = GetEssence(idSkill);
		if (essence == null)
		{
			return 0u;
		}
		return essence.process_id[performIndex];
	}

	public static float GetPerformFlySpeed(SkillExpTypes.SKILL_PROCESS proc)
	{
		if (proc == null || proc.target_affect_dt != 2)
		{
			return 0f;
		}
		string exprByIndex = GetExprByIndex(proc.exp_target_affect_fs);
		if (exprByIndex == null)
		{
			return 0f;
		}
		return float.Parse(exprByIndex);
	}

	public static bool IsAutoAttack(SkillExpTypes.SKILL_ESSENCE ess)
	{
		if (ess == null)
		{
			return false;
		}
		return IsAutoAttack((SKILL_USEMODE)ess.use_type);
	}

	public static bool IsAutoAttack(SKILL_USEMODE useWay)
	{
		return useWay == SKILL_USEMODE.MODE_AUTO;
	}

	public static bool IsChannelSkill(SKILL_BARSHOW_TYPE time_display_type)
	{
		return time_display_type == SKILL_BARSHOW_TYPE.BAR_SHOW_CHANNEL;
	}

	public static bool IsInstant(SkillExpTypes.SKILL_ESSENCE ess)
	{
		return ess.time_type == 1;
	}

	public bool IsSelectTargetSkill()
	{
		return IsSelectTargetSkill((SKILL_SELECT_TYPE)mSkillEssence.select_target_type);
	}

	public static bool IsSelectTargetSkill(SKILL_SELECT_TYPE attack_type)
	{
		return attack_type == SKILL_SELECT_TYPE.SELECT_TARGET || attack_type == SKILL_SELECT_TYPE.SELECT_TARGET_BEGIN;
	}

	public static bool IsSubObjCtrlSkill(SkillExpTypes.SKILL_ESSENCE ess)
	{
		return ess != null && IsSubObjCtrlSkill((SKILL_SELECT_TYPE)ess.select_target_type);
	}

	public static bool IsSubObjCtrlSkill(SKILL_SELECT_TYPE type)
	{
		return type == SKILL_SELECT_TYPE.SELECT_SUBOBJECT;
	}

	public SKILL_SELECT_TYPE GetAttackType()
	{
		return (SKILL_SELECT_TYPE)mSkillEssence.select_target_type;
	}

	public static bool IsDirSkill(SkillExpTypes.SKILL_ESSENCE ess)
	{
		return ess != null && IsDirSkill((SKILL_SELECT_TYPE)ess.select_target_type);
	}

	public static bool IsDirSkill(SKILL_SELECT_TYPE select_target_type)
	{
		return select_target_type == SKILL_SELECT_TYPE.SELECT_STICK;
	}

	public static bool IsSelfPetSkill(SkillExpTypes.SKILL_ESSENCE ess)
	{
		return ess != null && IsSelfPetSkill((SKILL_SELECT_TYPE)ess.select_target_type);
	}

	public static bool IsSelfPetSkill(SKILL_SELECT_TYPE select_target_type)
	{
		return false;
	}

	public static bool GetPerformForceInfo(SkillExpTypes.SKILL_PROCESS proc, ref PERFORM_FORCE_DIR dir)
	{
		if (proc == null)
		{
			return false;
		}
		string exprByIndex = GetExprByIndex(proc.exp_self_account_data[50]);
		if (exprByIndex == null)
		{
			return false;
		}
		dir = (PERFORM_FORCE_DIR)int.Parse(exprByIndex);
		return true;
	}

	public static bool GetPerformForceInfo(int idSkill, byte idxPerform, ref PERFORM_FORCE_DIR dir)
	{
		SkillExpTypes.SKILL_PROCESS process = GetProcess(idSkill, idxPerform);
		if (process == null)
		{
			return false;
		}
		return GetPerformForceInfo(process, ref dir);
	}

	public static SkillExpTypes.SKILL_ESSENCE GetEssence(int idSkill)
	{
		if (idSkill == 0)
		{
			return null;
		}
		return UEGlobal.GetSkillMan().GetEssence((uint)idSkill);
	}

	public static SkillExpTypes.SKILL_PROCESS GetProcess(int idSkill, int performIndex)
	{
		SkillExpTypes.SKILL_ESSENCE essence = GetEssence(idSkill);
		if (essence == null)
		{
			return null;
		}
		return GetProcess(essence, performIndex);
	}

	public static SkillExpTypes.SKILL_PROCESS GetProcessByID(int idPerform)
	{
		if (idPerform == 0)
		{
			return null;
		}
		return UEGlobal.GetSkillMan().GetProcess((uint)idPerform);
	}

	public static int GetProcessID(SkillExpTypes.SKILL_ESSENCE ess, int performIndex)
	{
		if (ess == null || performIndex < 0 || performIndex >= 16)
		{
			return 0;
		}
		return (int)ess.process_id[performIndex];
	}

	public static SkillExpTypes.SKILL_PROCESS GetProcess(SkillExpTypes.SKILL_ESSENCE ess, int performIndex)
	{
		int processID = GetProcessID(ess, performIndex);
		if (processID == 0)
		{
			return null;
		}
		return GetProcessByID(processID);
	}

	public static bool InPassiveClass(SKILL_TYPE skillType)
	{
		return skillType == SKILL_TYPE.TYPE_PASSIVE;
	}

	public static bool InPositiveClass(SKILL_TYPE skillType)
	{
		return skillType == SKILL_TYPE.TYPE_ATTACK || skillType == SKILL_TYPE.TYPE_BLESS || skillType == SKILL_TYPE.TYPE_CURSE;
	}

	public static bool InDamageClass(SKILL_TYPE skillType)
	{
		return skillType == SKILL_TYPE.TYPE_ATTACK || skillType == SKILL_TYPE.TYPE_CURSE;
	}

	public static bool InBlessClass(SKILL_TYPE skillType)
	{
		return skillType == SKILL_TYPE.TYPE_BLESS;
	}

	public SKILL_DISPLAY_EFFECT GetDislayEffect()
	{
		return SKILL_DISPLAY_EFFECT.SKILL_DISPLAY_EFFECT_NONE;
	}

	public float GetCastMPReq()
	{
		return -1f;
	}

	public PERFORM_CLASS GetPerformClass(int performIndex)
	{
		if (mSkillProcess == null || performIndex < 0 || performIndex >= 16)
		{
			return PERFORM_CLASS.PERFORM_TYPE_INVALID;
		}
		return GetPerformClass(mSkillProcess[performIndex]);
	}

	public static PERFORM_CLASS GetPerformClass(int idSkill, int performIndex)
	{
		return GetPerformClass(GetProcess(idSkill, performIndex));
	}

	public static PERFORM_CLASS GetPerformClass(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return PERFORM_CLASS.PERFORM_TYPE_INVALID;
		}
		return (PERFORM_CLASS)process.type;
	}

	public static int GetPerformJudgeMask(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return 0;
		}
		string exprByIndex = GetExprByIndex(process.exp_self_account_data[11]);
		if (exprByIndex == null)
		{
			return 0;
		}
		return int.Parse(exprByIndex);
	}

	public PERFORM_DAMAGE_TYPE GetPerformDamageType(int performIndex)
	{
		if (mSkillProcess == null || performIndex < 0 || performIndex >= 16)
		{
			return PERFORM_DAMAGE_TYPE.DAMAGE_NONE;
		}
		return GetPerformDamageType(mSkillProcess[performIndex]);
	}

	public static PERFORM_DAMAGE_TYPE GetPerformDamageType(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return PERFORM_DAMAGE_TYPE.DAMAGE_NONE;
		}
		return (PERFORM_DAMAGE_TYPE)process.damage_type;
	}

	public bool CaperformCancel(int performIndex)
	{
		if (mSkillProcess == null || performIndex < 0 || performIndex >= 16)
		{
			return false;
		}
		return CaperformCancel(mSkillProcess[performIndex]);
	}

	public static bool CaperformCancel(int idSkill, int performIndex)
	{
		SkillExpTypes.SKILL_PROCESS process = GetProcess(idSkill, performIndex);
		if (process == null)
		{
			return false;
		}
		return CaperformCancel(process);
	}

	public static bool CaperformCancel(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return true;
		}
		string exprByIndex = GetExprByIndex(process.exp_self_account_data[53]);
		if (exprByIndex == null)
		{
			return true;
		}
		return (int.Parse(exprByIndex) != 0) ? true : false;
	}

	public bool IsChargeSkill(ref byte chargePerform)
	{
		for (byte b = 0; b < 2; b++)
		{
			SkillExpTypes.SKILL_PROCESS sKILL_PROCESS = mSkillProcess[b];
			if (sKILL_PROCESS == null)
			{
				return false;
			}
			if (IsChargePerform((PERFORM_CLASS)sKILL_PROCESS.type))
			{
				chargePerform = b;
				return true;
			}
		}
		return false;
	}

	public static bool IsChargeSkill(int idSkill, ref byte chargePerform)
	{
		return IsChargeSkill(GetEssence(idSkill), ref chargePerform);
	}

	public static bool IsChargeSkill(SkillExpTypes.SKILL_ESSENCE ess, ref byte chargePerform)
	{
		if (ess == null)
		{
			return false;
		}
		for (byte b = 0; b < 2; b++)
		{
			SkillExpTypes.SKILL_PROCESS process = GetProcess(ess, b);
			if (process == null)
			{
				return false;
			}
			if (IsChargePerform((PERFORM_CLASS)process.type))
			{
				chargePerform = b;
				return true;
			}
		}
		return false;
	}

	public static bool IsChargePerform(PERFORM_CLASS performType)
	{
		return performType == PERFORM_CLASS.PERFORM_TYPE_CHARGE;
	}

	public static bool IsCyclePerform(int idSkill, byte perform)
	{
		SkillExpTypes.SKILL_PROCESS process = GetProcess(idSkill, perform);
		if (process == null)
		{
			return false;
		}
		return IsCyclePerform((PERFORM_CLASS)process.type);
	}

	public static bool IsCyclePerform(PERFORM_CLASS performType)
	{
		return performType == PERFORM_CLASS.PERFORM_TYPE_CYCLE;
	}

	public bool IsShowEnchantBar(int performIndex, ref ENCHANTBAR_INFO info)
	{
		if (mSkillProcess == null || performIndex < 0 || performIndex >= 16)
		{
			return false;
		}
		SkillExpTypes.SKILL_PROCESS sKILL_PROCESS = mSkillProcess[performIndex];
		if (sKILL_PROCESS == null)
		{
			return false;
		}
		PERFORM_CLASS type = (PERFORM_CLASS)sKILL_PROCESS.type;
		ENCHANTBAR_TYPE type2 = ((info != null) ? info.type : ENCHANTBAR_TYPE.NONE);
		bool flag = IsShowEnchantBar(type, ref type2);
		if (flag && info != null)
		{
			info.performTime = (ulong)GetPerformTime(performIndex);
			info.extraTime = (ulong)(int)((info.type == ENCHANTBAR_TYPE.CHARGE) ? ((uint)GetMaxChargeTime(performIndex)) : 0u);
		}
		return flag;
	}

	public static bool IsShowEnchantBar(int idSkill, int performIndex)
	{
		SkillExpTypes.SKILL_PROCESS process = GetProcess(idSkill, performIndex);
		if (process == null)
		{
			return false;
		}
		ENCHANTBAR_TYPE type = ENCHANTBAR_TYPE.NONE;
		return IsShowEnchantBar(process, ref type);
	}

	public static bool IsShowEnchantBar(SkillExpTypes.SKILL_PROCESS process, ref ENCHANTBAR_TYPE type)
	{
		return process != null && IsShowEnchantBar((PERFORM_CLASS)process.type, ref type);
	}

	public static bool IsShowEnchantBar(PERFORM_CLASS performType, ref ENCHANTBAR_TYPE type)
	{
		switch (performType)
		{
		case PERFORM_CLASS.PERFORM_TYPE_PRAY:
			type = ENCHANTBAR_TYPE.PRAY;
			return true;
		case PERFORM_CLASS.PERFORM_TYPE_CHARGE:
			type = ENCHANTBAR_TYPE.CHARGE;
			return true;
		default:
			return false;
		}
	}

	public static int GetPerformSplits(int idPerform)
	{
		if (idPerform == 0)
		{
			return 0;
		}
		SkillExpTypes.SKILL_PROCESS processByID = GetProcessByID(idPerform);
		if (processByID == null)
		{
			return 0;
		}
		return GetPerformSplits(processByID);
	}

	public static int GetPerformSplits(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return 0;
		}
		string exprByIndex = GetExprByIndex(process.exp_self_account_data[8]);
		if (exprByIndex == null)
		{
			return 0;
		}
		return int.Parse(exprByIndex);
	}

	public static SKILL_RANGE_TYPE GetPerformRangeType(SkillExpTypes.SKILL_PROCESS proc)
	{
		return (proc == null) ? SKILL_RANGE_TYPE.RANGE_INVALID : ((SKILL_RANGE_TYPE)proc.range_type);
	}

	public static bool IsPerformRangeSingleObj(SKILL_RANGE_TYPE range)
	{
		return range == SKILL_RANGE_TYPE.RANGE_TARGET_POINT || range == SKILL_RANGE_TYPE.RANGE_SELF_POINT || range == SKILL_RANGE_TYPE.RANGE_OWNER;
	}

	public static bool CanAddComboNumber(int curMask, int nextMask)
	{
		bool result = false;
		if ((curMask & 1) != 0 && (nextMask & 0x12) != 0)
		{
			result = true;
		}
		if ((curMask & 2) != 0 && (nextMask & 0x14) != 0)
		{
			result = true;
		}
		if ((curMask & 4) != 0 && (nextMask & 0x18) != 0)
		{
			result = true;
		}
		if ((curMask & 8) != 0 && (nextMask & 0x10) != 0)
		{
			result = true;
		}
		return result;
	}

	public AIM_MASK GetPerformAimMask(int perform)
	{
		if (mSkillProcess == null || perform < 0 || perform >= 16)
		{
			return AIM_MASK.AIMMASK_COMMON;
		}
		return GetPerformAimMask(mSkillProcess[perform]);
	}

	public static AIM_MASK GetPerformAimMask(int idSkill, int perform)
	{
		SkillExpTypes.SKILL_PROCESS process = GetProcess(idSkill, perform);
		if (process == null)
		{
			return AIM_MASK.AIMMASK_COMMON;
		}
		return GetPerformAimMask(process);
	}

	public static AIM_MASK GetPerformAimMask(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return AIM_MASK.AIMMASK_COMMON;
		}
		string exprByIndex = GetExprByIndex(process.exp_self_account_data[11]);
		if (exprByIndex == null)
		{
			return AIM_MASK.AIMMASK_COMMON;
		}
		return (AIM_MASK)int.Parse(exprByIndex);
	}

	public void CalcSeqValue(List<int> seq, int idSeq)
	{
		seq.Clear();
		string exprByIndex = GetExprByIndex((uint)idSeq);
		if (exprByIndex != null)
		{
			string text = exprByIndex;
			string[] array = text.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				seq.Add(int.Parse(array[i]));
			}
		}
	}

	public bool RefreshEssence()
	{
		int id = mSkillID;
		int num = mBaseLevel;
		return InitSkill(this, id);
	}

	public static void RecordPerformTime(int idPerform, int perfTime)
	{
		if (idPerform != 0)
		{
			mPerformTimeMap[idPerform] = perfTime;
		}
	}

	public static int GetPerformTimeFromMap(int idPerform, bool forceGet = true)
	{
		int value;
		if (mPerformTimeMap.TryGetValue(idPerform, out value))
		{
			return value;
		}
		if (forceGet)
		{
			return ForceGetPerformTime(GetProcessByID(idPerform));
		}
		return 0;
	}

	public static int GetCoolTime(int idSkill)
	{
		SkillExpTypes.SKILL_ESSENCE essence = GetEssence(idSkill);
		if (essence != null)
		{
			string exprByIndex = GetExprByIndex(essence.exp_cooldown_time);
			if (exprByIndex != null)
			{
				return int.Parse(exprByIndex);
			}
		}
		return 0;
	}

	public bool IsPerformHasWeakness_ByIndex(int idxPerform)
	{
		SkillExpTypes.SKILL_PROCESS processByIndex = GetProcessByIndex(idxPerform);
		return IsPerformHasWeakness(processByIndex);
	}

	public static bool IsPerformHasWeakness(int idPerform)
	{
		SkillExpTypes.SKILL_PROCESS processByID = GetProcessByID(idPerform);
		return IsPerformHasWeakness(processByID);
	}

	public static bool IsPerformHasWeakness(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return false;
		}
		string exprByIndex = GetExprByIndex(process.exp_self_account_data[18]);
		if (exprByIndex == null)
		{
			return false;
		}
		int num = int.Parse(exprByIndex);
		return num != 0;
	}

	public static SkillMoveType GetSkillMoveType(SkillExpTypes.SKILL_ESSENCE ess)
	{
		return (SkillMoveType)ess.move_type;
	}

	protected static int ForceGetPerformTime(SkillExpTypes.SKILL_PROCESS process)
	{
		if (process == null)
		{
			return 0;
		}
		string exprByIndex = GetExprByIndex(process.exp_duration);
		if (exprByIndex == null)
		{
			return 0;
		}
		return int.Parse(exprByIndex);
	}

	protected static bool InitSkill(UESkill skill, int id)
	{
		SkillsMan skillMan = UEGlobal.GetSkillMan();
		SkillExpTypes.SKILL_ESSENCE essence = skillMan.GetEssence((uint)id);
		if (essence == null)
		{
			return false;
		}
		for (int i = 0; i < skill.mSkillProcess.Length && essence.process_id[i] != 0; i++)
		{
			SkillExpTypes.SKILL_PROCESS process = skillMan.GetProcess(essence.process_id[i]);
			if (process != null)
			{
				skill.mSkillProcess[i] = process;
			}
		}
		skill.mSkillEssence = essence;
		skill.mSkillID = id;
		return true;
	}

	public bool IsSkillChangeSelfPos()
	{
		if (mSkillProcess == null)
		{
			return false;
		}
		for (int i = 0; i < mSkillProcess.Length; i++)
		{
			SkillExpTypes.SKILL_PROCESS sKILL_PROCESS = mSkillProcess[i];
			if (sKILL_PROCESS != null && sKILL_PROCESS.move_type != 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsSkillHasMoveByType(SKILLMOVE_TYPE type)
	{
		if (mSkillProcess == null)
		{
			return false;
		}
		for (int i = 0; i < mSkillProcess.Length; i++)
		{
			SkillExpTypes.SKILL_PROCESS sKILL_PROCESS = mSkillProcess[i];
			if (sKILL_PROCESS != null && sKILL_PROCESS.move_type == (int)type)
			{
				return true;
			}
		}
		return false;
	}

	public static SkillExpTypes.SKILL_PROCESS GetSubObjProcessByID(int idPerform)
	{
		if (idPerform == 0)
		{
			return null;
		}
		SkillExpTypes.SKILL_PROCESS process = UEGlobal.GetSkillMan().GetProcess((uint)idPerform);
		if (process != null && GetPerformClass(process) == PERFORM_CLASS.PERFORM_TYPE_SUBOBJ)
		{
			return process;
		}
		return null;
	}

	public static int GetSkillLevelMax(uint skillId)
	{
		SkillExpTypes.SKILL_ESSENCE essence = UEGlobal.GetSkillMan().GetEssence(skillId);
		if (essence != null)
		{
			return essence.level_max;
		}
		return -1;
	}
}
