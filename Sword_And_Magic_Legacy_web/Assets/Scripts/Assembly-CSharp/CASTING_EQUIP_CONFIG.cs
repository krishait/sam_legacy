using System.IO;

public class CASTING_EQUIP_CONFIG : DATA_CONFIG
{
	public struct material_item
	{
		public uint itemId;

		public uint itemNum;
	}

	public material_item[] materials = new material_item[3];

	public uint needMoney;

	public uint replace_id;

	public uint replace_num;

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < materials.Length; i++)
		{
			materials[i] = default(material_item);
			materials[i].itemId = br.ReadUInt32();
			materials[i].itemNum = br.ReadUInt32();
		}
		needMoney = br.ReadUInt32();
		replace_id = br.ReadUInt32();
		replace_num = br.ReadUInt32();
	}
}
