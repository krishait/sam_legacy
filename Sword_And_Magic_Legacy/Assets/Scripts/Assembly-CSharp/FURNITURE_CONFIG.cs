using System.IO;

public class FURNITURE_CONFIG : DATA_CONFIG
{
	public enum BuyType
	{
		ONLY_HOME_COIN = 0,
		ONLY_CASH = 1,
		HOME_COIN_FIRST = 2,
		COMPOSE = 3
	}

	public enum InteractEvent
	{
		NONE = 0,
		ADD_VITAL = 1
	}

	public class HH_INTERACT
	{
		public int beginning_operation;

		public int ending_operation;

		public int circular_operation;

		public int circular_sound;

		public int personal_beginning_operation;

		public int personal_ending_operation;

		public int personal_circular_operation;

		public int end_face_to;

		public void load_data(BinaryReader br)
		{
			beginning_operation = br.ReadInt32();
			ending_operation = br.ReadInt32();
			circular_operation = br.ReadInt32();
			circular_sound = br.ReadInt32();
			personal_beginning_operation = br.ReadInt32();
			personal_ending_operation = br.ReadInt32();
			personal_circular_operation = br.ReadInt32();
			end_face_to = br.ReadInt32();
		}
	}

	public int furniture_type;

	public long put_mask;

	public float height;

	public int put_type;

	public int covered_access;

	public int livable_value;

	public int home_type;

	public int buy_type;

	public int price;

	public int[] mixture = new int[3];

	public int[] mixture_number = new int[3];

	public int mixture_price;

	public int need_livable;

	public uint icon_id;

	public uint model_path;

	public uint convex_hull_id;

	public uint valid_put_sound;

	public uint invalid_put_sound;

	public uint select_sound;

	public int interaction_number;

	public int beginning_operation;

	public int ending_operation;

	public HH_INTERACT[] interation_infos = new HH_INTERACT[3];

	public int furniture_interact_event;

	public int furniture_interact_event_cost;

	public override void load_data(BinaryReader br)
	{
		furniture_type = br.ReadInt32();
		put_mask = br.ReadInt64();
		height = br.ReadSingle();
		put_type = br.ReadInt32();
		covered_access = br.ReadInt32();
		livable_value = br.ReadInt32();
		home_type = br.ReadInt32();
		buy_type = br.ReadInt32();
		price = br.ReadInt32();
		for (int i = 0; i < mixture.Length; i++)
		{
			mixture[i] = br.ReadInt32();
		}
		for (int j = 0; j < mixture_number.Length; j++)
		{
			mixture_number[j] = br.ReadInt32();
		}
		mixture_price = br.ReadInt32();
		need_livable = br.ReadInt32();
		icon_id = br.ReadUInt32();
		model_path = br.ReadUInt32();
		convex_hull_id = br.ReadUInt32();
		valid_put_sound = br.ReadUInt32();
		invalid_put_sound = br.ReadUInt32();
		select_sound = br.ReadUInt32();
		interaction_number = br.ReadInt32();
		beginning_operation = br.ReadInt32();
		ending_operation = br.ReadInt32();
		for (int k = 0; k < interation_infos.Length; k++)
		{
			interation_infos[k] = new HH_INTERACT();
			interation_infos[k].load_data(br);
		}
		furniture_interact_event = br.ReadInt32();
		furniture_interact_event_cost = br.ReadInt32();
	}
}
