using GNET.Common;

public class UEGSC2SInstanceCreateAck : UEGSCmd
{
	public int inst_id;

	public UEGSC2SInstanceCreateAck()
		: base(43)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(inst_id);
		return octetsStreamLE;
	}
}
