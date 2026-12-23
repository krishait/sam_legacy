using GNET.Common;

public class UEGSC2SMountEquip : UEGSCmd
{
	public int mountid;

	public byte location;

	public short index;

	public int slot;

	public UEGSC2SMountEquip()
		: base(140)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(mountid);
		octetsStreamLE.marshal(location);
		octetsStreamLE.marshal(index);
		octetsStreamLE.marshal(slot);
		return octetsStreamLE;
	}
}
