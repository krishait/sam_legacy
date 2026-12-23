using GNET.Common;

public class UEGSS2CSkillCastError : UEGSCmd
{
	public short idSkill;

	public byte level;

	public byte reason;

	public UEGSS2CSkillCastError()
		: base(48)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idSkill = os.unmarshal_short();
		level = os.unmarshal_byte();
		reason = os.unmarshal_byte();
	}
}
