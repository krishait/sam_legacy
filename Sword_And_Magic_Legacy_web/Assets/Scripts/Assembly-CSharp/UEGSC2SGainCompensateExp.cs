using GNET.Common;

public class UEGSC2SGainCompensateExp : UEGSCmd
{
	public byte type;

	public UEGSC2SGainCompensateExp()
		: base(127)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(type);
		return octetsStreamLE;
	}
}
