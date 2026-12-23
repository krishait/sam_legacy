using GNET.Common;

public class UEGSS2CPlayerWing : UEGSCmd
{
	public long tid;

	public int wingID;

	public byte wing_type;

	public UEGSS2CPlayerWing()
		: base(248)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		tid = os.unmarshal_long();
		wingID = os.unmarshal_int();
		wing_type = os.unmarshal_byte();
	}
}
