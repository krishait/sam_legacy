using System.IO;

public class MILITARY_MEDAL_ESSENCE : DATA_ESSENCE
{
	public int item_type;

	public bool is_experience;

	public uint base_prop_id;

	public int prop_num;

	public uint[] prop_config_id = new uint[6];

	public uint upgrade_config_id;

	public uint decompose_config_id;

	public int max_level;

	public override void load_data(BinaryReader br)
	{
		item_type = br.ReadInt32();
		is_experience = br.ReadInt32() == 1;
		base_prop_id = br.ReadUInt32();
		prop_num = br.ReadInt32();
		for (int i = 0; i < prop_config_id.Length; i++)
		{
			prop_config_id[i] = br.ReadUInt32();
		}
		upgrade_config_id = br.ReadUInt32();
		decompose_config_id = br.ReadUInt32();
		max_level = br.ReadInt32();
	}
}
