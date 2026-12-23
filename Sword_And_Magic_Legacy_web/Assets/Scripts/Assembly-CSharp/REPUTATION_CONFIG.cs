using System.IO;

public class REPUTATION_CONFIG : DATA_CONFIG
{
	public class InnerData
	{
		public uint sec_name_id;

		public int sec_min;

		public int sec_max;
	}

	public class SectionData
	{
		public InnerData[] data = new InnerData[5];
	}

	public struct ReputaionData
	{
		public uint repu_name_id;

		public uint repu_info;

		public int repu_init;

		public int repu_min;

		public int repu_max;

		public int repu_show_num;

		public uint repu_pic;

		public uint repu_icon;

		public int repu_class;

		public bool repu_isopen_tip;
	}

	public SectionData[] section_data = new SectionData[5];

	public ReputaionData[] reputation_data = new ReputaionData[64];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < section_data.Length; i++)
		{
			section_data[i] = new SectionData();
			for (int j = 0; j < section_data[i].data.Length; j++)
			{
				section_data[i].data[j] = new InnerData();
				section_data[i].data[j].sec_name_id = br.ReadUInt32();
				section_data[i].data[j].sec_min = br.ReadInt32();
				section_data[i].data[j].sec_max = br.ReadInt32();
			}
		}
		for (int k = 0; k < reputation_data.Length; k++)
		{
			reputation_data[k].repu_name_id = br.ReadUInt32();
			reputation_data[k].repu_info = br.ReadUInt32();
			reputation_data[k].repu_init = br.ReadInt32();
			reputation_data[k].repu_min = br.ReadInt32();
			reputation_data[k].repu_max = br.ReadInt32();
			reputation_data[k].repu_show_num = br.ReadInt32();
			reputation_data[k].repu_pic = br.ReadUInt32();
			reputation_data[k].repu_icon = br.ReadUInt32();
			reputation_data[k].repu_class = br.ReadInt32();
			reputation_data[k].repu_isopen_tip = br.ReadInt32() != 0;
		}
	}
}
