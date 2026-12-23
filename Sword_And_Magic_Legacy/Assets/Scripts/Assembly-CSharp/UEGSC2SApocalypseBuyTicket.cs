using GNET.Common;

public class UEGSC2SApocalypseBuyTicket : UEGSCmd
{
	public int ticket_tid;

	public int ticket_num;

	public UEGSC2SApocalypseBuyTicket()
		: base(238)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(ticket_tid);
		octetsStreamLE.marshal(ticket_num);
		return octetsStreamLE;
	}
}
