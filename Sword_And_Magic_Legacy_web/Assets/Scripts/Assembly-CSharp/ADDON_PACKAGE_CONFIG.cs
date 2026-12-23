using System.IO;

public class ADDON_PACKAGE_CONFIG : DATA_CONFIG
{
	public int affix;

	public uint desc_text;

	public int[] id_addon_prop = new int[5];

	public int[] addon_fight_power = new int[5];

	public int fight_power;

	public int percent_fight_power;

	public override void load_data(BinaryReader br)
	{
		affix = br.ReadInt32();
		desc_text = br.ReadUInt32();
		for (int i = 0; i < id_addon_prop.Length; i++)
		{
			id_addon_prop[i] = br.ReadInt32();
		}
		for (int j = 0; j < addon_fight_power.Length; j++)
		{
			addon_fight_power[j] = br.ReadInt32();
		}
		fight_power = br.ReadInt32();
		percent_fight_power = br.ReadInt32();
	}
}
