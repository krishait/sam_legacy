using System.IO;

public class SUITE_CONFIG : DATA_CONFIG
{
	public uint[] equip_parts = new uint[6];

	public uint[] active_addon_id = new uint[5];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < equip_parts.Length; i++)
		{
			equip_parts[i] = br.ReadUInt32();
		}
		for (int j = 0; j < active_addon_id.Length; j++)
		{
			active_addon_id[j] = br.ReadUInt32();
		}
	}
}
