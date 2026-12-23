using GNET.Common;

public class UEGSC2SHorcruxActive : UEGSCmd
{
	public uint horcruxId;

	public byte activeType;

	public UEGSC2SHorcruxActive()
		: base(184)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(horcruxId);
		octetsStreamLE.marshal(activeType);
		return octetsStreamLE;
	}
}
