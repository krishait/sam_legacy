using GNET.Common;

public class UEGSS2CGetLeagueSkillItemInfoRe : UEGSCmd
{
	public byte res;

	public byte caste;

	public byte caste_cur_day;

	public long league_cur_day;

	public UEGSS2CGetLeagueSkillItemInfoRe()
		: base(267)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		res = os.unmarshal_byte();
		caste = os.unmarshal_byte();
		caste_cur_day = os.unmarshal_byte();
		league_cur_day = os.unmarshal_long();
	}
}
