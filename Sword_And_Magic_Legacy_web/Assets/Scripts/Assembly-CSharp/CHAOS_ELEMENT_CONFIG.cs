using System.IO;

public class CHAOS_ELEMENT_CONFIG : DATA_CONFIG
{
	public int buff_skill_id;

	public int buff_id;

	public int buff_level_max;

	public override void load_data(BinaryReader br)
	{
		buff_skill_id = br.ReadInt32();
		buff_id = br.ReadInt32();
		buff_level_max = br.ReadInt32();
	}
}
