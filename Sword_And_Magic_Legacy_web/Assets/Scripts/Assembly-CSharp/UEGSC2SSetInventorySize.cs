using GNET.Common;

public class UEGSC2SSetInventorySize : UEGSCmd
{
	public byte location;

	public int size;

	public UEGSC2SSetInventorySize()
		: base(29)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(location);
		octetsStreamLE.marshal(size);
		return octetsStreamLE;
	}
}
