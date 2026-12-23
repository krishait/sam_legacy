using GNET.Common;

public class UEGSS2CInstanceCreateNotify : UEGSCmd
{
	public long creator_id;

	public uint tid;

	public UEGSS2CInstanceCreateNotify()
		: base(102)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		creator_id = os.unmarshal_long();
		tid = os.unmarshal_uint();
	}
}
