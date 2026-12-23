using GNET.Common;

public class UEGSC2SNormalHouseBuy : UEGSCmd
{
	public int house_type;

	public int world_id;

	public UEGSC2SNormalHouseBuy()
		: base(173)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(house_type);
		octetsStreamLE.marshal(world_id);
		return octetsStreamLE;
	}
}
