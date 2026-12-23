using System.IO;

public class HOME_COMFORT_CONFIG : DATA_CONFIG
{
	public class ComfortConfig
	{
		public float condition;

		public int name;

		public float coefficient;

		public void load_data(BinaryReader br)
		{
			condition = br.ReadSingle();
			name = br.ReadInt32();
			coefficient = br.ReadSingle();
		}
	}

	public ComfortConfig[] mconfig = new ComfortConfig[5];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < mconfig.Length; i++)
		{
			mconfig[i] = new ComfortConfig();
			mconfig[i].load_data(br);
		}
	}
}
