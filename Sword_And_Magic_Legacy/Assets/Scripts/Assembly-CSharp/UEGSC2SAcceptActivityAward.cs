using GNET.Common;

public class UEGSC2SAcceptActivityAward : UEGSCmd
{
	public uint tid;

	public int index_mask;

	public UEGSC2SAcceptActivityAward()
		: base(72)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		octetsStreamLE.marshal(index_mask);
		return octetsStreamLE;
	}
}
