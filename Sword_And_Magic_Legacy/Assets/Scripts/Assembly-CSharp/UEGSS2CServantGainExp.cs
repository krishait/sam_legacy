using GNET.Common;

public class UEGSS2CServantGainExp : UEGSCmd
{
	public uint tid;

	public long exp_add;

	public UEGSS2CServantGainExp()
		: base(213)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		tid = os.unmarshal_uint();
		exp_add = os.unmarshal_long();
	}
}
