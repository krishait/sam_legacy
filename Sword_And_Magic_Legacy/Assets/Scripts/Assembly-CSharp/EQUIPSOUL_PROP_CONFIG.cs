using System.IO;

public class EQUIPSOUL_PROP_CONFIG : DATA_CONFIG
{
	public uint[] id_prop_storage = new uint[10];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < id_prop_storage.Length; i++)
		{
			id_prop_storage[i] = br.ReadUInt32();
		}
	}

	public override void load(Stream s)
	{
		base.load(s);
	}
}
