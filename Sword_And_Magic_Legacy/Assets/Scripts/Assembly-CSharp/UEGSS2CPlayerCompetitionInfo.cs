using GNET.Common;

public class UEGSS2CPlayerCompetitionInfo : UEGSCmd
{
	public long player_id;

	public short player_lvl;

	public byte prof;

	public int hp;

	public int max_hp;

	public long target_id;

	public long team_id;

	public int buff_id;

	public UEGSS2CPlayerCompetitionInfo()
		: base(995)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id = os.unmarshal_long();
		player_lvl = os.unmarshal_short();
		prof = os.unmarshal_byte();
		hp = os.unmarshal_int();
		max_hp = os.unmarshal_int();
		target_id = os.unmarshal_long();
		team_id = os.unmarshal_long();
		buff_id = os.unmarshal_int();
	}
}
