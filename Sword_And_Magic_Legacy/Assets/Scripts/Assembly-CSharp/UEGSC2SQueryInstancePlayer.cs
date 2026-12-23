using GNET.Common;

public class UEGSC2SQueryInstancePlayer : UEGSCmd
{
	public int inst_id;

	public UEGSC2SQueryInstancePlayer()
		: base(42)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(inst_id);
		return octetsStreamLE;
	}
}
