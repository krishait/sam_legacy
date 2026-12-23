using System.IO;

public class MONSTER_NPC_PACK_CONFIG : DATA_CONFIG
{
	public struct MON_NPC
	{
		public uint id;

		public float rate;
	}

	public float active_rate;

	public MON_NPC[] monster_npcs = new MON_NPC[8];

	public override void load_data(BinaryReader br)
	{
		active_rate = br.ReadSingle();
		for (int i = 0; i < monster_npcs.Length; i++)
		{
			monster_npcs[i].id = br.ReadUInt32();
			monster_npcs[i].rate = br.ReadSingle();
		}
	}
}
