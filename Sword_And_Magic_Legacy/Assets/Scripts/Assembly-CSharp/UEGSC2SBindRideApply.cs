using GNET.Common;

public class UEGSC2SBindRideApply : UEGSCmd
{
	public long who;

	public UEGSC2SBindRideApply()
		: base(151)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(who);
		return octetsStreamLE;
	}
}
