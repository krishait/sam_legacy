using GNET.Common;

public class UEGSC2STransport : UEGSCmd
{
	public int instanceID;

	public int transPointID;

	public UEGSC2STransport()
		: base(37)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(instanceID);
		octetsStreamLE.marshal(transPointID);
		return octetsStreamLE;
	}
}
