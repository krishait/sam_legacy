using System.IO;

public class MOUNT_CONFIG : DATA_CONFIG
{
	public struct UnLockItem
	{
		public uint unlock_req_item_tid;

		public uint unlock_req_item_num;
	}

	public struct ServantData
	{
		public uint unlock_req_servant_tid;

		public uint unlock_req_servant_level;

		public uint unlock_req_servant_star;
	}

	public struct MountSlot
	{
		public uint quality;

		public int upgrade_cfg_id;
	}

	public struct UnlockMount
	{
		public int id;

		public int status;
	}

	public int mount_quality;

	public uint file_model;

	public uint file_icon;

	public uint prof_mask;

	public float mount_height;

	public int is_attacking_rideoff;

	public int is_attacked_rideoff;

	public int stand_type;

	public uint unlock_stage;

	public uint activate_effect_stage;

	public UnLockItem[] unlock_req_item = new UnLockItem[2];

	public uint is_relate_servant;

	public ServantData[] unlock_req_servant = new ServantData[3];

	public uint unlock_req_mount_num;

	public uint unlock_req_mount_task_id1;

	public uint unlock_req_mount_task_finish_times1;

	public uint unlock_req_mount_task_id2;

	public uint unlock_req_mount_task_finish_times2;

	public UnlockMount[] unlock_mounts = new UnlockMount[3];

	public uint[] stage_mount_ids = new uint[20];

	public uint[] stage_addon_package_ids = new uint[20];

	public uint is_unlock_broadcast;

	public uint min_broadcast_stage;

	public uint time_limit_active_task_tid;

	public uint time_limit_active_task_cnt;

	public uint time_limit;

	public MountSlot[] mount_slot = new MountSlot[5];

	public float CameraDistance;

	public int link_limit;

	public int[] link_actions = new int[5];

	public override void load_data(BinaryReader br)
	{
		mount_quality = br.ReadInt32();
		file_model = br.ReadUInt32();
		file_icon = br.ReadUInt32();
		prof_mask = br.ReadUInt32();
		mount_height = br.ReadSingle();
		is_attacking_rideoff = br.ReadInt32();
		is_attacked_rideoff = br.ReadInt32();
		stand_type = br.ReadInt32();
		unlock_stage = br.ReadUInt32();
		activate_effect_stage = br.ReadUInt32();
		for (int i = 0; i < unlock_req_item.Length; i++)
		{
			unlock_req_item[i].unlock_req_item_tid = br.ReadUInt32();
			unlock_req_item[i].unlock_req_item_num = br.ReadUInt32();
		}
		is_relate_servant = br.ReadUInt32();
		for (int j = 0; j < unlock_req_servant.Length; j++)
		{
			unlock_req_servant[j].unlock_req_servant_tid = br.ReadUInt32();
			unlock_req_servant[j].unlock_req_servant_level = br.ReadUInt32();
			unlock_req_servant[j].unlock_req_servant_star = br.ReadUInt32();
		}
		unlock_req_mount_num = br.ReadUInt32();
		unlock_req_mount_task_id1 = br.ReadUInt32();
		unlock_req_mount_task_finish_times1 = br.ReadUInt32();
		unlock_req_mount_task_id2 = br.ReadUInt32();
		unlock_req_mount_task_finish_times2 = br.ReadUInt32();
		for (int k = 0; k < unlock_mounts.Length; k++)
		{
			unlock_mounts[k] = default(UnlockMount);
			unlock_mounts[k].id = br.ReadInt32();
			unlock_mounts[k].status = br.ReadInt32();
		}
		for (int l = 0; l < stage_mount_ids.Length; l++)
		{
			stage_mount_ids[l] = br.ReadUInt32();
			stage_addon_package_ids[l] = br.ReadUInt32();
		}
		is_unlock_broadcast = br.ReadUInt32();
		min_broadcast_stage = br.ReadUInt32();
		time_limit_active_task_tid = br.ReadUInt32();
		time_limit_active_task_cnt = br.ReadUInt32();
		time_limit = br.ReadUInt32();
		for (int m = 0; m < mount_slot.Length; m++)
		{
			mount_slot[m].quality = br.ReadUInt32();
			mount_slot[m].upgrade_cfg_id = br.ReadInt32();
		}
		CameraDistance = br.ReadSingle();
		link_limit = br.ReadInt32();
		for (int n = 0; n < link_actions.Length; n++)
		{
			link_actions[n] = br.ReadInt32();
		}
	}
}
