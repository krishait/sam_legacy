using GNET.Common;

public class UEGSC2SReportClientInfo : UEGSCmd
{
	public int infoType;

	public UEGSC2SReportClientInfo()
		: base(231)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(infoType);
		return octetsStreamLE;
	}
}
