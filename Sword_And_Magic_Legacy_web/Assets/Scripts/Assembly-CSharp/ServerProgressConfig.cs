using System.IO;

public class ServerProgressConfig : DATA_CONFIG
{
	public class ServerProgress
	{
		public int top_n;

		public int top_arerage_level;

		public int exp_bonus_level_min;

		public int exp_bonus_level_max;

		public float exp_bonus_ratio;

		public int faction_open;

		public int reserved_func_open;

		public int[] player_playing_mail_ids = new int[10];

		public void load_data(BinaryReader br)
		{
			top_n = br.ReadInt32();
			top_arerage_level = br.ReadInt32();
			exp_bonus_level_min = br.ReadInt32();
			exp_bonus_level_max = br.ReadInt32();
			exp_bonus_ratio = br.ReadSingle();
			faction_open = br.ReadInt32();
			reserved_func_open = br.ReadInt32();
			for (int i = 0; i < player_playing_mail_ids.Length; i++)
			{
				player_playing_mail_ids[i] = br.ReadInt32();
			}
		}
	}

	public ServerProgress[] progress = new ServerProgress[10];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < progress.Length; i++)
		{
			progress[i] = new ServerProgress();
			progress[i].load_data(br);
		}
	}
}
