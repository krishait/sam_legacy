using GNET.Common;

public class UEGSS2CAwakeLucky_Re : UEGSCmd
{
	public int luckyID;

	public int retCode;

	public UEGSS2CAwakeLucky_Re()
		: base(342)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		luckyID = os.unmarshal_int();
		retCode = os.unmarshal_int();
	}
}
