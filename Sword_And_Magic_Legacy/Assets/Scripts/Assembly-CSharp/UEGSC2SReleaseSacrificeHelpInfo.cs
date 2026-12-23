using GNET.Common;

public class UEGSC2SReleaseSacrificeHelpInfo : UEGSCmd
{
	public int altar_id;

	public UEGSC2SReleaseSacrificeHelpInfo()
		: base(87)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(altar_id);
		return octetsStreamLE;
	}
}
