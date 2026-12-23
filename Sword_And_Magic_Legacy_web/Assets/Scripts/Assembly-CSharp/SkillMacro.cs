using System.Collections.Generic;

public class SkillMacro
{
	public int btnId;

	public Dictionary<int, RuneSkill> runeSkillDic = new Dictionary<int, RuneSkill>();

	public RuneSkill GetRuneSkill(int runePos)
	{
		RuneSkill value;
		if (runeSkillDic.TryGetValue(runePos, out value))
		{
			return value;
		}
		return null;
	}
}
