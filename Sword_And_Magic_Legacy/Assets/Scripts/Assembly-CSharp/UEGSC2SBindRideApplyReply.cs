using GNET.Common;

public class UEGSC2SBindRideApplyReply : UEGSCmd
{
	public long who;

	public int param;

	public UEGSC2SBindRideApplyReply()
		: base(152)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(who);
		octetsStreamLE.marshal(param);
		return octetsStreamLE;
	}
}
