using GNET.Common;

public class UEGSC2SHomeReleaseRequest : UEGSCmd
{
	public int requestType;

	public UEGSC2SHomeReleaseRequest()
		: base(174)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(requestType);
		return octetsStreamLE;
	}
}
