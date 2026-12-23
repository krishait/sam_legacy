using GNET.Common;

public class UEGSC2SGemUnlay : UEGSCmd
{
	public byte location;

	public short index;

	public byte slot;

	public UEGSC2SGemUnlay()
		: base(78)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(location);
		octetsStreamLE.marshal(index);
		octetsStreamLE.marshal(slot);
		return octetsStreamLE;
	}
}
