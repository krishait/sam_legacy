using System.IO;

public class ENEMY_FACTION_CONFIG : DATA_CONFIG
{
	public uint[] enemy_factions = new uint[32];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < enemy_factions.Length; i++)
		{
			enemy_factions[i] = br.ReadUInt32();
		}
	}
}
