using GNET.Common;

public class UEGSC2SPlayerExchange : UEGSCmd
{
	public int store_tid;

	public int item_tid;

	public UEGSC2SPlayerExchange()
		: base(123)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(store_tid);
		octetsStreamLE.marshal(item_tid);
		return octetsStreamLE;
	}
}
