using System.Collections.Generic;
using UEEngine;

public class UEHostUserSkill
{
	private Dictionary<int, UESkill> mLearnedSkillDic = new Dictionary<int, UESkill>();

	public void InitSkillMap(UEGSS2CHostSkillData.SkillData[] data)
	{
		mLearnedSkillDic.Clear();
		for (int i = 0; i < data.Length; i++)
		{
			if (mLearnedSkillDic.ContainsKey(data[i].idSkill))
			{
				UELogMan.LogError("contains the same skill, id = " + data[i].idSkill);
			}
			else
			{
				AddSkill(data[i].idSkill, data[i].level);
			}
		}
	}

	public void OnHostLearnSkill(ushort idSkill, byte level)
	{
		AddSkill(idSkill, level);
	}

	public UESkill GetPositiveSkillByID(int id)
	{
		if (id == 0)
		{
			return null;
		}
		UESkill skill = GetSkill(id);
		if (skill != null && skill.InPositiveClass())
		{
			return skill;
		}
		return null;
	}

	public int GetCommonLevel()
	{
		return 0;
	}

	public UESkill GetSkill(int id)
	{
		UESkill value = null;
		mLearnedSkillDic.TryGetValue(id, out value);
		return value;
	}

	public bool ApplySkillShortcut(int idSkill, bool showHint)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (hostPlayer.MountID != 0)
		{
			UEHostUser hostUser = UEGlobal.GetHostUser();
			if (hostUser != null)
			{
				hostUser.HostMount.RequestMount(0, (int)hostPlayer.MountID);
				hostPlayer.skillToCast = idSkill;
				UELogMan.LogError("Mount Off-------Cast Skill");
			}
			else
			{
				hostPlayer.skillHandeler.CastSkill(idSkill, false, 0, showHint);
			}
		}
		else
		{
			hostPlayer.skillHandeler.CastSkill(idSkill, false, 0, showHint);
		}
		return true;
	}

	public int GetSkillLevel(int id)
	{
		UESkill skill = GetSkill(id);
		if (skill != null)
		{
			return skill.GetBaseLevel();
		}
		return 0;
	}

	private void AddSkill(int idSkill, byte level)
	{
		if (mLearnedSkillDic == null)
		{
			return;
		}
		if (level > 0)
		{
			if (mLearnedSkillDic.ContainsKey(idSkill))
			{
				UESkill value = null;
				mLearnedSkillDic.TryGetValue(idSkill, out value);
				if (value != null)
				{
					value.SetBaseLevel(level);
				}
			}
			else
			{
				UESkill uESkill = UESkill.CreateSkill(idSkill);
				if (uESkill != null)
				{
					uESkill.SetBaseLevel(level);
					mLearnedSkillDic.Add(idSkill, uESkill);
				}
				else
				{
					UELogMan.LogError("can not create skill, id = " + idSkill);
				}
			}
		}
		else if (mLearnedSkillDic.ContainsKey(idSkill))
		{
			mLearnedSkillDic.Remove(idSkill);
		}
	}
}
