using GNET.Common;

public class UEGSC2SApocalypseSpecialBarrierChoose : UEGSCmd
{
	public int instance_grid;

	public int instance_tid;

	public int condition_id;

	public int condition_type;

	public UEGSC2SApocalypseSpecialBarrierChoose()
		: base(236)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(instance_grid);
		octetsStreamLE.marshal(instance_tid);
		octetsStreamLE.marshal(condition_id);
		octetsStreamLE.marshal(condition_type);
		return octetsStreamLE;
	}
}
