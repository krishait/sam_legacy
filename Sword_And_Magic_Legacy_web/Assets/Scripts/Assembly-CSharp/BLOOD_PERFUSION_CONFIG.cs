using System.IO;

public class BLOOD_PERFUSION_CONFIG : DATA_CONFIG
{
	public class CostItem
	{
		public int[] id = new int[12];

		public int num;
	}

	public class SwitchCostItem
	{
		public int id;

		public int num;
	}

	public class FillingLevelUp
	{
		public int max_addon;

		public uint nameId;

		public string name;
	}

	public int refresh_skill_type_interval;

	public int max_random_fuse_value;

	public int min_random_fuse_value;

	public int max_filling_value;

	public float fightvalue_per_addon;

	public int perfusion_cost_money;

	public CostItem[] costItems = new CostItem[2];

	public SwitchCostItem[] switchCost = new SwitchCostItem[1];

	public float[] filling_times_coefficient = new float[3];

	public float[] filling_level_coefficient = new float[3];

	public FillingLevelUp[] fillingLevelUps = new FillingLevelUp[12];

	public override void load_data(BinaryReader br)
	{
		refresh_skill_type_interval = br.ReadInt32();
		max_random_fuse_value = br.ReadInt32();
		min_random_fuse_value = br.ReadInt32();
		max_filling_value = br.ReadInt32();
		fightvalue_per_addon = br.ReadSingle();
		perfusion_cost_money = br.ReadInt32();
		for (int i = 0; i < costItems.Length; i++)
		{
			costItems[i] = new CostItem();
			for (int j = 0; j < costItems[i].id.Length; j++)
			{
				costItems[i].id[j] = br.ReadInt32();
			}
			costItems[i].num = br.ReadInt32();
		}
		for (int k = 0; k < switchCost.Length; k++)
		{
			switchCost[k] = new SwitchCostItem();
			switchCost[k].id = br.ReadInt32();
			switchCost[k].num = br.ReadInt32();
		}
		for (int l = 0; l < filling_times_coefficient.Length; l++)
		{
			filling_times_coefficient[l] = br.ReadSingle();
		}
		for (int m = 0; m < filling_level_coefficient.Length; m++)
		{
			filling_level_coefficient[m] = br.ReadSingle();
		}
		for (int n = 0; n < fillingLevelUps.Length; n++)
		{
			fillingLevelUps[n] = new FillingLevelUp();
			fillingLevelUps[n].max_addon = br.ReadInt32();
			fillingLevelUps[n].nameId = br.ReadUInt32();
			fillingLevelUps[n].name = dataman.GetTextByID(fillingLevelUps[n].nameId);
		}
	}
}
