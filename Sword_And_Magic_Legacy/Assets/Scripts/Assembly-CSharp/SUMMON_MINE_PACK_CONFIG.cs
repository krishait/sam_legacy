using System.IO;

public class SUMMON_MINE_PACK_CONFIG : DATA_CONFIG
{
	public uint mine_pack_id;

	public int num;

	public int exist_time;

	public float summon_range;

	public int unsummon_on_logout;

	public override void load_data(BinaryReader br)
	{
		mine_pack_id = br.ReadUInt32();
		num = br.ReadInt32();
		exist_time = br.ReadInt32();
		summon_range = br.ReadSingle();
		unsummon_on_logout = br.ReadInt32();
	}
}
