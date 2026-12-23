using System.IO;

public class COMMON_CULTIVATE_PACKAGE_CONFIG : DATA_CONFIG
{
	public struct AddonOpenInfo
	{
		public uint addon_package_config_id;

		public int open_stage;
	}

	public uint unlock_task_id;

	public uint unlock_item_id;

	public int unlock_item_num;

	public int unlock_system_type;

	public uint unlock_system_id;

	public int unlock_system_status;

	public int active_stage;

	public int max_stage;

	public AddonOpenInfo[] addon_open_info = new AddonOpenInfo[6];

	public uint[] cultivate_stage_config_ids = new uint[12];

	public uint[] stage_addon_package_ids = new uint[12];

	public override void load_data(BinaryReader br)
	{
		unlock_task_id = br.ReadUInt32();
		unlock_item_id = br.ReadUInt32();
		unlock_item_num = br.ReadInt32();
		unlock_system_type = br.ReadInt32();
		unlock_system_id = br.ReadUInt32();
		unlock_system_status = br.ReadInt32();
		active_stage = br.ReadInt32();
		max_stage = br.ReadInt32();
		for (int i = 0; i < addon_open_info.Length; i++)
		{
			addon_open_info[i].addon_package_config_id = br.ReadUInt32();
			addon_open_info[i].open_stage = br.ReadInt32();
		}
		for (int j = 0; j < cultivate_stage_config_ids.Length; j++)
		{
			cultivate_stage_config_ids[j] = br.ReadUInt32();
			stage_addon_package_ids[j] = br.ReadUInt32();
		}
	}
}
