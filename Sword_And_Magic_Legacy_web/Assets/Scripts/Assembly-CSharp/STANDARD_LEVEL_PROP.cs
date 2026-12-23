using System.IO;

public class STANDARD_LEVEL_PROP : DATA_CONFIG
{
	public struct STANDARD_LEVEL
	{
		public int level;

		public int attack;

		public int defend;

		public int hp;

		public int hit;

		public int miss;
	}

	public int level_diff;

	public int top_n;

	public int time;

	public STANDARD_LEVEL[] standards = new STANDARD_LEVEL[89];

	public override void load_data(BinaryReader br)
	{
		level_diff = br.ReadInt32();
		top_n = br.ReadInt32();
		time = br.ReadInt32();
		for (int i = 0; i < standards.Length; i++)
		{
			standards[i].level = br.ReadInt32();
			standards[i].attack = br.ReadInt32();
			standards[i].defend = br.ReadInt32();
			standards[i].hp = br.ReadInt32();
			standards[i].hit = br.ReadInt32();
			standards[i].miss = br.ReadInt32();
		}
	}
}
