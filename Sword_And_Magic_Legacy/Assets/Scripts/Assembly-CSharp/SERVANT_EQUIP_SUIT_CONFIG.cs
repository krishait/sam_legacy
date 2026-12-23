using System.IO;

public class SERVANT_EQUIP_SUIT_CONFIG : DATA_CONFIG
{
	public struct ServantSuitAddon
	{
		public int active_need_num;

		public int type;

		public uint special_desc_id;

		public int value;

		public int power;
	}

	public ServantSuitAddon[] suitAddons = new ServantSuitAddon[2];

	public uint suit_active_bg_path;

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < suitAddons.Length; i++)
		{
			suitAddons[i].active_need_num = br.ReadInt32();
			suitAddons[i].type = br.ReadInt32();
			suitAddons[i].special_desc_id = br.ReadUInt32();
			suitAddons[i].value = br.ReadInt32();
			suitAddons[i].power = br.ReadInt32();
		}
		suit_active_bg_path = br.ReadUInt32();
	}
}
