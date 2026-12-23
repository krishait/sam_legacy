using System.IO;

public class EquipSoulDynaBaseData
{
	public class EquipSoulProp
	{
		public uint id;

		public float ratio;

		public EquipSoulProp()
		{
		}

		public EquipSoulProp(EquipSoulProp prop)
		{
			id = prop.id;
			ratio = prop.ratio;
		}

		public void ReadInfo(BinaryReader br)
		{
			id = br.ReadUInt32();
			ratio = br.ReadSingle();
		}

		public EquipSoulProp Clone()
		{
			return new EquipSoulProp(this);
		}
	}

	public uint tid;

	public int reinforceLv;

	public int stars;

	public uint suit_id;

	public EquipSoulProp baseProp;

	public int addon_prop_num;

	public EquipSoulProp[] addon_prop = new EquipSoulProp[4];

	public int power;

	public float base_prop_ratio;

	public int equip_mask;

	public void ReadData(BinaryReader br, int data_len)
	{
		byte[] buffer = br.ReadBytes(data_len);
		using (MemoryStream input = new MemoryStream(buffer))
		{
			using (BinaryReader binaryReader = new BinaryReader(input))
			{
				tid = binaryReader.ReadUInt32();
				reinforceLv = binaryReader.ReadByte();
				stars = binaryReader.ReadInt32();
				suit_id = binaryReader.ReadUInt32();
				baseProp = new EquipSoulProp();
				baseProp.ReadInfo(binaryReader);
				addon_prop_num = binaryReader.ReadInt32();
				for (int i = 0; i < addon_prop.Length; i++)
				{
					addon_prop[i] = new EquipSoulProp();
					addon_prop[i].ReadInfo(binaryReader);
				}
				power = binaryReader.ReadInt32();
				base_prop_ratio = binaryReader.ReadSingle();
				equip_mask = binaryReader.ReadInt32();
			}
		}
	}
}
