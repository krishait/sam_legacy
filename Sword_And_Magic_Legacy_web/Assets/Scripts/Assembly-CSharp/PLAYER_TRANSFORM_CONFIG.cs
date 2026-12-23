using System.IO;

public class PLAYER_TRANSFORM_CONFIG : DATA_CONFIG
{
	public class Player_Transform_AwardInfo
	{
		public int threshold;

		public int award_each_birth_item_num;

		public int award_item_tid;

		public int award_item_num;

		public void load_data(BinaryReader br)
		{
			threshold = br.ReadInt32();
			award_each_birth_item_num = br.ReadInt32();
			award_item_tid = br.ReadInt32();
			award_item_num = br.ReadInt32();
		}
	}

	public int instance_tid;

	public int killer_score;

	public int each_birth_item_tid;

	public int each_birth_item_max_num;

	public Player_Transform_AwardInfo[] award_infos = new Player_Transform_AwardInfo[5];

	public override void load_data(BinaryReader br)
	{
		instance_tid = br.ReadInt32();
		killer_score = br.ReadInt32();
		each_birth_item_tid = br.ReadInt32();
		each_birth_item_max_num = br.ReadInt32();
		for (int i = 0; i < award_infos.Length; i++)
		{
			award_infos[i] = new Player_Transform_AwardInfo();
			award_infos[i].load_data(br);
		}
	}
}
