using GNET.Common;

public class UEGSC2SHomeAuction : UEGSCmd
{
	public int world_id;

	public int house_id;

	public int price;

	public UEGSC2SHomeAuction()
		: base(157)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(world_id);
		octetsStreamLE.marshal(house_id);
		octetsStreamLE.marshal(price);
		return octetsStreamLE;
	}
}
