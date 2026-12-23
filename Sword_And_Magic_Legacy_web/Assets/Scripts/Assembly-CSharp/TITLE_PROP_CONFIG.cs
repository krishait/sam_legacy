using System.IO;

public class TITLE_PROP_CONFIG : DATA_CONFIG
{
	public uint id_title;

	public int duration;

	public uint id_prop;

	public uint effect_path_id;

	public override void load_data(BinaryReader br)
	{
		id_title = br.ReadUInt32();
		duration = br.ReadInt32();
		id_prop = br.ReadUInt32();
		effect_path_id = br.ReadUInt32();
	}
}
