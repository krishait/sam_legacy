using GNET.Common;

public class UEGSC2SServantUpgrade : UEGSCmd
{
	public uint tid;

	public UEGSC2SServantUpgrade()
		: base(106)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		return octetsStreamLE;
	}
}
