using GNET.Common;

public class UEGSC2SSwapItem : UEGSCmd
{
	public byte where1;

	public byte where2;

	public ushort index1;

	public ushort index2;

	public UEGSC2SSwapItem()
		: base(16)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(where1);
		octetsStreamLE.marshal(where2);
		octetsStreamLE.marshal(index1);
		octetsStreamLE.marshal(index2);
		return octetsStreamLE;
	}
}
