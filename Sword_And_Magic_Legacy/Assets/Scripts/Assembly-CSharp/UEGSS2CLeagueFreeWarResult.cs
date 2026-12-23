using GNET.Common;

public class UEGSS2CLeagueFreeWarResult : UEGSCmd
{
	public long winner;

	public long exp;

	public uint score;

	public uint kp;

	public UEGSS2CLeagueFreeWarResult()
		: base(164)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		winner = os.unmarshal_long();
		exp = os.unmarshal_long();
		score = os.unmarshal_uint();
		kp = os.unmarshal_uint();
	}
}
