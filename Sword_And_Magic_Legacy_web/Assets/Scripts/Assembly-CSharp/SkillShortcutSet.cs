using System.Collections.Generic;

public class SkillShortcutSet
{
	public int id;

	public Dictionary<int, SkillMacro> skillMacroDic = new Dictionary<int, SkillMacro>();

	public SkillMacro GetSkillMacro(int btnID)
	{
		SkillMacro value;
		if (skillMacroDic.TryGetValue(btnID, out value))
		{
			return value;
		}
		return null;
	}
}
