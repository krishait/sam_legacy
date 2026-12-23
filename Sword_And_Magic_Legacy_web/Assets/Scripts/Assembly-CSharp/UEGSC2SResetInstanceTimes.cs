using GNET.Common;

public class UEGSC2SResetInstanceTimes : UEGSCmd
{
	public uint instance_tid;

	public UEGSC2SResetInstanceTimes()
		: base(54)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(instance_tid);
		return octetsStreamLE;
	}
}
