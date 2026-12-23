using GNET.Common;

public class UEGSS2CHostExp : UEGSCmd
{
	public long exp;

	public long storeExp;

	public UEGSS2CHostExp()
		: base(32)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		exp = os.unmarshal_long();
		storeExp = os.unmarshal_long();
	}
}
