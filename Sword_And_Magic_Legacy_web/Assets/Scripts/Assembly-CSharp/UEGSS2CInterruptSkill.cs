using GNET.Common;

public class UEGSS2CInterruptSkill : UEGSCmd
{
	public long who;

	public ushort idSkill;

	public byte reason;

	public UEGSS2CInterruptSkill()
		: base(43)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
		idSkill = os.unmarshal_ushort();
		reason = os.unmarshal_byte();
	}
}
