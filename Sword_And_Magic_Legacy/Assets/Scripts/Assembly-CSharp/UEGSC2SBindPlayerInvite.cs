using GNET.Common;

public class UEGSC2SBindPlayerInvite : UEGSCmd
{
	public long invitee;

	public UEGSC2SBindPlayerInvite()
		: base(64)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(invitee);
		return octetsStreamLE;
	}
}
