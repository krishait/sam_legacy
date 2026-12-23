using System.IO;

public class MILITARY_TITLE_CONFIG : DATA_CONFIG
{
	public class MilitaryStage
	{
		public uint name;

		public int low_level;

		public int high_level;

		public uint icon_path_id;

		public int upgrade_meritorious;
	}

	public class UnlockMilitaryMedalSlot
	{
		public int need_level;

		public int need_money;
	}

	public int big_military_level;

	public int high_level;

	public int stage_max;

	public MilitaryStage[] stage = new MilitaryStage[5];

	public int[] need_exploit = new int[100];

	public int[] need_money = new int[100];

	public int[] add_atk = new int[100];

	public int[] add_def = new int[100];

	public int[] add_hp = new int[100];

	public UnlockMilitaryMedalSlot[] unlock_medal_slot = new UnlockMilitaryMedalSlot[9];

	public override void load_data(BinaryReader br)
	{
		big_military_level = br.ReadInt32();
		high_level = br.ReadInt32();
		stage_max = br.ReadInt32();
		for (int i = 0; i < stage.Length; i++)
		{
			stage[i] = new MilitaryStage();
			stage[i].name = br.ReadUInt32();
			stage[i].low_level = br.ReadInt32();
			stage[i].high_level = br.ReadInt32();
			stage[i].icon_path_id = br.ReadUInt32();
			stage[i].upgrade_meritorious = br.ReadInt32();
		}
		for (int j = 0; j < need_exploit.Length; j++)
		{
			need_exploit[j] = br.ReadInt32();
		}
		for (int k = 0; k < need_money.Length; k++)
		{
			need_money[k] = br.ReadInt32();
		}
		for (int l = 0; l < add_atk.Length; l++)
		{
			add_atk[l] = br.ReadInt32();
		}
		for (int m = 0; m < add_def.Length; m++)
		{
			add_def[m] = br.ReadInt32();
		}
		for (int n = 0; n < add_hp.Length; n++)
		{
			add_hp[n] = br.ReadInt32();
		}
		for (int num = 0; num < unlock_medal_slot.Length; num++)
		{
			unlock_medal_slot[num] = new UnlockMilitaryMedalSlot();
			unlock_medal_slot[num].need_level = br.ReadInt32();
			unlock_medal_slot[num].need_money = br.ReadInt32();
		}
	}
}
