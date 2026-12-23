using GNET.Common;

public class UEGSC2SHomeActiveMaid : UEGSCmd
{
	public int tid;

	public UEGSC2SHomeActiveMaid()
		: base(176)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		return octetsStreamLE;
	}
}
