using System.IO;

public class WING_CONFIG : DATA_CONFIG
{
	public class TimeLimitActive
	{
		public uint time_limit_active_task_tid;

		public uint time_limit_active_task_cnt;
	}

	public uint file_model;

	public uint prof_mask;

	public uint unlock_level;

	public uint unlock_task_id;

	public uint unlock_task_cnt;

	public uint unlock_front_id;

	public uint active_back_id;

	public uint is_active_effect;

	public uint upgrade_tid;

	public uint show_time;

	public uint hide_time;

	public uint fadeIn_time;

	public uint fadeOut_time;

	public int is_time_limit_unlock;

	public int is_time_limit_active;

	public TimeLimitActive[] time_limit_active;

	public int time_limit_unlock_vip_level;

	public int time_limit_active_vip_level;

	public uint time_limit;

	public uint is_unlock_broadcast;

	public uint quenching_tid;

	public bool is_use_substitue;

	public override void load_data(BinaryReader br)
	{
		file_model = br.ReadUInt32();
		prof_mask = br.ReadUInt32();
		unlock_level = br.ReadUInt32();
		unlock_task_id = br.ReadUInt32();
		unlock_task_cnt = br.ReadUInt32();
		unlock_front_id = br.ReadUInt32();
		active_back_id = br.ReadUInt32();
		is_active_effect = br.ReadUInt32();
		upgrade_tid = br.ReadUInt32();
		show_time = br.ReadUInt32();
		hide_time = br.ReadUInt32();
		fadeIn_time = br.ReadUInt32();
		fadeOut_time = br.ReadUInt32();
		is_time_limit_unlock = br.ReadInt32();
		is_time_limit_active = br.ReadInt32();
		time_limit_active = new TimeLimitActive[2];
		for (int i = 0; i < time_limit_active.Length; i++)
		{
			time_limit_active[i] = new TimeLimitActive();
			time_limit_active[i].time_limit_active_task_tid = br.ReadUInt32();
			time_limit_active[i].time_limit_active_task_cnt = br.ReadUInt32();
		}
		time_limit_unlock_vip_level = br.ReadInt32();
		time_limit_active_vip_level = br.ReadInt32();
		time_limit = br.ReadUInt32();
		is_unlock_broadcast = br.ReadUInt32();
		quenching_tid = br.ReadUInt32();
		is_use_substitue = br.ReadInt32() == 1;
	}
}
