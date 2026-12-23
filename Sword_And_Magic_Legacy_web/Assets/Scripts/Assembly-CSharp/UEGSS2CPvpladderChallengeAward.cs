using GNET.Common;

public class UEGSS2CPvpladderChallengeAward : UEGSCmd
{
	public int defender_rank;

	public sbyte iswin;

	public int duration;

	public int bind_cash;

	public int last_high_rank;

	public UEGSS2CPvpladderChallengeAward()
		: base(241)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		defender_rank = os.unmarshal_int();
		iswin = os.unmarshal_sbyte();
		duration = os.unmarshal_int();
		bind_cash = os.unmarshal_int();
		last_high_rank = os.unmarshal_int();
	}
}
