using GNET.Common;

public class UEGSC2SDestroyItem : UEGSCmd
{
	public byte where;

	public ushort index;

	public ushort tid;

	public UEGSC2SDestroyItem()
		: base(23)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(where);
		octetsStreamLE.marshal(index);
		octetsStreamLE.marshal(tid);
		return octetsStreamLE;
	}
}
