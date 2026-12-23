using GNET.Common;

public class UEGSC2SWingUpgrade : UEGSCmd
{
	public uint wingID;

	public UEGSC2SWingUpgrade()
		: base(120)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(wingID);
		return octetsStreamLE;
	}
}
