using GNET.Common;

public class UEGSS2CAwakeStar_Re : UEGSCmd
{
	public int luckyID;

	public int star;

	public int retCode;

	public UEGSS2CAwakeStar_Re()
		: base(343)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		luckyID = os.unmarshal_int();
		star = os.unmarshal_int();
		retCode = os.unmarshal_int();
	}
}
