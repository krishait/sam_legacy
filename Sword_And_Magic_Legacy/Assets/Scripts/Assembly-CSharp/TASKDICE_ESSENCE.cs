using System.IO;

public class TASKDICE_ESSENCE : DATA_ESSENCE
{
	public struct taskDiceInfo
	{
		public uint id;

		public float probability;
	}

	public bool direct_route;

	public int id_instance;

	public int center_x;

	public int center_y;

	public int center_z;

	public int half_len_x;

	public int half_len_y;

	public int half_len_z;

	public int file_hint_model_id;

	public string file_hint_mode_path;

	public int common_cool_type;

	public int common_cool_time;

	public bool consume_after_use;

	public int vocation_action_type;

	public string action;

	public string riding_action;

	public uint progress_desc_id;

	public string progress_desc;

	public int time_intonate;

	public bool is_notify_when_available;

	public bool is_exclusive_for_league;

	public uint help_info_id;

	public string help_info;

	public uint help_info2_id;

	public string help_info2;

	public bool voice_help;

	public uint voice_file;

	public taskDiceInfo[] task_lists = new taskDiceInfo[32];

	public override void load_data(BinaryReader br)
	{
		direct_route = br.ReadUInt32() != 0;
		id_instance = br.ReadInt32();
		center_x = br.ReadInt32();
		center_y = br.ReadInt32();
		center_z = br.ReadInt32();
		half_len_x = br.ReadInt32();
		half_len_y = br.ReadInt32();
		half_len_z = br.ReadInt32();
		file_hint_model_id = br.ReadInt32();
		file_hint_mode_path = dataman.GetPathByID((uint)file_hint_model_id);
		common_cool_type = br.ReadInt32();
		common_cool_time = br.ReadInt32();
		consume_after_use = br.ReadInt32() != 0;
		vocation_action_type = br.ReadInt32();
		action = CommonUtility.ReadUnicodeString(br, 16);
		riding_action = CommonUtility.ReadUnicodeString(br, 16);
		progress_desc_id = br.ReadUInt32();
		progress_desc = dataman.GetTextByID(progress_desc_id);
		time_intonate = br.ReadInt32();
		is_notify_when_available = br.ReadUInt32() != 0;
		is_exclusive_for_league = br.ReadUInt32() != 0;
		help_info_id = br.ReadUInt32();
		help_info = dataman.GetTextByID(help_info_id);
		help_info2_id = br.ReadUInt32();
		help_info2 = dataman.GetTextByID(help_info2_id);
		voice_help = br.ReadInt32() != 0;
		voice_file = br.ReadUInt32();
		for (int i = 0; i < 32; i++)
		{
			task_lists[i] = default(taskDiceInfo);
			task_lists[i].id = br.ReadUInt32();
			task_lists[i].probability = br.ReadSingle();
		}
	}
}
