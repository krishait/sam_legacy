using GNET.Common;

public class UEGSC2SBloodArenaBuffBuy : UEGSCmd
{
	public int buffid;

	public uint buffcost;

	public UEGSC2SBloodArenaBuffBuy()
		: base(156)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(buffid);
		octetsStreamLE.marshal(buffcost);
		return octetsStreamLE;
	}
}
