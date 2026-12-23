using GNET.Common;

public class UEGSC2SEnterHome : UEGSCmd
{
	public long owner_id;

	public UEGSC2SEnterHome()
		: base(154)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(owner_id);
		return octetsStreamLE;
	}
}
