using GNET.Common;

public class UEGSC2SPayBuyBackActivity : UEGSCmd
{
	public uint tid;

	public UEGSC2SPayBuyBackActivity()
		: base(159)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		return octetsStreamLE;
	}
}
