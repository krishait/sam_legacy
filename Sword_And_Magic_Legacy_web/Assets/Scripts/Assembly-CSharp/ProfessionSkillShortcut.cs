using System.Collections.Generic;

public class ProfessionSkillShortcut
{
	public int professionId;

	public string name;

	public Dictionary<int, ProfessionBranch> shortCuts = new Dictionary<int, ProfessionBranch>();
}
