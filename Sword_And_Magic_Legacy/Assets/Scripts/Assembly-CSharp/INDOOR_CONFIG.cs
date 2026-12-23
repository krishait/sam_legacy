using System.IO;

public class INDOOR_CONFIG : DATA_CONFIG
{
	public int home_type;

	public int home_instance_id;

	public int landmark_mask;

	public int livable_point;

	public int weekly_maintain_money;

	public int investment_upperlimit;

	public int price;

	public float priceCompensate;

	public int default_wall_tid;

	public int default_ceiling_tid;

	public int default_floot_tid;

	public int default_window_tid;

	public int default_door_tid;

	public int default_light_tid;

	public int default_fireplace_tid;

	public float refresh_point_x;

	public float refresh_point_z;

	public float refresh_radius;

	public int indoor_area;

	public override void load_data(BinaryReader br)
	{
		home_type = br.ReadInt32();
		home_instance_id = br.ReadInt32();
		landmark_mask = br.ReadInt32();
		livable_point = br.ReadInt32();
		weekly_maintain_money = br.ReadInt32();
		investment_upperlimit = br.ReadInt32();
		price = br.ReadInt32();
		priceCompensate = br.ReadSingle();
		default_wall_tid = br.ReadInt32();
		default_ceiling_tid = br.ReadInt32();
		default_floot_tid = br.ReadInt32();
		default_window_tid = br.ReadInt32();
		default_door_tid = br.ReadInt32();
		default_light_tid = br.ReadInt32();
		default_fireplace_tid = br.ReadInt32();
		refresh_point_x = br.ReadSingle();
		refresh_point_z = br.ReadSingle();
		refresh_radius = br.ReadSingle();
		indoor_area = br.ReadInt32();
	}
}
