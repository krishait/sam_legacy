using System.IO;

public class TEXT_PACK_CONFIG : DATA_CONFIG
{
	public struct TEXT
	{
		public uint text_id;

		public float rate;
	}

	public int radius;

	public float active_rate;

	public TEXT[] text_conf = new TEXT[16];

	public override void load_data(BinaryReader br)
	{
		radius = br.ReadInt32();
		active_rate = br.ReadSingle();
		for (int i = 0; i < text_conf.Length; i++)
		{
			text_conf[i].text_id = br.ReadUInt32();
			text_conf[i].rate = br.ReadSingle();
		}
	}
}
