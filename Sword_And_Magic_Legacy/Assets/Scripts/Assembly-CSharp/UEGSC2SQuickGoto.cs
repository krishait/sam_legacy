using GNET.Common;

public class UEGSC2SQuickGoto : UEGSCmd
{
	public int pay_type;

	public int world_tid;

	public int line_id;

	public float x;

	public float y;

	public float z;

	public UEGSC2SQuickGoto()
		: base(101)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(pay_type);
		octetsStreamLE.marshal(world_tid);
		octetsStreamLE.marshal(line_id);
		octetsStreamLE.marshal(x);
		octetsStreamLE.marshal(y);
		octetsStreamLE.marshal(z);
		return octetsStreamLE;
	}
}
