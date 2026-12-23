using GNET.Common;

public class UEGSS2CHostSkillData : UEGSCmd
{
	public struct SkillData
	{
		public short idSkill;

		public byte level;
	}

	public short size;

	public SkillData[] skillData;

	public UEGSS2CHostSkillData()
		: base(40)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		size = os.unmarshal_short();
		skillData = new SkillData[size];
		for (int i = 0; i < size; i++)
		{
			skillData[i].idSkill = os.unmarshal_short();
			skillData[i].level = os.unmarshal_byte();
		}
	}
}
