using GNET.Common;

public class UEGSS2CServantEquipDecomposeRe : UEGSCmd
{
	public int result;

	public UEGSS2CServantEquipDecomposeRe()
		: base(374)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
	}
}
