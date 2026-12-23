using System.IO;

public class ENHANCE_ITEM_ESSENCE : DATA_ESSENCE
{
	public class Upgrade
	{
		public float prob;

		public int gold;

		public uint fail_lv_drop;
	}

	public uint equip_mask;

	public int equip_lv_min;

	public int equip_lv_max;

	public int enhance_lv_min;

	public int enhance_lv_max;

	private Upgrade[] upgrades = new Upgrade[15];

	public override void load_data(BinaryReader br)
	{
		equip_mask = br.ReadUInt32();
		equip_lv_min = br.ReadInt32();
		equip_lv_max = br.ReadInt32();
		enhance_lv_min = br.ReadInt32();
		enhance_lv_max = br.ReadInt32();
		for (int i = 0; i < upgrades.Length; i++)
		{
			upgrades[i] = new Upgrade();
			upgrades[i].prob = br.ReadSingle();
			upgrades[i].gold = br.ReadInt32();
			upgrades[i].fail_lv_drop = br.ReadUInt32();
		}
	}
}
