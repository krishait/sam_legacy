using GNET.Common;

public class UEGSC2SMountEquipUpgrade : UEGSCmd
{
	public int mountid;

	public int slot;

	public UEGSC2SMountEquipUpgrade()
		: base(143)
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
