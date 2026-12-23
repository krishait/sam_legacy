using System.IO;

public class EquipAdvanceDynamicaData
{
	public int special_merge_item_num;

	public int stage;

	public int bless;

	public int prop_num;

	public EquipAdvanceProp[] advance_props = new EquipAdvanceProp[5];

	public void ReadData(BinaryReader br, int data_len)
	{
		byte[] buffer = br.ReadBytes(data_len);
		using (MemoryStream input = new MemoryStream(buffer))
		{
			using (BinaryReader binaryReader = new BinaryReader(input))
			{
				special_merge_item_num = binaryReader.ReadInt32();
				stage = binaryReader.ReadInt32();
				bless = binaryReader.ReadInt32();
				prop_num = binaryReader.ReadInt32();
				for (int i = 0; i < prop_num; i++)
				{
					advance_props[i] = new EquipAdvanceProp();
					advance_props[i].RefineId = binaryReader.ReadInt32();
					advance_props[i].stars = binaryReader.ReadInt32();
					advance_props[i].ratio_init = binaryReader.ReadInt32();
					advance_props[i].ratio_pervious = binaryReader.ReadSingle();
					advance_props[i].ratio_present = binaryReader.ReadSingle();
				}
			}
		}
	}
}
