using System.IO;

public class SERVANT_EQUIP_ESSENCE : DATA_ESSENCE
{
	public struct ServantAddon
	{
		public int type;

		public int value;

		public int power;
	}

	public int equip_mask;

	public ServantAddon[] servant_addons = new ServantAddon[2];

	public uint[] addon_package_ids = new uint[2];

	public uint suit_id;

	public uint upgrade_config_id;

	public uint decompose_config_id;

	public int max_level;

	public bool is_piece;

	public override void load_data(BinaryReader br)
	{
		equip_mask = br.ReadInt32();
		for (int i = 0; i < servant_addons.Length; i++)
		{
			servant_addons[i].type = br.ReadInt32();
			servant_addons[i].value = br.ReadInt32();
			servant_addons[i].power = br.ReadInt32();
		}
		for (int j = 0; j < addon_package_ids.Length; j++)
		{
			addon_package_ids[j] = br.ReadUInt32();
		}
		suit_id = br.ReadUInt32();
		upgrade_config_id = br.ReadUInt32();
		decompose_config_id = br.ReadUInt32();
		max_level = br.ReadInt32();
		is_piece = br.ReadInt32() != 0;
	}
}
