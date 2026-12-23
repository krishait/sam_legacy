using System.IO;

public class EQUIPSOUL_ESSENCE : DATA_ESSENCE
{
	public struct addon_prop_init
	{
		public uint num;

		public float prob;
	}

	public uint equip_soul_mask;

	public uint equip_soul_stars;

	public uint id_base_prop;

	public uint num_addon_prop;

	public uint id_addon_prop;

	public addon_prop_init[] add_prop = new addon_prop_init[4];

	public bool is_suit;

	public uint id_suit;

	public uint max_upgrade_level;

	public uint id_enhance_conf;

	public uint id_decompose_conf;

	public uint star_icon_path;

	public override void load_data(BinaryReader br)
	{
		equip_soul_mask = br.ReadUInt32();
		equip_soul_stars = br.ReadUInt32();
		id_base_prop = br.ReadUInt32();
		num_addon_prop = br.ReadUInt32();
		id_addon_prop = br.ReadUInt32();
		for (int i = 0; i < add_prop.Length; i++)
		{
			add_prop[i].num = br.ReadUInt32();
			add_prop[i].prob = br.ReadSingle();
		}
		is_suit = br.ReadInt32() > 0;
		id_suit = br.ReadUInt32();
		max_upgrade_level = br.ReadUInt32();
		id_enhance_conf = br.ReadUInt32();
		id_decompose_conf = br.ReadUInt32();
		star_icon_path = br.ReadUInt32();
	}
}
