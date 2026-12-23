using System;
using System.IO;

public abstract class DATA_CONFIG : DATA_BASE
{
	public uint id;

	public string name;

	public abstract void load_data(BinaryReader br);

	public void load_id_name(BinaryReader br)
	{
		id = br.ReadUInt32();
		uint idName = br.ReadUInt32();
		name = dataman.GetNameByID(ID_SPACE.ID_SPACE_CONFIG, idName);
	}

	public override void load(Stream s)
	{
		BinaryReader br = new BinaryReader(s);
		load_id_name(br);
		load_data(br);
		if (s.Position != s.Length)
		{
			throw new Exception();
		}
	}
}
