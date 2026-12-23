using System.IO;

public class MINE_PACK_CONFIG : DATA_CONFIG
{
	public struct MINE
	{
		public uint id;

		public float rate;
	}

	public float active_rate;

	public MINE[] mines = new MINE[8];

	public override void load_data(BinaryReader br)
	{
		active_rate = br.ReadSingle();
		for (int i = 0; i < mines.Length; i++)
		{
			mines[i].id = br.ReadUInt32();
			mines[i].rate = br.ReadSingle();
		}
	}
}
