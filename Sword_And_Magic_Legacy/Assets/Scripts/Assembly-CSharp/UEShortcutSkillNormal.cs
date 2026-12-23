using System.Collections.Generic;
using UEEngine;

public class UEShortcutSkillNormal : UEShortcutSkill
{
	private SkillMacro mMacroData;

	public int DefaultSkillID;

	private List<ShortcutCellData> mCandidateList = new List<ShortcutCellData>();

	public override int GetSlot()
	{
		return mMacroData.btnId;
	}

	public int GetDefaultSkillID()
	{
		return DefaultSkillID;
	}

	public void Init(SkillMacro macroData)
	{
		mMacroData = macroData;
		ChangeRune();
	}

	public void ChangeRune()
	{
		if (UEGlobal.GetSkillRuneMan() == null)
		{
			return;
		}
		int activedRunePos = UEGlobal.GetSkillRuneMan().GetActivedRunePos(mMacroData.btnId);
		RuneSkill value;
		if (mMacroData.runeSkillDic.TryGetValue(activedRunePos, out value))
		{
			mShortcutCellDic.Clear();
			DefaultSkillID = value.defaultSkillId;
			if (value.skillCellList != null)
			{
				for (int i = 0; i < value.skillCellList.Count; i++)
				{
					ShortcutCellData shortcutCellData = new ShortcutCellData();
					shortcutCellData.baseData = value.skillCellList[i];
					shortcutCellData.lastStopTime = 0u;
					mShortcutCellDic.Add(shortcutCellData.baseData.skillId, shortcutCellData);
				}
			}
		}
		else
		{
			UELogMan.LogError("Shortcut Init Error, activedRunePos = " + activedRunePos);
		}
	}

	public override void Tick()
	{
		base.Tick();
		uint milliSecond = UETimeUtil.GetMilliSecond();
		UEHostUserSkill hostUserSkill = UEGlobal.GetHostUserSkill();
		if (hostUserSkill == null)
		{
			return;
		}
		Dictionary<int, ShortcutCellData>.Enumerator enumerator = mShortcutCellDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			ShortcutCellData value = enumerator.Current.Value;
			if (!UESkill.ReadyToCast(value.baseData.skillId))
			{
				continue;
			}
			if (value.baseData.premiseSkillId > 0)
			{
				ShortcutCellData value2 = null;
				mShortcutCellDic.TryGetValue(value.baseData.premiseSkillId, out value2);
				if (value2 == null || value2.lastStartTime == 0 || milliSecond - value2.lastStartTime > value.baseData.premiseSkillActiveTime)
				{
					continue;
				}
			}
			mCandidateList.Add(value);
		}
		int num = -1;
		if (mCandidateList.Count <= 0)
		{
			num = DefaultSkillID;
		}
		else if (mCandidateList.Count == 1)
		{
			num = mCandidateList[0].baseData.skillId;
		}
		else
		{
			int num2 = 0;
			for (int i = 0; i < mCandidateList.Count; i++)
			{
				if (mCandidateList[i].baseData.priority > num2)
				{
					num = mCandidateList[i].baseData.skillId;
					num2 = mCandidateList[i].baseData.priority;
				}
			}
		}
		if (mSkillID != num)
		{
			mSkillID = num;
		}
		mCandidateList.Clear();
	}

	public override bool IsCurrentSkillDefault()
	{
		if (mSkillID == DefaultSkillID)
		{
			return true;
		}
		return false;
	}

	public override int GetUnlockLevel()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return base.GetUnlockLevel();
		}
		return UESkillUtility.GetUnlockLevel(DefaultSkillID);
	}
}
