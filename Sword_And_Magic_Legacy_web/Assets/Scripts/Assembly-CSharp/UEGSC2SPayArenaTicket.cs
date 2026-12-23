using GNET.Common;

public class UEGSC2SPayArenaTicket : UEGSCmd
{
	public sbyte type;

	public UEGSC2SPayArenaTicket()
		: base(75)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(type);
		return octetsStreamLE;
	}
}
