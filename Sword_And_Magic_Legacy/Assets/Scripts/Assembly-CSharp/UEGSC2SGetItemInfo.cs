using GNET.Common;

public class UEGSC2SGetItemInfo : UEGSCmd
{
	public byte where;

	public ushort index;

	public UEGSC2SGetItemInfo()
		: base(20)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(where);
		octetsStreamLE.marshal(index);
		return octetsStreamLE;
	}
}
