using GNET.Common;

public class UEGSC2SLogout : UEGSCmd
{
	public ushort logoutType;

	public UEGSC2SLogout()
		: base(0)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(logoutType);
		return octetsStreamLE;
	}
}
