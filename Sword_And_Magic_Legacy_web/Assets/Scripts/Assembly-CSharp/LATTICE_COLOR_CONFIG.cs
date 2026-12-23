using System.IO;

public class LATTICE_COLOR_CONFIG : DATA_CONFIG
{
	public struct color_conf
	{
		public int addon_package_id;

		public int init_weight;

		public int lock_one_edge_weight;

		public int lock_two_edge_weight;
	}

	public color_conf[] color_info = new color_conf[5];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < color_info.Length; i++)
		{
			color_info[i] = default(color_conf);
			color_info[i].addon_package_id = br.ReadInt32();
			color_info[i].init_weight = br.ReadInt32();
			color_info[i].lock_one_edge_weight = br.ReadInt32();
			color_info[i].lock_two_edge_weight = br.ReadInt32();
		}
	}
}
