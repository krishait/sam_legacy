using GNET.Common;

public class UEGSS2CInstanceEnterResult : UEGSCmd
{
	public int result;

	public uint tid;

	public UEGSS2CInstanceEnterResult()
		: base(103)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
		tid = os.unmarshal_uint();
	}
}
