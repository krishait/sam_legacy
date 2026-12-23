using System.IO;

public class REFINE_ADDON_CONFIG : DATA_CONFIG
{
	public uint desc_text;

	public uint icon_path;

	public uint prop_type;

	public uint prop_set;

	public float low;

	public float high;

	public int diff;

	public int combat;

	public float param;

	public int reserve;

	public override void load_data(BinaryReader br)
	{
		desc_text = br.ReadUInt32();
		icon_path = br.ReadUInt32();
		prop_type = br.ReadUInt32();
		prop_set = br.ReadUInt32();
		low = br.ReadSingle();
		high = br.ReadSingle();
		diff = br.ReadInt32();
		combat = br.ReadInt32();
		param = br.ReadSingle();
		reserve = br.ReadInt32();
	}
}
