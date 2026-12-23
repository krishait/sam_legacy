using GNET.Common;

public class UEGSC2SBindItem : UEGSCmd
{
	public byte location;

	public ushort src;

	public UEGSC2SBindItem()
		: base(133)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(location);
		octetsStreamLE.marshal(src);
		return octetsStreamLE;
	}
}
