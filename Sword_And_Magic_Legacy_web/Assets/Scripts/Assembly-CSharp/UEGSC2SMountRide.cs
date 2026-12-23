using GNET.Common;

public class UEGSC2SMountRide : UEGSCmd
{
	public int tid;

	public byte ride;

	public UEGSC2SMountRide()
		: base(110)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		octetsStreamLE.marshal(ride);
		return octetsStreamLE;
	}
}
