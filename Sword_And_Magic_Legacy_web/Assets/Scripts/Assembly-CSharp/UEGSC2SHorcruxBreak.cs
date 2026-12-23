using GNET.Common;

public class UEGSC2SHorcruxBreak : UEGSCmd
{
	public uint horcruxId;

	public UEGSC2SHorcruxBreak()
		: base(183)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(horcruxId);
		return octetsStreamLE;
	}
}
