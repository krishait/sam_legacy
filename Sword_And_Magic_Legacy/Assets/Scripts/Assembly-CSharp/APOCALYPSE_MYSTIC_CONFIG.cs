using System.IO;

public class APOCALYPSE_MYSTIC_CONFIG : DATA_CONFIG
{
	public class MysticConditionInfo
	{
		public uint condition_description;

		public int condition;

		public int[] parameters = new int[3];
	}

	public uint event_description_id;

	public uint specialgrid_iconpath_id;

	public int specialgrid_type;

	public int used_condition_num;

	public MysticConditionInfo[] conditions = new MysticConditionInfo[5];

	public override void load_data(BinaryReader br)
	{
		event_description_id = br.ReadUInt32();
		specialgrid_iconpath_id = br.ReadUInt32();
		specialgrid_type = br.ReadInt32();
		used_condition_num = br.ReadInt32();
		for (int i = 0; i < conditions.Length; i++)
		{
			conditions[i] = new MysticConditionInfo();
			conditions[i].condition_description = br.ReadUInt32();
			conditions[i].condition = br.ReadInt32();
			for (int j = 0; j < conditions[i].parameters.Length; j++)
			{
				conditions[i].parameters[j] = br.ReadInt32();
			}
		}
	}
}
