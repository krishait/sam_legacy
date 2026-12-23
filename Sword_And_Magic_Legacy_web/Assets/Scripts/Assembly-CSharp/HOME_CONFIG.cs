using System.IO;

public class HOME_CONFIG : DATA_CONFIG
{
	public int house_id;

	public int house_id_name;

	public int house_id_icon;

	public int livable_point;

	public int auction_base_price;

	public float auction_return_rate;

	public int auction_hold_time;

	public int auction_level_limit;

	public float withdraw_rate;

	public float maintain_money_rate;

	public int landmark_type;

	public int villa;

	public int home_active;

	public int near_tp;

	public int sea_view;

	public int yard_area;

	public uint livable_level_config;

	public override void load_data(BinaryReader br)
	{
		house_id = br.ReadInt32();
		house_id_name = br.ReadInt32();
		house_id_icon = br.ReadInt32();
		livable_point = br.ReadInt32();
		auction_base_price = br.ReadInt32();
		auction_return_rate = br.ReadSingle();
		auction_hold_time = br.ReadInt32();
		auction_level_limit = br.ReadInt32();
		withdraw_rate = br.ReadSingle();
		maintain_money_rate = br.ReadSingle();
		landmark_type = br.ReadInt32();
		villa = br.ReadInt32();
		home_active = br.ReadInt32();
		near_tp = br.ReadInt32();
		sea_view = br.ReadInt32();
		yard_area = br.ReadInt32();
		livable_level_config = br.ReadUInt32();
	}
}
