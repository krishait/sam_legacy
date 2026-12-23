using GNET.Common;

public class UEGSC2SPayActivityAward : UEGSCmd
{
	public uint tid;

	public int cond;

	public UEGSC2SPayActivityAward()
		: base(81)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		octetsStreamLE.marshal(cond);
		return octetsStreamLE;
	}
}
