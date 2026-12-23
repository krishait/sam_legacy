using GNET.Common;

public class UEGSC2SHomeGetHouseInfo : UEGSCmd
{
	public int world_id;

	public int house_id;

	public UEGSC2SHomeGetHouseInfo()
		: base(167)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(world_id);
		octetsStreamLE.marshal(house_id);
		return octetsStreamLE;
	}
}
