using GNET.Common;

public class UEGSC2SApocalypseUseTicket : UEGSCmd
{
	public int ticket_tid;

	public UEGSC2SApocalypseUseTicket()
		: base(239)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(ticket_tid);
		return octetsStreamLE;
	}
}
