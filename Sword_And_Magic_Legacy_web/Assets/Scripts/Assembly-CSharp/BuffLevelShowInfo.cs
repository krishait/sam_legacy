using System.Collections.Generic;

public class BuffLevelShowInfo
{
	public class ProfessionBranch
	{
		public int profession;

		public int branch;
	}

	public int levelBuffId;

	public int maxBuffId;

	public List<ProfessionBranch> proBranchList = new List<ProfessionBranch>();

	public string levelEffectPath;

	public string MaxEffectPath;

	public string btnEffectPath;

	public void AddProfBranch(int prof, int branch)
	{
		ProfessionBranch professionBranch = new ProfessionBranch();
		professionBranch.profession = prof;
		professionBranch.branch = branch;
		proBranchList.Add(professionBranch);
	}
}
