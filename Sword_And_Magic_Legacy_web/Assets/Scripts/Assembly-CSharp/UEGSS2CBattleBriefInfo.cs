using GNET.Common;

public class UEGSS2CBattleBriefInfo : UEGSCmd
{
	public struct Brief_info
	{
		public byte battle_faction;

		public int kill_player_num;

		public int scores;
	}

	public byte myFaction;

	public int score;

	public byte mine_num;

	public byte kill_player_num;

	public byte kill_npc_num;

	public byte death_num;

	public byte info_count;

	public Brief_info[] info;

	public UEGSS2CBattleBriefInfo()
		: base(174)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		myFaction = os.unmarshal_byte();
		score = os.unmarshal_int();
		mine_num = os.unmarshal_byte();
		kill_player_num = os.unmarshal_byte();
		kill_npc_num = os.unmarshal_byte();
		death_num = os.unmarshal_byte();
		info_count = os.unmarshal_byte();
		info = new Brief_info[info_count];
		for (int i = 0; i < info.Length; i++)
		{
			info[i].battle_faction = os.unmarshal_byte();
			info[i].kill_player_num = os.unmarshal_int();
			info[i].scores = os.unmarshal_int();
		}
	}
}
