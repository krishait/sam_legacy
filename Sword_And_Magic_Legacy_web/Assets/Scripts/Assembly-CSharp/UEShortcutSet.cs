public class UEShortcutSet
{
	private UEShortcutSkill[] mArrayShortCuts;

	public bool Init(int size)
	{
		mArrayShortCuts = new UEShortcutSkill[size];
		return true;
	}

	public void Tick()
	{
		for (int i = 0; i < mArrayShortCuts.Length; i++)
		{
			if (mArrayShortCuts[i] != null)
			{
				mArrayShortCuts[i].Tick();
			}
		}
	}

	public bool CreateSkillShortcut(int slot, SkillShortcutSet skillShortcut)
	{
		if (skillShortcut == null)
		{
			return false;
		}
		SkillMacro value = null;
		skillShortcut.skillMacroDic.TryGetValue(slot, out value);
		if (value == null)
		{
			return false;
		}
		UEShortcutSkillNormal uEShortcutSkillNormal = new UEShortcutSkillNormal();
		uEShortcutSkillNormal.Init(value);
		SetShortcut(slot, uEShortcutSkillNormal);
		return true;
	}

	public UEShortcut GetShortcut(int slot, bool remove = false)
	{
		if (slot < 0 || slot >= mArrayShortCuts.Length)
		{
			return null;
		}
		UEShortcut result = mArrayShortCuts[slot];
		if (remove)
		{
			mArrayShortCuts[slot] = null;
		}
		return result;
	}

	public void SetShortcut(int slot, UEShortcutSkill shortcut)
	{
		if (slot >= 0 && slot < mArrayShortCuts.Length)
		{
			mArrayShortCuts[slot] = shortcut;
		}
	}

	public void RemoveAllShortcuts()
	{
		for (int i = 0; i < mArrayShortCuts.Length; i++)
		{
			mArrayShortCuts[i] = null;
		}
	}

	public int GetShortcutNum()
	{
		return mArrayShortCuts.Length;
	}

	public bool SetShortcutTime(int idskill, bool start)
	{
		if (mArrayShortCuts == null)
		{
			return false;
		}
		for (int i = 0; i < mArrayShortCuts.Length; i++)
		{
			UEShortcutSkill uEShortcutSkill = mArrayShortCuts[i];
			if (uEShortcutSkill != null && uEShortcutSkill.SetShortcutTime(idskill, start))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateInvalidSkill(UESkill skill)
	{
		for (int i = 0; i < mArrayShortCuts.Length; i++)
		{
			UEShortcutSkill uEShortcutSkill = mArrayShortCuts[i];
			if (uEShortcutSkill != null)
			{
				UESkill skill2 = uEShortcutSkill.GetSkill();
				if (skill2 != null && skill2.GetSkillID() != skill.GetSkillID())
				{
				}
			}
		}
	}

	public UEShortcut GetShortCutBySkill(int skillId)
	{
		UEShortcut result = null;
		for (int i = 0; i < mArrayShortCuts.Length; i++)
		{
			if (mArrayShortCuts[i].IsContainSkill(skillId))
			{
				result = mArrayShortCuts[i];
				break;
			}
		}
		return result;
	}
}
