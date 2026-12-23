using GNET.Common;

public class UEGSC2SMountUpgrade : UEGSCmd
{
	public int tid;

	public UEGSC2SMountUpgrade()
		: base(108)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		return octetsStreamLE;
	}
}
