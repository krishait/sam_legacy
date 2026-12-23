using System.IO;

public class PROMOTION_AWARD_CONFIG : DATA_CONFIG
{
	public struct Vip_Award
	{
		public int cash;

		public int reverence_id;

		public int reverence_num;
	}

	public Vip_Award[] Vip_Data = new Vip_Award[21];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < Vip_Data.Length; i++)
		{
			Vip_Data[i].cash = br.ReadInt32();
			Vip_Data[i].reverence_id = br.ReadInt32();
			Vip_Data[i].reverence_num = br.ReadInt32();
		}
	}
}
