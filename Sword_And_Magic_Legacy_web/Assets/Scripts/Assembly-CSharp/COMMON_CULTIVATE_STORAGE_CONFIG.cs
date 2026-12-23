using System.IO;

public class COMMON_CULTIVATE_STORAGE_CONFIG : DATA_CONFIG
{
	public int cultivate_belong;

	public uint[] cultivate_package_ids = new uint[60];

	public override void load_data(BinaryReader br)
	{
		cultivate_belong = br.ReadInt32();
		for (int i = 0; i < cultivate_package_ids.Length; i++)
		{
			cultivate_package_ids[i] = br.ReadUInt32();
		}
	}
}
