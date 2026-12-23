using GNET.Common;

public class UEGSS2CPlayerExtraSkill : UEGSCmd
{
	public ushort skill_id;

	public byte skill_lvl;

	public UEGSS2CPlayerExtraSkill()
		: base(52)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		skill_id = os.unmarshal_ushort();
		skill_lvl = os.unmarshal_byte();
	}
}
