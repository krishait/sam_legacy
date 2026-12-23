using GNET.Common;

public class UEGSS2CHostLearnSkill : UEGSCmd
{
	public sbyte ret;

	public ushort skill_id;

	public byte base_level;

	public byte real_level;

	public UEGSS2CHostLearnSkill()
		: base(41)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		ret = os.unmarshal_sbyte();
		skill_id = os.unmarshal_ushort();
		base_level = os.unmarshal_byte();
		real_level = os.unmarshal_byte();
	}
}
