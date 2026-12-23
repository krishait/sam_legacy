using System.IO;

public class CHAOSMAZE_CONFIG : DATA_CONFIG
{
	public class TransInfo
	{
		public int tid;

		public float prob;

		public void load_data(BinaryReader br)
		{
			tid = br.ReadInt32();
			prob = br.ReadSingle();
		}
	}

	public class AwardInfo
	{
		public int tid;

		public int num;

		public void load_data(BinaryReader br)
		{
			tid = br.ReadInt32();
			num = br.ReadInt32();
		}
	}

	public class LayerInfo
	{
		public int tid;

		public int type;

		public int trans_path_num;

		public TransInfo[] trans_Layers = new TransInfo[8];

		public int dead_path_num;

		public TransInfo[] death_Layers = new TransInfo[8];

		public void load_data(BinaryReader br)
		{
			tid = br.ReadInt32();
			type = br.ReadInt32();
			trans_path_num = br.ReadInt32();
			for (int i = 0; i < trans_Layers.Length; i++)
			{
				trans_Layers[i] = new TransInfo();
				trans_Layers[i].load_data(br);
			}
			dead_path_num = br.ReadInt32();
			for (int j = 0; j < death_Layers.Length; j++)
			{
				death_Layers[j] = new TransInfo();
				death_Layers[j].load_data(br);
			}
		}
	}

	public int Layer_num;

	public LayerInfo[] Layers = new LayerInfo[8];

	public int level_min;

	public int level_max;

	public AwardInfo[] Awards = new AwardInfo[8];

	public override void load_data(BinaryReader br)
	{
		Layer_num = br.ReadInt32();
		for (int i = 0; i < Layers.Length; i++)
		{
			Layers[i] = new LayerInfo();
			Layers[i].load_data(br);
		}
		level_min = br.ReadInt32();
		level_max = br.ReadInt32();
		for (int j = 0; j < Awards.Length; j++)
		{
			Awards[j] = new AwardInfo();
			Awards[j].load_data(br);
		}
	}
}
