using System.IO;

public class ENHANCE_LEVEL_LIMIT_CONFIG : DATA_CONFIG
{
	public uint[] level_limit = new uint[200];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < level_limit.Length; i++)
		{
			level_limit[i] = br.ReadUInt32();
		}
	}
}
