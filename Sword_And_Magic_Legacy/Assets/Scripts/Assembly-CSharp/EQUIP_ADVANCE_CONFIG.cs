using System.IO;

public class EQUIP_ADVANCE_CONFIG : DATA_CONFIG
{
	public uint location;

	public int[] train_conf = new int[10];

	public int[] prop_id = new int[5];

	public override void load_data(BinaryReader br)
	{
		location = br.ReadUInt32();
		for (int i = 0; i < train_conf.Length; i++)
		{
			train_conf[i] = br.ReadInt32();
		}
		for (int j = 0; j < prop_id.Length; j++)
		{
			prop_id[j] = br.ReadInt32();
		}
	}
}
