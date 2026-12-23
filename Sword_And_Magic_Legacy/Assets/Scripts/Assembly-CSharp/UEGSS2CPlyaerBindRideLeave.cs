using GNET.Common;

public class UEGSS2CPlyaerBindRideLeave : UEGSCmd
{
	public long leader;

	public long member_id;

	public byte bind_pos;

	public UEGSS2CPlyaerBindRideLeave()
		: base(281)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		leader = os.unmarshal_long();
		member_id = os.unmarshal_long();
		bind_pos = os.unmarshal_byte();
	}
}
