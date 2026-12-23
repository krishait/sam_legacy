using System.IO;

public class EQUIP_TRAIN_CONFIG : DATA_CONFIG
{
	public int train_req_item_id;

	public int train_req_item_num;

	public int train_req_money;

	public float train_success_ratio;

	public int prop_num;

	public int prop_star_max;

	public float prop_per_star_add;

	public int advance_req_item_id;

	public int advance_req_item_num;

	public int advance_req_money;

	public float advance_success_ratio;

	public int advance_bless_top;

	public int advance_failed_min_bless;

	public int advance_faild_max_bless;

	public float per_bless_return_materials;

	public float reinforce_prop_add;

	public float gem_prop_add;

	public float refine_prop_add;

	public override void load_data(BinaryReader br)
	{
		train_req_item_id = br.ReadInt32();
		train_req_item_num = br.ReadInt32();
		train_req_money = br.ReadInt32();
		train_success_ratio = br.ReadSingle();
		prop_num = br.ReadInt32();
		prop_star_max = br.ReadInt32();
		prop_per_star_add = br.ReadSingle();
		advance_req_item_id = br.ReadInt32();
		advance_req_item_num = br.ReadInt32();
		advance_req_money = br.ReadInt32();
		advance_success_ratio = br.ReadSingle();
		advance_bless_top = br.ReadInt32();
		advance_failed_min_bless = br.ReadInt32();
		advance_faild_max_bless = br.ReadInt32();
		per_bless_return_materials = br.ReadSingle();
		reinforce_prop_add = br.ReadSingle();
		gem_prop_add = br.ReadSingle();
		refine_prop_add = br.ReadSingle();
	}
}
