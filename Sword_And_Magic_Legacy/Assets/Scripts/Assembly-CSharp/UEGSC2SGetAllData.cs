using GNET.Common;

public class UEGSC2SGetAllData : UEGSCmd
{
	public bool detail_pack;

	public bool detail_equippack;

	public bool detail_task;

	public UEGSC2SGetAllData()
		: base(8)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(detail_pack);
		octetsStreamLE.marshal(detail_equippack);
		octetsStreamLE.marshal(detail_task);
		return octetsStreamLE;
	}
}
