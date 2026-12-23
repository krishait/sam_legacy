using GNET.Common;

public class UEGSC2SItemToMoney : UEGSCmd
{
	public byte location;

	public ushort index;

	public uint tid;

	public int count;

	public UEGSC2SItemToMoney()
		: base(31)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(location);
		octetsStreamLE.marshal(index);
		octetsStreamLE.marshal(tid);
		octetsStreamLE.marshal(count);
		return octetsStreamLE;
	}
}
