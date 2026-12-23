using GNET.Common;

public class UEGSC2SMountUnlock : UEGSCmd
{
	public int tid;

	public UEGSC2SMountUnlock()
		: base(107)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		return octetsStreamLE;
	}
}
