using System.IO;

public class COMMON_CULTIVATE_STORAGE_OPEN_CONFIG : DATA_CONFIG
{
	public uint[] cultivate_storage_ids = new uint[20];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < cultivate_storage_ids.Length; i++)
		{
			cultivate_storage_ids[i] = br.ReadUInt32();
		}
	}
}
