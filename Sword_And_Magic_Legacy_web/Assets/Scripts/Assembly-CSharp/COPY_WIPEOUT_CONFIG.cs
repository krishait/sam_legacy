using System.IO;

public class COPY_WIPEOUT_CONFIG : DATA_CONFIG
{
	public class WIPEOUT_MONSTER
	{
		public int monster_id;

		public int monster_num;
	}

	public int copy_id;

	public int require_level;

	public int require_vital;

	public int require_normal_slot_num;

	public int require_equip_slot_num;

	public int require_servant_slot_num;

	public int[] share_eva = new int[2];

	public long exp;

	public long min_money;

	public long max_money;

	public WIPEOUT_MONSTER[] monsters = new WIPEOUT_MONSTER[10];

	public override void load_data(BinaryReader br)
	{
		copy_id = br.ReadInt32();
		require_level = br.ReadInt32();
		require_vital = br.ReadInt32();
		require_normal_slot_num = br.ReadInt32();
		require_equip_slot_num = br.ReadInt32();
		require_servant_slot_num = br.ReadInt32();
		for (int i = 0; i < share_eva.Length; i++)
		{
			share_eva[i] = br.ReadInt32();
		}
		exp = br.ReadInt64();
		min_money = br.ReadInt64();
		max_money = br.ReadInt64();
		for (int j = 0; j < monsters.Length; j++)
		{
			monsters[j] = new WIPEOUT_MONSTER();
			monsters[j].monster_id = br.ReadInt32();
			monsters[j].monster_num = br.ReadInt32();
		}
	}
}
