using GNET.Common;

public class UEGSC2SMountUnloadEquip : UEGSCmd
{
	public int mountid;

	public int slot;

	public UEGSC2SMountUnloadEquip()
		: base(141)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(mountid);
		octetsStreamLE.marshal(slot);
		return octetsStreamLE;
	}
}
