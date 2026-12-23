using GNET.Common;

public class UEGSS2CServantInfoChange : UEGSCmd
{
	public InfoServant servant;

	public UEGSS2CServantInfoChange()
		: base(212)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		servant = new InfoServant();
		servant.UnMarshal(os);
	}
}
