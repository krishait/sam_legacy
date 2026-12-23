using GNET.Common;

public class UEGSS2CGainLeagueSkillItemRe : UEGSCmd
{
	public int res;

	public UEGSS2CGainLeagueSkillItemRe()
		: base(266)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		res = os.unmarshal_int();
	}
}
