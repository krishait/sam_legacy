using System.IO;

public class MOUNT_EQUIP_SLOT_UPGRADE_CONFIG : DATA_CONFIG
{
	public struct Cultivate_Info
	{
		public int id;

		public int num;

		public int id2;

		public int num2;

		public int percent;

		public int level;
	}

	public int[] quality = new int[4];

	public int[] upgrade_num = new int[4];

	public int cultivate_size;

	public Cultivate_Info[] info = new Cultivate_Info[20];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < quality.Length; i++)
		{
			quality[i] = br.ReadInt32();
		}
		for (int j = 0; j < upgrade_num.Length; j++)
		{
			upgrade_num[j] = br.ReadInt32();
		}
		cultivate_size = br.ReadInt32();
		for (int k = 0; k < info.Length; k++)
		{
			info[k].id = br.ReadInt32();
			info[k].num = br.ReadInt32();
			info[k].id2 = br.ReadInt32();
			info[k].num2 = br.ReadInt32();
			info[k].percent = br.ReadInt32();
			info[k].level = br.ReadInt32();
		}
	}
}
