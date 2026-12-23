public class UEPKMemberInfo
{
	public long PlayerID { get; set; }

	public int Level { get; set; }

	public int Profession { get; set; }

	public int CurHp { get; set; }

	public int MaxHp { get; set; }

	public long SelTarget { get; set; }

	public long TeamID { get; set; }

	public int BuffID { get; set; }

	public void SetInfo(UEGSS2CPlayerCompetitionInfo info)
	{
		PlayerID = info.player_id;
		Level = info.player_lvl;
		Profession = info.prof;
		CurHp = info.hp;
		MaxHp = info.max_hp;
		TeamID = info.team_id;
		SelTarget = info.target_id;
		BuffID = info.buff_id;
	}
}
