using GNET.Common;

public class UEGSC2SWipeout : UEGSCmd
{
	public int inst_id;

	public byte times;

	public UEGSC2SWipeout()
		: base(46)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(inst_id);
		octetsStreamLE.marshal(times);
		return octetsStreamLE;
	}
}
