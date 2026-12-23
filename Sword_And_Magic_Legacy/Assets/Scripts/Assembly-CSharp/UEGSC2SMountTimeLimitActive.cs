using GNET.Common;

public class UEGSC2SMountTimeLimitActive : UEGSCmd
{
	public uint mountID;

	public UEGSC2SMountTimeLimitActive()
		: base(117)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(mountID);
		return octetsStreamLE;
	}
}
