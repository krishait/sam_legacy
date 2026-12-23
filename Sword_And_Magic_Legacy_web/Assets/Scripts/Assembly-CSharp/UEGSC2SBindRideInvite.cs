using GNET.Common;

public class UEGSC2SBindRideInvite : UEGSCmd
{
	public long who;

	public UEGSC2SBindRideInvite()
		: base(148)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(who);
		return octetsStreamLE;
	}
}
