using System.IO;

public class PROF_SWITCH_CONFIG : DATA_CONFIG
{
	public class branchskill
	{
		public int[] skill_ids = new int[60];
	}

	public uint prof;

	public int[] equip_skin_id = new int[40];

	public int[] compensate_equip_id = new int[7];

	public int[] special_equip_id = new int[10];

	public int[] prof_equip_id = new int[200];

	public int[] special_skill_id = new int[5];

	public int[] special_skill_buff = new int[5];

	public int[] prof_skill_id = new int[80];

	public branchskill[] profbranchskills = new branchskill[2];

	public override void load_data(BinaryReader br)
	{
		prof = br.ReadUInt32();
		for (int i = 0; i < equip_skin_id.Length; i++)
		{
			equip_skin_id[i] = br.ReadInt32();
		}
		for (int j = 0; j < compensate_equip_id.Length; j++)
		{
			compensate_equip_id[j] = br.ReadInt32();
		}
		for (int k = 0; k < special_equip_id.Length; k++)
		{
			special_equip_id[k] = br.ReadInt32();
		}
		for (int l = 0; l < prof_equip_id.Length; l++)
		{
			prof_equip_id[l] = br.ReadInt32();
		}
		for (int m = 0; m < special_skill_id.Length; m++)
		{
			special_skill_id[m] = br.ReadInt32();
		}
		for (int n = 0; n < special_skill_buff.Length; n++)
		{
			special_skill_buff[n] = br.ReadInt32();
		}
		for (int num = 0; num < prof_skill_id.Length; num++)
		{
			prof_skill_id[num] = br.ReadInt32();
		}
		for (int num2 = 0; num2 < profbranchskills.Length; num2++)
		{
			profbranchskills[num2] = new branchskill();
			for (int num3 = 0; num3 < profbranchskills[num2].skill_ids.Length; num3++)
			{
				profbranchskills[num2].skill_ids[num3] = br.ReadInt32();
			}
		}
	}
}
