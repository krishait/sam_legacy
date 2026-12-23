using GNET.Common;

public class UEGSC2SHorcruxUnlock : UEGSCmd
{
	public uint horcruxId;

	public UEGSC2SHorcruxUnlock()
		: base(181)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(horcruxId);
		return octetsStreamLE;
	}
}
