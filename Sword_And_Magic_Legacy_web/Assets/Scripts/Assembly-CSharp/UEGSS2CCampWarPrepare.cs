using GNET.Common;

public class UEGSS2CCampWarPrepare : UEGSCmd
{
	public long prepare_end_tm;

	public long war_end_tm;

	public UEGSS2CCampWarPrepare()
		: base(271)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		prepare_end_tm = os.unmarshal_long();
		war_end_tm = os.unmarshal_long();
	}
}
