using System.IO;

public class MAID_CONFIG : DATA_CONFIG
{
	public enum BuyType
	{
		ONLY_HOME_COIN = 0,
		ONLY_CASH = 1,
		HOME_COIN_FIRST = 2
	}

	public class MaidAction
	{
		public int tid;

		public int buy_type;

		public int price;

		public void load_data(BinaryReader br)
		{
			tid = br.ReadInt32();
			buy_type = br.ReadInt32();
			price = br.ReadInt32();
		}
	}

	public class Outward
	{
		public int tid;

		public int tbuy_type;

		public int price;

		public MaidAction[] welcome_host = new MaidAction[2];

		public MaidAction[] rest_host = new MaidAction[2];

		public MaidAction[] welcome_hostess = new MaidAction[2];

		public MaidAction[] rest_hostess = new MaidAction[2];

		public void load_data(BinaryReader br)
		{
			tid = br.ReadInt32();
			tbuy_type = br.ReadInt32();
			price = br.ReadInt32();
			for (int i = 0; i < welcome_host.Length; i++)
			{
				welcome_host[i] = new MaidAction();
				welcome_host[i].load_data(br);
			}
			for (int j = 0; j < rest_host.Length; j++)
			{
				rest_host[j] = new MaidAction();
				rest_host[j].load_data(br);
			}
			for (int k = 0; k < welcome_hostess.Length; k++)
			{
				welcome_hostess[k] = new MaidAction();
				welcome_hostess[k].load_data(br);
			}
			for (int l = 0; l < rest_hostess.Length; l++)
			{
				rest_hostess[l] = new MaidAction();
				rest_hostess[l].load_data(br);
			}
		}
	}

	public int home_indoor_type;

	public int maid_buy_type;

	public int price;

	public int need_livable;

	public int path_id;

	public int gender;

	public Outward[] outward = new Outward[1];

	public override void load_data(BinaryReader br)
	{
		home_indoor_type = br.ReadInt32();
		maid_buy_type = br.ReadInt32();
		price = br.ReadInt32();
		need_livable = br.ReadInt32();
		path_id = br.ReadInt32();
		gender = br.ReadInt32();
		for (int i = 0; i < outward.Length; i++)
		{
			outward[i] = new Outward();
			outward[i].load_data(br);
		}
	}
}
