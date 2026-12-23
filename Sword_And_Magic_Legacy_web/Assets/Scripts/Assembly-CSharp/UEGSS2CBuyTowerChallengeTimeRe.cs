using GNET.Common;

public class UEGSS2CBuyTowerChallengeTimeRe : UEGSCmd
{
	public int retcode;

	public int challenge_resist_time;

	public int challenge_buy_limit;

	public UEGSS2CBuyTowerChallengeTimeRe()
		: base(349)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		retcode = os.unmarshal_int();
		challenge_resist_time = os.unmarshal_int();
		challenge_buy_limit = os.unmarshal_int();
	}
}
