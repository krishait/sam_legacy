using System.IO;

public class SKILL_RUNE_CONFIG : DATA_CONFIG
{
	public class Skills
	{
		public class RuneSkill
		{
			public int[] skill_id = new int[6];

			public void load_data(BinaryReader br)
			{
				for (int i = 0; i < skill_id.Length; i++)
				{
					skill_id[i] = br.ReadInt32();
				}
			}
		}

		public RuneSkill[] runeSkill = new RuneSkill[4];

		public void Load_data(BinaryReader br)
		{
			for (int i = 0; i < runeSkill.Length; i++)
			{
				runeSkill[i] = new RuneSkill();
				runeSkill[i].load_data(br);
			}
		}
	}

	public uint profession;

	public uint branch;

	public int normal_attack1;

	public int normal_attack2;

	public int normal_attack3;

	public Skills[] skills = new Skills[4];

	public override void load_data(BinaryReader br)
	{
		profession = br.ReadUInt32();
		branch = br.ReadUInt32();
		normal_attack1 = br.ReadInt32();
		normal_attack2 = br.ReadInt32();
		normal_attack3 = br.ReadInt32();
		for (int i = 0; i < skills.Length; i++)
		{
			skills[i] = new Skills();
			skills[i].Load_data(br);
		}
	}
}
