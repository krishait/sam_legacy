using System.IO;

public class PATH_MOVE_CONFIG : DATA_CONFIG
{
	public class CHECK_POINT
	{
		public uint path_id;

		public int move_env;

		public int stay_time_on_end;

		public int get_buff_on_start;

		public int remove_buff_on_end;

		public int mapid;

		public uint qte_id;

		public int model_use_type;

		public uint path_move_model;
	}

	public const int MOVE_ENV_GROUND = 0;

	public const int MOVE_ENV_STANDFLY = 1;

	public const int MOVE_ENV_SITFLY = 2;

	public const int MODEL_USE_CURRENT = 0;

	public const int MODEL_USE_CHANGE = 1;

	public const int MODEL_USE_RIDE = 2;

	public const int CHECK_POINT_NUM_MAX = 5;

	public CHECK_POINT[] check_points = new CHECK_POINT[5];

	public int failed_back_to_mapid;

	public float failed_back_to_pos_x;

	public float failed_back_to_pos_y;

	public float failed_back_to_pos_z;

	public int get_buff_on_finished;

	public uint is_change_cam_param;

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < check_points.Length; i++)
		{
			CHECK_POINT cHECK_POINT = new CHECK_POINT();
			cHECK_POINT.path_id = br.ReadUInt32();
			cHECK_POINT.move_env = br.ReadInt32();
			cHECK_POINT.stay_time_on_end = br.ReadInt32();
			cHECK_POINT.get_buff_on_start = br.ReadInt32();
			cHECK_POINT.remove_buff_on_end = br.ReadInt32();
			cHECK_POINT.mapid = br.ReadInt32();
			cHECK_POINT.qte_id = br.ReadUInt32();
			cHECK_POINT.model_use_type = br.ReadInt32();
			cHECK_POINT.path_move_model = br.ReadUInt32();
			check_points[i] = cHECK_POINT;
		}
		failed_back_to_mapid = br.ReadInt32();
		failed_back_to_pos_x = br.ReadSingle();
		failed_back_to_pos_y = br.ReadSingle();
		failed_back_to_pos_z = br.ReadSingle();
		get_buff_on_finished = br.ReadInt32();
		is_change_cam_param = br.ReadUInt32();
	}
}
