using System.IO;

public class LATTICE_HORCRUX_CONFIG : DATA_CONFIG
{
	public class latticeAttr
	{
		public bool attr_isOpen;

		public int unlock_horcrux_id;

		public int unlock_horcrux_level;

		public int unlock_item_id;

		public int unlock_item_num;

		public int attr_id;
	}

	public class UpgradeInfo
	{
		public int item_id;

		public int item_num;

		public float success_rate;

		public float add_persent;
	}

	public int horcrux_id;

	public latticeAttr[] attrs = new latticeAttr[8];

	public UpgradeInfo[] upgradeInfo = new UpgradeInfo[15];

	public int[] power_up_item_id = new int[15];

	public int[] power_up_item_num = new int[15];

	public float[] power_up_success_rate = new float[15];

	public float[] power_up_value_promotion = new float[15];

	public int wash_edge_item_id;

	public int wash_edge_cost_num;

	public int lock_edge_item_id;

	public int lock_one_edge_cost_num;

	public int lock_two_edge_cost_num;

	public int max_same_color_link_skill_id;

	public int[] max_same_color_link_level = new int[10];

	public int power_up_skill_id;

	public int[] power_up_level = new int[10];

	public override void load_data(BinaryReader br)
	{
		horcrux_id = br.ReadInt32();
		for (int i = 0; i < attrs.Length; i++)
		{
			attrs[i] = new latticeAttr();
			attrs[i].attr_isOpen = br.ReadInt32() > 0;
			attrs[i].unlock_horcrux_id = horcrux_id;
			attrs[i].unlock_horcrux_level = br.ReadInt32();
			attrs[i].unlock_item_id = br.ReadInt32();
			attrs[i].unlock_item_num = br.ReadInt32();
			attrs[i].attr_id = br.ReadInt32();
		}
		for (int j = 0; j < upgradeInfo.Length; j++)
		{
			upgradeInfo[j] = new UpgradeInfo();
			power_up_item_id[j] = (upgradeInfo[j].item_id = br.ReadInt32());
			power_up_item_num[j] = (upgradeInfo[j].item_num = br.ReadInt32());
			power_up_success_rate[j] = (upgradeInfo[j].success_rate = br.ReadSingle());
			power_up_value_promotion[j] = (upgradeInfo[j].add_persent = br.ReadSingle());
		}
		wash_edge_item_id = br.ReadInt32();
		wash_edge_cost_num = br.ReadInt32();
		lock_edge_item_id = br.ReadInt32();
		lock_one_edge_cost_num = br.ReadInt32();
		lock_two_edge_cost_num = br.ReadInt32();
		max_same_color_link_skill_id = br.ReadInt32();
		for (int k = 0; k < max_same_color_link_level.Length; k++)
		{
			max_same_color_link_level[k] = br.ReadInt32();
		}
		power_up_skill_id = br.ReadInt32();
		for (int l = 0; l < power_up_level.Length; l++)
		{
			power_up_level[l] = br.ReadInt32();
		}
	}
}
