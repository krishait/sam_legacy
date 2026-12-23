using System.IO;

public class PROPERTY_ADDON : DATA_ADDON
{
	public const int PARAM_INT = 0;

	public const int PARAM_FLOAT = 1;

	public int addon_type;

	public uint desc_text;

	public int param_type;

	public int int_value;

	public float float_value;

	public int reserved;

	public override void load_data(BinaryReader br)
	{
		addon_type = br.ReadInt32();
		desc_text = br.ReadUInt32();
		param_type = br.ReadInt32();
		int_value = br.ReadInt32();
		float_value = br.ReadSingle();
		reserved = br.ReadInt32();
	}
}
