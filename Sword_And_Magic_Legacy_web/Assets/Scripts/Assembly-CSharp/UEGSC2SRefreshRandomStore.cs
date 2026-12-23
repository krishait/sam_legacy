using GNET.Common;

public class UEGSC2SRefreshRandomStore : UEGSCmd
{
	public int store_id;

	public UEGSC2SRefreshRandomStore()
		: base(88)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(store_id);
		return octetsStreamLE;
	}
}
