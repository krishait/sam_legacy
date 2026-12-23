using GNET.Common;

public class UEGSS2CPlyaerBindRideInviteReply : UEGSCmd
{
	public long who;

	public int param;

	public UEGSS2CPlyaerBindRideInviteReply()
		: base(276)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
		param = os.unmarshal_int();
	}
}
