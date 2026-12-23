using GNET.Common;

public class UEGSC2SBindPlayerInviteRe : UEGSCmd
{
	public long inviter;

	public int param;

	public UEGSC2SBindPlayerInviteRe()
		: base(65)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(inviter);
		octetsStreamLE.marshal(param);
		return octetsStreamLE;
	}
}
