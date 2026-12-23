using GNET.Common;

public class UEGSC2SGetInventoryData : UEGSCmd
{
	public byte location;

	public UEGSC2SGetInventoryData()
		: base(19)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(location);
		return octetsStreamLE;
	}
}
