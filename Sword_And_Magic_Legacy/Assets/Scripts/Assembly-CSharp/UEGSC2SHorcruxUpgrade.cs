using GNET.Common;

public class UEGSC2SHorcruxUpgrade : UEGSCmd
{
	public uint horcruxId;

	public UEGSC2SHorcruxUpgrade()
		: base(182)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(horcruxId);
		return octetsStreamLE;
	}
}
