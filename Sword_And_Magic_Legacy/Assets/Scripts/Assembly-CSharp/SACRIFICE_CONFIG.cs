using System.IO;

public class SACRIFICE_CONFIG : DATA_CONFIG
{
	public struct SacrificeData
	{
		public int ItemId;

		public int ItemCount;

		public int LevelMin;

		public int LevelMax;

		public int Weight;
	}

	public SacrificeData info;

	public override void load_data(BinaryReader br)
	{
		info.ItemId = br.ReadInt32();
		info.ItemCount = br.ReadInt32();
		info.LevelMin = br.ReadInt32();
		info.LevelMax = br.ReadInt32();
		info.Weight = br.ReadInt32();
	}
}
