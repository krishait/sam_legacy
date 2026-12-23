using GNET.Common;

public class UEGSS2CPvpLadderChallengeData : UEGSCmd
{
	public int challenge_avaible;

	public int charge_count;

	public int challenge_count;

	public UEGSS2CPvpLadderChallengeData()
		: base(238)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		challenge_avaible = os.unmarshal_int();
		charge_count = os.unmarshal_int();
		challenge_count = os.unmarshal_int();
	}
}
