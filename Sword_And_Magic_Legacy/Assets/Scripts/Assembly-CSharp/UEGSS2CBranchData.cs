using GNET.Common;

public class UEGSS2CBranchData : UEGSCmd
{
	public class SkillPair
	{
		public ushort skill_id;

		public byte base_level;
	}

	public byte branch;

	public ushort skill_count;

	public SkillPair[] skill_pairs;

	public ushort[] active_rune_skill = new ushort[4];

	public UEGSS2CBranchData()
		: base(123)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		branch = os.unmarshal_byte();
		skill_count = os.unmarshal_ushort();
		skill_pairs = new SkillPair[skill_count];
		for (int i = 0; i < skill_pairs.Length; i++)
		{
			skill_pairs[i] = new SkillPair();
			skill_pairs[i].skill_id = os.unmarshal_ushort();
			skill_pairs[i].base_level = os.unmarshal_byte();
		}
		for (int j = 0; j < active_rune_skill.Length; j++)
		{
			active_rune_skill[j] = os.unmarshal_ushort();
		}
	}
}
