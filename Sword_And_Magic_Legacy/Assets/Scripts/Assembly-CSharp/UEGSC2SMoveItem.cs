using GNET.Common;

public class UEGSC2SMoveItem : UEGSCmd
{
	public byte where;

	public byte src;

	public byte dest;

	public ushort amount;

	public UEGSC2SMoveItem()
		: base(15)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(where);
		octetsStreamLE.marshal(src);
		octetsStreamLE.marshal(dest);
		octetsStreamLE.marshal(amount);
		return octetsStreamLE;
	}
}
