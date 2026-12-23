using GNET.Common;

public class UEGSC2SGetItemInfoList : UEGSCmd
{
	public byte where;

	public byte count;

	public UEGSC2SGetItemInfoList()
		: base(21)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(where);
		octetsStreamLE.marshal(count);
		return octetsStreamLE;
	}
}
