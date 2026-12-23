using GNET.Common;

public class UEGSS2CActivateRuneSkillRe : UEGSCmd
{
	public sbyte ret;

	public byte rune_type;

	public byte skill_type;

	public ushort skill_id;

	public UEGSS2CActivateRuneSkillRe()
		: base(121)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		ret = os.unmarshal_sbyte();
		rune_type = os.unmarshal_byte();
		skill_type = os.unmarshal_byte();
		skill_id = os.unmarshal_ushort();
	}
}
