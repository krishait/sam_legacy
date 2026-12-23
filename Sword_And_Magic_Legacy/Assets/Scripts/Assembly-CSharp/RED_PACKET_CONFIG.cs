using System.IO;

public class RED_PACKET_CONFIG : DATA_CONFIG
{
	public struct world_packet
	{
		public int prop_id;

		public int prop_value;
	}

	public struct league_packet
	{
		public int min_league_level;

		public int send_min_join_dayes;

		public int receive_min_join_days;

		public int league_member_online;

		public int prop_id;

		public int prop_value;
	}

	public int min_player_level;

	public int red_packet_exist_limit;

	public int min_split_num;

	public int max_split_num;

	public int min_total_amout;

	public int max_total_amout;

	public world_packet world_packet_config;

	public league_packet league_packet_config;

	public long mail_sender;

	public int display_num;

	public override void load_data(BinaryReader br)
	{
		min_player_level = br.ReadInt32();
		red_packet_exist_limit = br.ReadInt32();
		min_split_num = br.ReadInt32();
		max_split_num = br.ReadInt32();
		min_total_amout = br.ReadInt32();
		max_total_amout = br.ReadInt32();
		world_packet_config.prop_id = br.ReadInt32();
		world_packet_config.prop_value = br.ReadInt32();
		league_packet_config.min_league_level = br.ReadInt32();
		league_packet_config.send_min_join_dayes = br.ReadInt32();
		league_packet_config.receive_min_join_days = br.ReadInt32();
		league_packet_config.league_member_online = br.ReadInt32();
		league_packet_config.prop_id = br.ReadInt32();
		league_packet_config.prop_value = br.ReadInt32();
		mail_sender = br.ReadInt64();
		display_num = br.ReadInt32();
	}
}
