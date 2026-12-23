using GNET.Common;

public class UEGSS2CAwakeAdvance_Re : UEGSCmd
{
	public int luckyID;

	public int advance;

	public int retCode;

	public UEGSS2CAwakeAdvance_Re()
		: base(344)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		luckyID = os.unmarshal_int();
		advance = os.unmarshal_int();
		retCode = os.unmarshal_int();
	}
}
