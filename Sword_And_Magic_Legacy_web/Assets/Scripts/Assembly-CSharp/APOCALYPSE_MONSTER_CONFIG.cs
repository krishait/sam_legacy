using System.IO;

public class APOCALYPSE_MONSTER_CONFIG : DATA_CONFIG
{
	public class FloorMonsterInfo
	{
		public uint monster_prop_standard_id;

		public uint BOSS_prop_standard_id;
	}

	public FloorMonsterInfo[] monsterInfos = new FloorMonsterInfo[600];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < monsterInfos.Length; i++)
		{
			monsterInfos[i] = new FloorMonsterInfo();
			monsterInfos[i].monster_prop_standard_id = br.ReadUInt32();
			monsterInfos[i].BOSS_prop_standard_id = br.ReadUInt32();
		}
	}
}
