using GNET.Common;

public class UEGSC2SHomeGetMaid : UEGSCmd
{
	public int tid;

	public UEGSC2SHomeGetMaid()
		: base(175)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		return octetsStreamLE;
	}
}
