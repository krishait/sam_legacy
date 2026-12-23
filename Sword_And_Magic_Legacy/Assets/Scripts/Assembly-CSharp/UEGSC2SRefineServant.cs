using GNET.Common;

public class UEGSC2SRefineServant : UEGSCmd
{
	public uint servantId;

	public UEGSC2SRefineServant()
		: base(92)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(servantId);
		return octetsStreamLE;
	}
}
