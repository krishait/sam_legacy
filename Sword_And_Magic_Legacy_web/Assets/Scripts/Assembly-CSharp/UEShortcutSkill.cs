using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEShortcutSkill : UEShortcut
{
	protected Dictionary<int, ShortcutCellData> mShortcutCellDic;

	protected int mSkillID;

	public UEShortcutSkill()
	{
		mShortcutCellDic = new Dictionary<int, ShortcutCellData>();
	}

	public Dictionary<int, ShortcutCellData> GetShortcutCellDic()
	{
		return mShortcutCellDic;
	}

	public virtual int GetSlot()
	{
		return -1;
	}

	public UESkill GetSkill()
	{
		if (mSkillID <= 0)
		{
			return null;
		}
		return (UEGlobal.GetHostUserSkill() == null) ? null : UEGlobal.GetHostUserSkill().GetSkill(mSkillID);
	}

	public override bool Execute(bool showHint = false, bool byHost = true)
	{
		base.Execute(showHint, byHost);
		UESkill skill = GetSkill();
		if (skill == null)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.InQTEState)
		{
			return false;
		}
		byte chargePerform = 0;
		if (skill.IsChargeSkill(ref chargePerform) && hostPlayer.IsCastingSkill((uint)skill.GetSkillID()))
		{
			if (!byHost)
			{
				UEC2SCmd.CmdStopCharge((ushort)skill.GetSkillID());
			}
			return true;
		}
		return ExecuteSkill(skill, showHint);
	}

	public bool ExecuteSkill(UESkill skill, bool showHint)
	{
		if (skill == null)
		{
			return false;
		}
		ShortcutCellData value = null;
		mShortcutCellDic.TryGetValue(skill.GetSkillID(), out value);
		if (value == null)
		{
			return false;
		}
		if (UETimeUtil.GetMilliSecond() - value.lastStartTime < 350)
		{
			return false;
		}
		if (skill.GetBaseLevel() <= 0)
		{
			UELogMan.LogError("Execute skill error, skill.level == " + skill.GetBaseLevel());
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		bool flag = false;
		return UEGlobal.ApplySkillShortcut(skill.GetSkillID(), showHint);
	}

	public override bool ExecuteRelease()
	{
		base.ExecuteRelease();
		UESkill skill = GetSkill();
		if (skill == null)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		byte chargePerform = 0;
		if (skill.IsChargeSkill(ref chargePerform))
		{
			UEC2SCmd.CmdStopCharge((ushort)skill.GetSkillID());
		}
		return true;
	}

	public bool SetShortcutTime(int idskill, bool start)
	{
		if (mShortcutCellDic == null)
		{
			return false;
		}
		List<int> list = new List<int>(mShortcutCellDic.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			ShortcutCellData value = null;
			mShortcutCellDic.TryGetValue(list[i], out value);
			if (value != null && (value.baseData == null || (value.baseData != null && value.baseData.skillId == idskill)))
			{
				if (start)
				{
					value.lastStartTime = UETimeUtil.GetMilliSecond();
				}
				else
				{
					value.lastStopTime = UETimeUtil.GetMilliSecond();
				}
				value.isCasting = start;
				return true;
			}
		}
		return false;
	}

	public bool IsContainSkill(int skillId)
	{
		bool result = false;
		Dictionary<int, ShortcutCellData>.Enumerator enumerator = mShortcutCellDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.baseData.skillId == skillId)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool IsEndSkill(int skillId)
	{
		if (!mShortcutCellDic.ContainsKey(skillId))
		{
			return false;
		}
		bool result = true;
		Dictionary<int, ShortcutCellData>.Enumerator enumerator = mShortcutCellDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.baseData.premiseSkillId == skillId)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public float GetUseSkillLimitedTimeScale(int idskill)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().IsCastingSkill((uint)idskill))
		{
			return 1f;
		}
		if (mShortcutCellDic == null)
		{
			return 0f;
		}
		ShortcutCellData value = null;
		mShortcutCellDic.TryGetValue(idskill, out value);
		if (value == null)
		{
			return 0f;
		}
		if (value.baseData != null && value.baseData.premiseSkillId > 0)
		{
			ShortcutCellData value2 = null;
			mShortcutCellDic.TryGetValue(value.baseData.premiseSkillId, out value2);
			if (value2 == null)
			{
				return 0f;
			}
			if (value2.lastStopTime == 0)
			{
				return 0f;
			}
			float value3 = 1f - (float)(UETimeUtil.GetMilliSecond() - value2.lastStopTime) / (float)value.baseData.premiseSkillActiveTime;
			return Mathf.Clamp01(value3);
		}
		return 0f;
	}

	public virtual bool IsCurrentSkillDefault()
	{
		return true;
	}

	public virtual int GetUnlockLevel()
	{
		return 1;
	}

	public int GetSkillID()
	{
		return mSkillID;
	}
}
