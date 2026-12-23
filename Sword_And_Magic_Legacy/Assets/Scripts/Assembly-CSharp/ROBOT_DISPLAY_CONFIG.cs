using System.IO;

public class ROBOT_DISPLAY_CONFIG : DATA_CONFIG
{
	public struct LUCK_SKILL
	{
		public int id;

		public int level;
	}

	public struct DISPLAY
	{
		public int level;

		public int[] fasion_id;

		public LUCK_SKILL[] lucky_skills;

		public int[] mount_id;

		public int[] wing_id;
	}

	public int[] prof_fasion_id = new int[5];

	public DISPLAY[] display = new DISPLAY[89];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < prof_fasion_id.Length; i++)
		{
			prof_fasion_id[i] = br.ReadInt32();
		}
		for (int j = 0; j < display.Length; j++)
		{
			display[j].level = br.ReadInt32();
			display[j].fasion_id = new int[10];
			for (int k = 0; k < display[j].fasion_id.Length; k++)
			{
				display[j].fasion_id[k] = br.ReadInt32();
			}
			display[j].lucky_skills = new LUCK_SKILL[10];
			for (int l = 0; l < display[j].lucky_skills.Length; l++)
			{
				display[j].lucky_skills[l].id = br.ReadInt32();
				display[j].lucky_skills[l].level = br.ReadInt32();
			}
			display[j].mount_id = new int[10];
			for (int m = 0; m < display[j].mount_id.Length; m++)
			{
				display[j].mount_id[m] = br.ReadInt32();
			}
			display[j].wing_id = new int[10];
			for (int n = 0; n < display[j].wing_id.Length; n++)
			{
				display[j].wing_id[n] = br.ReadInt32();
			}
		}
	}
}
