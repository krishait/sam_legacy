using System.IO;

public class FURNITURE_SUITE_CONFIG : DATA_CONFIG
{
	public int style_name;

	public int suite_name;

	public int count;

	public uint[] furniture_id = new uint[30];

	public uint[] addon_livable = new uint[30];

	public override void load_data(BinaryReader br)
	{
		style_name = br.ReadInt32();
		suite_name = br.ReadInt32();
		count = br.ReadInt32();
		for (int i = 0; i < furniture_id.Length; i++)
		{
			furniture_id[i] = br.ReadUInt32();
		}
		for (int j = 0; j < addon_livable.Length; j++)
		{
			addon_livable[j] = br.ReadUInt32();
		}
	}
}
