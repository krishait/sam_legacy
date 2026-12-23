using GNET.Common;

public class UEGSC2SEngaged : UEGSCmd
{
	public long TargetId;

	public UEGSC2SEngaged()
		: base(135)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(TargetId);
		return octetsStreamLE;
	}
}
