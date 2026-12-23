using System.IO;

public class MARRIED_CONFIG : DATA_CONFIG
{
	public class wedding
	{
		public int facede;

		public int size;

		public int invitation_cost;

		public int invitation_id;

		public int invitation_str;

		public int award_repu;

		public int award_repu_num;

		public int cost_type;

		public int cost_num;

		public int upgrade_type;

		public int upgrade_num;

		public void load_data(BinaryReader br)
		{
			facede = br.ReadInt32();
			size = br.ReadInt32();
			invitation_cost = br.ReadInt32();
			invitation_id = br.ReadInt32();
			invitation_str = br.ReadInt32();
			award_repu = br.ReadInt32();
			award_repu_num = br.ReadInt32();
			cost_type = br.ReadInt32();
			cost_num = br.ReadInt32();
			upgrade_type = br.ReadInt32();
			upgrade_num = br.ReadInt32();
		}
	}

	public class stage
	{
		public int arrive_cd;

		public int arrive_progress_sec;

		public int ring_id;

		public void load_data(BinaryReader br)
		{
			arrive_cd = br.ReadInt32();
			arrive_progress_sec = br.ReadInt32();
			ring_id = br.ReadInt32();
		}
	}

	public class MarryStage
	{
		public string name;

		public int min;

		public int max;
	}

	public int engage_item_id;

	public int engage_item_num;

	public int engage_role_lv;

	public int marry_item_id;

	public int marry_item_num;

	public int marry_reputation;

	public int marry_dressId;

	public wedding[] weddings = new wedding[2];

	public int path_id;

	public float[] male_path_end_pos = new float[3];

	public float[] female_path_end_pos = new float[3];

	public int world_tid;

	public int cruise_duration;

	public float cruise_speed;

	public int end_timeout;

	public int mine_id;

	public int marry_broadcast_id;

	public int gift_boradcast_id;

	public int divorce_timeout;

	public int remove_engagement_timeout;

	public int[] skills = new int[3];

	public stage[] stages = new stage[5];

	public int engage_timeout;

	public int marry_timeout;

	public int marry_task_id;

	public int marry_title;

	public MarryStage[] marryStages = new MarryStage[5];

	public override void load_data(BinaryReader br)
	{
		engage_item_id = br.ReadInt32();
		engage_item_num = br.ReadInt32();
		engage_role_lv = br.ReadInt32();
		marry_item_id = br.ReadInt32();
		marry_item_num = br.ReadInt32();
		marry_reputation = br.ReadInt32();
		marry_dressId = br.ReadInt32();
		for (int i = 0; i < weddings.Length; i++)
		{
			weddings[i] = new wedding();
			weddings[i].load_data(br);
		}
		path_id = br.ReadInt32();
		for (int j = 0; j < male_path_end_pos.Length; j++)
		{
			male_path_end_pos[j] = br.ReadSingle();
		}
		for (int k = 0; k < female_path_end_pos.Length; k++)
		{
			female_path_end_pos[k] = br.ReadSingle();
		}
		world_tid = br.ReadInt32();
		cruise_duration = br.ReadInt32();
		cruise_speed = br.ReadSingle();
		end_timeout = br.ReadInt32();
		mine_id = br.ReadInt32();
		marry_broadcast_id = br.ReadInt32();
		gift_boradcast_id = br.ReadInt32();
		divorce_timeout = br.ReadInt32();
		remove_engagement_timeout = br.ReadInt32();
		for (int l = 0; l < skills.Length; l++)
		{
			skills[l] = br.ReadInt32();
		}
		for (int m = 0; m < stages.Length; m++)
		{
			stages[m] = new stage();
			stages[m].load_data(br);
		}
		engage_timeout = br.ReadInt32();
		marry_timeout = br.ReadInt32();
		marry_task_id = br.ReadInt32();
		marry_title = br.ReadInt32();
		for (int n = 0; n < marryStages.Length; n++)
		{
			marryStages[n] = new MarryStage();
			uint idName = br.ReadUInt32();
			marryStages[n].name = dataman.GetNameByID(ID_SPACE.ID_SPACE_CONFIG, idName);
			marryStages[n].min = br.ReadInt32();
			marryStages[n].max = br.ReadInt32();
		}
	}
}
