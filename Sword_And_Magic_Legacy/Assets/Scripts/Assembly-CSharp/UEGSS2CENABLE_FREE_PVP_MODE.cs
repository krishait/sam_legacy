using GNET.Common;

public class UEGSS2CENABLE_FREE_PVP_MODE : UEGSCmd
{
	public bool isFreePvp;

	public UEGSS2CENABLE_FREE_PVP_MODE()
		: base(152)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		isFreePvp = os.unmarshal_boolean();
	}
}
