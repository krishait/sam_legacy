using System.IO;

public class HORCRUX_CONFIG : DATA_CONFIG
{
	public class weapon_model
	{
		public uint file_model_male;

		public uint file_model_female;

		public uint file_model_male_l;

		public uint file_model_female_l;

		public void load_data(BinaryReader br)
		{
			file_model_male = br.ReadUInt32();
			file_model_female = br.ReadUInt32();
			file_model_male_l = br.ReadUInt32();
			file_model_female_l = br.ReadUInt32();
		}
	}

	public class UnlockItem
	{
		public uint unlock_req_item_tid;

		public uint unlock_req_item_num;

		public void load_data(BinaryReader br)
		{
			unlock_req_item_tid = br.ReadUInt32();
			unlock_req_item_num = br.ReadUInt32();
		}
	}

	public class UnlockTask
	{
		public uint unlock_taskId;

		public uint task_num;

		public uint task_desc_id;

		public void load_data(BinaryReader br)
		{
			unlock_taskId = br.ReadUInt32();
			task_num = br.ReadUInt32();
			task_desc_id = br.ReadUInt32();
		}
	}

	public class UnlockHorcrux
	{
		public uint id;

		public int status;

		public void load_data(BinaryReader br)
		{
			id = br.ReadUInt32();
			status = br.ReadInt32();
		}
	}

	public int file_icon;

	public weapon_model warrior_weapon;

	public weapon_model demon_weapon;

	public weapon_model mage_weapon;

	public weapon_model dancer_weapon;

	public weapon_model archer_weapon;

	public weapon_model duelist_weapon;

	public uint activate_effect_stage;

	public UnlockItem[] unlockItems = new UnlockItem[2];

	public int activeStage;

	public uint unlock_req_horcrux_num;

	public UnlockTask[] unlockTasks = new UnlockTask[2];

	public UnlockHorcrux unlock_horcrux;

	public int maxStage;

	public uint[] horcruxStageIds = new uint[20];

	public uint[] stage_addon_package_ids = new uint[20];

	public override void load_data(BinaryReader br)
	{
		file_icon = br.ReadInt32();
		warrior_weapon = new weapon_model();
		warrior_weapon.load_data(br);
		mage_weapon = new weapon_model();
		mage_weapon.load_data(br);
		demon_weapon = new weapon_model();
		demon_weapon.load_data(br);
		dancer_weapon = new weapon_model();
		dancer_weapon.load_data(br);
		archer_weapon = new weapon_model();
		archer_weapon.load_data(br);
		duelist_weapon = new weapon_model();
		duelist_weapon.load_data(br);
		activate_effect_stage = br.ReadUInt32();
		for (int i = 0; i < unlockItems.Length; i++)
		{
			unlockItems[i] = new UnlockItem();
			unlockItems[i].load_data(br);
		}
		activeStage = br.ReadInt32();
		unlock_req_horcrux_num = br.ReadUInt32();
		for (int j = 0; j < unlockTasks.Length; j++)
		{
			unlockTasks[j] = new UnlockTask();
			unlockTasks[j].load_data(br);
		}
		unlock_horcrux = new UnlockHorcrux();
		unlock_horcrux.load_data(br);
		maxStage = br.ReadInt32();
		for (int k = 0; k < horcruxStageIds.Length; k++)
		{
			horcruxStageIds[k] = br.ReadUInt32();
			stage_addon_package_ids[k] = br.ReadUInt32();
		}
	}
}
