using System.IO;

public class SUBOBJ_CONFIG : DATA_CONFIG
{
	public int move_target_type;

	public int move_type;

	public int move_perform_type;

	public float init_speed;

	public float acceleration;

	public float min_speed;

	public float max_speed;

	public float stop_distance;

	public int behavier_when_stop;

	public float back_delay;

	public float circle_angular_speed;

	public float circle_init_radius;

	public float circle_radius_inc_speed;

	public float circle_max_radius;

	public float circlr_min_radius;

	public int trigger_process_target;

	public bool circle_clockwise;

	public int collide_process_target;

	public int collide_trigger_porcess_id;

	public float collide_radius;

	public int collide_trigger_type;

	public int collide_trigger_interval;

	public int timer_process_target;

	public int timer_trigger_process_id;

	public int timer_trigger_init_delay;

	public int timer_trigger_loop_interval;

	public int arrive_dst_process_target;

	public int arrive_dest_trigger_process_id;

	public int return_dst_process_target;

	public int return_dest_trigger_process_id;

	public int remote_trgger_process_target;

	public int remote_trigger_skill_id;

	public int remove_trigger_process_id;

	public int same_target_take_effect_count_max;

	public string initActName;

	public int imitate_type;

	public string disappearActName;

	public int disappearTimeInMillisec;

	public int living_time;

	public float living_distance;

	public int living_count;

	public int disappear_node;

	public int disappear_with_master;

	public int limit_type;

	public int limit_group;

	public int limit_count;

	public override void load_data(BinaryReader br)
	{
		move_target_type = br.ReadInt32();
		move_type = br.ReadInt32();
		move_perform_type = br.ReadInt32();
		init_speed = br.ReadSingle();
		acceleration = br.ReadSingle();
		min_speed = br.ReadSingle();
		max_speed = br.ReadSingle();
		stop_distance = br.ReadSingle();
		behavier_when_stop = br.ReadInt32();
		back_delay = br.ReadSingle();
		circle_angular_speed = br.ReadSingle();
		circle_init_radius = br.ReadSingle();
		circle_radius_inc_speed = br.ReadSingle();
		circle_max_radius = br.ReadSingle();
		circlr_min_radius = br.ReadSingle();
		circle_clockwise = br.ReadInt32() == 0;
		collide_process_target = br.ReadInt32();
		collide_trigger_porcess_id = br.ReadInt32();
		collide_radius = br.ReadSingle();
		collide_trigger_type = br.ReadInt32();
		collide_trigger_interval = br.ReadInt32();
		timer_process_target = br.ReadInt32();
		timer_trigger_process_id = br.ReadInt32();
		timer_trigger_init_delay = br.ReadInt32();
		timer_trigger_loop_interval = br.ReadInt32();
		arrive_dst_process_target = br.ReadInt32();
		arrive_dest_trigger_process_id = br.ReadInt32();
		return_dst_process_target = br.ReadInt32();
		return_dest_trigger_process_id = br.ReadInt32();
		remote_trgger_process_target = br.ReadInt32();
		remote_trigger_skill_id = br.ReadInt32();
		remove_trigger_process_id = br.ReadInt32();
		same_target_take_effect_count_max = br.ReadInt32();
		initActName = CommonUtility.ReadUnicodeString(br, 16);
		imitate_type = br.ReadInt32();
		disappearActName = CommonUtility.ReadUnicodeString(br, 16);
		disappearTimeInMillisec = br.ReadInt32();
		living_time = br.ReadInt32();
		living_distance = br.ReadSingle();
		living_count = br.ReadInt32();
		disappear_node = br.ReadInt32();
		disappear_with_master = br.ReadInt32();
		limit_type = br.ReadInt32();
		limit_group = br.ReadInt32();
		limit_count = br.ReadInt32();
	}
}
