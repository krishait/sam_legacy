using GNET.Common;

public class UEGSS2CBatchLearnSkillRe : UEGSCmd
{
	public class LearnPair
	{
		public ushort skill_id;

		public byte base_level;

		public byte real_level;
	}

	public sbyte count;

	public LearnPair[] learn_pair;

	public UEGSS2CBatchLearnSkillRe()
		: base(120)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_sbyte();
		learn_pair = new LearnPair[count];
		for (int i = 0; i < learn_pair.Length; i++)
		{
			learn_pair[i] = new LearnPair();
			learn_pair[i].skill_id = os.unmarshal_ushort();
			learn_pair[i].base_level = os.unmarshal_byte();
			learn_pair[i].real_level = os.unmarshal_byte();
		}
	}
}
