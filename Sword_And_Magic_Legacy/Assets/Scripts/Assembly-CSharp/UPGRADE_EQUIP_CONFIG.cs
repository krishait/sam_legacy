using System.IO;

public class UPGRADE_EQUIP_CONFIG : DATA_CONFIG
{
	public struct material_item
	{
		public uint itemId;

		public uint itemNum;
	}

	public class upgrade_material
	{
		public material_item[] material = new material_item[3];

		public void load_data(BinaryReader br)
		{
			for (int i = 0; i < material.Length; i++)
			{
				material[i].itemId = br.ReadUInt32();
				material[i].itemNum = br.ReadUInt32();
			}
		}
	}

	public upgrade_material[] all_upgrage_material = new upgrade_material[100];

	public uint[] all_upgrade_momey = new uint[100];

	public float[] all_upgrade_ratio = new float[100];

	public bool reset_property;

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < all_upgrage_material.Length; i++)
		{
			all_upgrage_material[i] = new upgrade_material();
			all_upgrage_material[i].load_data(br);
		}
		for (int j = 0; j < all_upgrade_momey.Length; j++)
		{
			all_upgrade_momey[j] = br.ReadUInt32();
		}
		for (int k = 0; k < all_upgrade_ratio.Length; k++)
		{
			all_upgrade_ratio[k] = br.ReadSingle();
		}
		reset_property = br.ReadInt32() > 0;
	}
}
