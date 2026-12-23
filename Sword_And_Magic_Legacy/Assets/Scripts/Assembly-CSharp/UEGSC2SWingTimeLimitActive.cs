using GNET.Common;

public class UEGSC2SWingTimeLimitActive : UEGSCmd
{
	public uint wingID;

	public UEGSC2SWingTimeLimitActive()
		: base(122)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(wingID);
		return octetsStreamLE;
	}
}
