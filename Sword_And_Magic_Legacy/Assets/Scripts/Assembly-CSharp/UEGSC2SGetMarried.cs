using GNET.Common;

public class UEGSC2SGetMarried : UEGSCmd
{
	public long spouseId;

	public UEGSC2SGetMarried()
		: base(137)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(spouseId);
		return octetsStreamLE;
	}
}
