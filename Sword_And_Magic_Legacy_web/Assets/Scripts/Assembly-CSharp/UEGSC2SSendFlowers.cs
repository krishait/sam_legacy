using GNET.Common;

public class UEGSC2SSendFlowers : UEGSCmd
{
	public long target;

	public int num;

	public UEGSC2SSendFlowers()
		: base(126)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(target);
		octetsStreamLE.marshal(num);
		return octetsStreamLE;
	}
}
