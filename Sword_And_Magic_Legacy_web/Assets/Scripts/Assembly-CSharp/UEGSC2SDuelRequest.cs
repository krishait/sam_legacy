using GNET.Common;

public class UEGSC2SDuelRequest : UEGSCmd
{
	public long target;

	public UEGSC2SDuelRequest()
		: base(89)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(target);
		return octetsStreamLE;
	}
}
