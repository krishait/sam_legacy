using GNET.Common;

public class UEGSS2CInstanceCreateResult : UEGSCmd
{
	public int result;

	public uint tid;

	public long who;

	public UEGSS2CInstanceCreateResult()
		: base(100)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
		tid = os.unmarshal_uint();
		who = os.unmarshal_long();
	}
}
