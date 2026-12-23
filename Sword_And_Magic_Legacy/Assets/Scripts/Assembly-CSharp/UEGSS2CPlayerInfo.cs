using GNET.Common;

public class UEGSS2CPlayerInfo : UEGSCmd
{
	public InfoPlayer info;

	public UEGSS2CPlayerInfo()
		: base(0)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		info.UnMarshal(os);
	}
}
