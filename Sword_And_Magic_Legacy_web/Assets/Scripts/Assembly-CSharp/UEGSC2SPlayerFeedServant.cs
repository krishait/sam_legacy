using GNET.Common;

public class UEGSC2SPlayerFeedServant : UEGSCmd
{
	public uint tid;

	public uint stoneTid;

	public short num;

	public UEGSC2SPlayerFeedServant()
		: base(102)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(tid);
		octetsStreamLE.marshal(stoneTid);
		octetsStreamLE.marshal(num);
		return octetsStreamLE;
	}
}
