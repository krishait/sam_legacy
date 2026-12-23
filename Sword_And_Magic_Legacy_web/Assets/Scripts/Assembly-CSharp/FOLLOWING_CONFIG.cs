using System.IO;

public class FOLLOWING_CONFIG : DATA_CONFIG
{
	public const uint WHEEL_DRIVE = 0u;

	public const uint LEG_DRIVE = 1u;

	public int quality;

	public uint model_path;

	public uint stand_mode;

	public uint drive_mode;

	public float radius;

	public uint show_type;

	public string show_inst_id;

	public override void load_data(BinaryReader br)
	{
		quality = br.ReadInt32();
		model_path = br.ReadUInt32();
		stand_mode = br.ReadUInt32();
		drive_mode = br.ReadUInt32();
		radius = br.ReadSingle();
		show_type = br.ReadUInt32();
		show_inst_id = CommonUtility.ReadUnicodeString(br, 16);
	}
}
