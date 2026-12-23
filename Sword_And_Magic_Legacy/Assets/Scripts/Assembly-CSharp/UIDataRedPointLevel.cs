public class UIDataRedPointLevel : UIDataBase
{
	public string name;

	public int skill_limit;

	public int passive_skill_limit;

	public int active_servant_limit;

	public int daily_limit;

	public int achievement_limit;

	public int activity_limit;

	public int skin_limit;

	public int flash_limit;

	public int lottery_tip_limit;

	public int equip_reinforce_limit;

	public int arena3v3_limit;

	public int arena_offLine_limit;

	public int task_limit;

	public int servant_limit;

	public int mount_limit;

	public int wing_limit;

	public int welfare_sign_in;

	public int welfare_other;

	public int welfare_recharge;

	public int title_limit;

	public int gem_inlay;

	public int battle_limit;

	public int ChaosWar_limit;

	public int league_skill_limit;

	public int camp_limit;

	public int horcrux_limit;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		skill_limit = ReadInt();
		passive_skill_limit = ReadInt();
		active_servant_limit = ReadInt();
		daily_limit = ReadInt();
		achievement_limit = ReadInt();
		activity_limit = ReadInt();
		skin_limit = ReadInt();
		flash_limit = ReadInt();
		lottery_tip_limit = ReadInt();
		equip_reinforce_limit = ReadInt();
		arena3v3_limit = ReadInt();
		arena_offLine_limit = ReadInt();
		task_limit = ReadInt();
		servant_limit = ReadInt();
		mount_limit = ReadInt();
		wing_limit = ReadInt();
		welfare_sign_in = ReadInt();
		welfare_other = ReadInt();
		welfare_recharge = ReadInt();
		title_limit = ReadInt();
		gem_inlay = ReadInt();
		battle_limit = ReadInt();
		ChaosWar_limit = ReadInt();
		league_skill_limit = ReadInt();
		camp_limit = ReadInt();
		horcrux_limit = ReadInt();
		return true;
	}
}
