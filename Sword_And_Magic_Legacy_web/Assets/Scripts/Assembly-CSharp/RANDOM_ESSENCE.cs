using System.IO;

public class RANDOM_ESSENCE : DATA_ESSENCE
{
	public int item_count;

	public uint[] item_list = new uint[30];

	public override void load_data(BinaryReader br)
	{
		item_count = br.ReadInt32();
		for (int i = 0; i < item_list.Length; i++)
		{
			item_list[i] = br.ReadUInt32();
		}
	}
}
