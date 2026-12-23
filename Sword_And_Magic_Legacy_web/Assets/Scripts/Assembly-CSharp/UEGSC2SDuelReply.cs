using GNET.Common;

public class UEGSC2SDuelReply : UEGSCmd
{
	public long target;

	public int reply;

	public UEGSC2SDuelReply()
		: base(90)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(target);
		octetsStreamLE.marshal(reply);
		return octetsStreamLE;
	}
}
