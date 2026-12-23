using System.IO;

public class AWAKE_LUCKY_CONFIG : DATA_CONFIG
{
	public class servant
	{
		public int id;

		public int level;

		public int star;
	}

	public class AwakeItem
	{
		public int id;

		public int count;
	}

	public class advance
	{
		public class star_item
		{
			public int id;

			public int count;
		}

		public class advance_item
		{
			public int id;

			public int count;
		}

		public int star_num;

		public star_item[] starItems = new star_item[3];

		public int[] percent = new int[11];

		public advance_item[] advanceItems = new advance_item[6];
	}

	public int lucky_id;

	public servant[] servants = new servant[5];

	public AwakeItem[] awakeItems = new AwakeItem[2];

	public int[] task_id = new int[2];

	public int advance_num;

	public int advance_skill_id;

	public advance[] advances = new advance[10];

	public override void load_data(BinaryReader br)
	{
		lucky_id = br.ReadInt32();
		for (int i = 0; i < servants.Length; i++)
		{
			servants[i] = new servant();
			servants[i].id = br.ReadInt32();
			servants[i].level = br.ReadInt32();
			servants[i].star = br.ReadInt32();
		}
		for (int j = 0; j < awakeItems.Length; j++)
		{
			awakeItems[j] = new AwakeItem();
			awakeItems[j].id = br.ReadInt32();
			awakeItems[j].count = br.ReadInt32();
		}
		for (int k = 0; k < task_id.Length; k++)
		{
			task_id[k] = br.ReadInt32();
		}
		advance_num = br.ReadInt32();
		advance_skill_id = br.ReadInt32();
		for (int l = 0; l < advances.Length; l++)
		{
			advances[l] = new advance();
			advances[l].star_num = br.ReadInt32();
			for (int m = 0; m < advances[l].starItems.Length; m++)
			{
				advances[l].starItems[m] = new advance.star_item();
				advances[l].starItems[m].id = br.ReadInt32();
				advances[l].starItems[m].count = br.ReadInt32();
			}
			for (int n = 0; n < advances[l].percent.Length; n++)
			{
				advances[l].percent[n] = br.ReadInt32();
			}
			for (int num = 0; num < advances[l].advanceItems.Length; num++)
			{
				advances[l].advanceItems[num] = new advance.advance_item();
				advances[l].advanceItems[num].id = br.ReadInt32();
				advances[l].advanceItems[num].count = br.ReadInt32();
			}
		}
	}
}
