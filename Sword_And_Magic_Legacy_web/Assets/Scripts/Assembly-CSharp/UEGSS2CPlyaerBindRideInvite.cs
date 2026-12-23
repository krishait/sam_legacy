using GNET.Common;

public class UEGSS2CPlyaerBindRideInvite : UEGSCmd
{
	public long who;

	public UEGSS2CPlyaerBindRideInvite()
		: base(275)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
	}
}
