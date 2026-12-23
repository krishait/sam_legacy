using GNET.Common;

public class UEGSC2SMountBreak : UEGSCmd
{
	public int tid;

	public UEGSC2SMountBreak()
		: base(109)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		return octetsStreamLE;
	}
}
