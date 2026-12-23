using GNET.Common;

public class UEGSC2SHomeIndoorUpdate : UEGSCmd
{
	public int homeType;

	public UEGSC2SHomeIndoorUpdate()
		: base(185)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(homeType);
		return octetsStreamLE;
	}
}
