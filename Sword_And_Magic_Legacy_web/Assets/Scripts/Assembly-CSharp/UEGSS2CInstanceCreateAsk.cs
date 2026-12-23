using GNET.Common;

public class UEGSS2CInstanceCreateAsk : UEGSCmd
{
	public uint tid;

	public UEGSS2CInstanceCreateAsk()
		: base(101)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		tid = os.unmarshal_uint();
	}
}
