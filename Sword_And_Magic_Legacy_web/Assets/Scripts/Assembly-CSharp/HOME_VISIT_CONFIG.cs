using System.IO;

public class HOME_VISIT_CONFIG : DATA_CONFIG
{
	public enum GIFT_BAG_TYPE
	{
		Low = 0,
		Middle = 1,
		High = 2,
		Count = 3
	}

	public class GiftBag
	{
		public class Gift
		{
			public uint tid;

			public uint count;

			public void load_data(BinaryReader br)
			{
				tid = br.ReadUInt32();
				count = br.ReadUInt32();
			}
		}

		public Gift[] guest_gifts = new Gift[5];

		public Gift[] host_gifts = new Gift[5];

		public void load_data(BinaryReader br)
		{
			for (int i = 0; i < guest_gifts.Length; i++)
			{
				guest_gifts[i] = new Gift();
				guest_gifts[i].load_data(br);
			}
			for (int j = 0; j < host_gifts.Length; j++)
			{
				host_gifts[j] = new Gift();
				host_gifts[j].load_data(br);
			}
		}
	}

	public float low_giftbag_rate;

	public float middle_giftbag_rate;

	public float high_giftbag_rate;

	public GiftBag low_giftbag = new GiftBag();

	public GiftBag middle_giftbag = new GiftBag();

	public GiftBag high_giftbag = new GiftBag();

	public uint indoor_mine_tid;

	public override void load_data(BinaryReader br)
	{
		low_giftbag_rate = br.ReadSingle();
		middle_giftbag_rate = br.ReadSingle();
		high_giftbag_rate = br.ReadSingle();
		low_giftbag.load_data(br);
		middle_giftbag.load_data(br);
		high_giftbag.load_data(br);
		indoor_mine_tid = br.ReadUInt32();
	}
}
