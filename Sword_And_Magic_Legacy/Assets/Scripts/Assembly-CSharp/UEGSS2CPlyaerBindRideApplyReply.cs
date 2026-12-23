using GNET.Common;

public class UEGSS2CPlyaerBindRideApplyReply : UEGSCmd
{
	public long who;

	public int param;

	public UEGSS2CPlyaerBindRideApplyReply()
		: base(279)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
		param = os.unmarshal_int();
	}
}
