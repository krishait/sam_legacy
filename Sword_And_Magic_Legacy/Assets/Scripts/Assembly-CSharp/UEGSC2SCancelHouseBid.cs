using GNET.Common;

public class UEGSC2SCancelHouseBid : UEGSCmd
{
	public int world_id;

	public int house_id;

	public UEGSC2SCancelHouseBid()
		: base(171)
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
