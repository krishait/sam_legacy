using GNET.Common;

public class UEGSC2SBindRideInviteReply : UEGSCmd
{
	public long who;

	public int param;

	public UEGSC2SBindRideInviteReply()
		: base(149)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(who);
		octetsStreamLE.marshal(param);
		return octetsStreamLE;
	}
}
