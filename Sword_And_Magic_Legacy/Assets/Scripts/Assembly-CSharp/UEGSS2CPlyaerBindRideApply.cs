using GNET.Common;

public class UEGSS2CPlyaerBindRideApply : UEGSCmd
{
	public long who;

	public UEGSS2CPlyaerBindRideApply()
		: base(278)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
	}
}
