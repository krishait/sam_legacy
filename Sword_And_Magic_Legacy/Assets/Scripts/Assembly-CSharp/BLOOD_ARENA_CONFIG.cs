using System.IO;

public class BLOOD_ARENA_CONFIG : DATA_CONFIG
{
	public class BuffIconInfo
	{
		public int buff_id;

		public int icon_id;
	}

	public struct Section_Infos
	{
		public uint id;
	}

	public int instance_tid;

	public int bind_cash_per_token;

	public int revive_hp_percent;

	public int hp_revert_percent;

	public int[] NPC_tid = new int[6];

	public int[] pl_NPC_tid = new int[30];

	public int[] blood_NPC_tid = new int[30];

	public int buff_num;

	public BuffIconInfo[] bufficons = new BuffIconInfo[15];

	public int section_num;

	public Section_Infos[] section_infos = new Section_Infos[15];

	public override void load_data(BinaryReader br)
	{
		instance_tid = br.ReadInt32();
		bind_cash_per_token = br.ReadInt32();
		revive_hp_percent = br.ReadInt32();
		hp_revert_percent = br.ReadInt32();
		for (int i = 0; i < NPC_tid.Length; i++)
		{
			NPC_tid[i] = br.ReadInt32();
		}
		for (int j = 0; j < pl_NPC_tid.Length; j++)
		{
			pl_NPC_tid[j] = br.ReadInt32();
		}
		for (int k = 0; k < blood_NPC_tid.Length; k++)
		{
			blood_NPC_tid[k] = br.ReadInt32();
		}
		buff_num = br.ReadInt32();
		for (int l = 0; l < bufficons.Length; l++)
		{
			bufficons[l] = new BuffIconInfo();
			bufficons[l].buff_id = br.ReadInt32();
			bufficons[l].icon_id = br.ReadInt32();
		}
		section_num = br.ReadInt32();
		if (section_infos != null)
		{
			for (int m = 0; m < section_infos.Length; m++)
			{
				section_infos[m].id = br.ReadUInt32();
			}
		}
	}
}
