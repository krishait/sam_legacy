using GNET.Common;

public class UEGSS2CActivityAwardInfo : UEGSCmd
{
	public class Info
	{
		public uint tid;

		public byte award_qualification;

		public int award_value;

		public int award_idx;

		public int award_mask;

		public int last_award_time;

		public void UnMarshal(OctetsStreamLE os)
		{
			tid = os.unmarshal_uint();
			award_qualification = os.unmarshal_byte();
			award_value = os.unmarshal_int();
			award_idx = os.unmarshal_int();
			award_mask = os.unmarshal_int();
			last_award_time = os.unmarshal_int();
		}
	}

	public class NumberInfo
	{
		public class IndexInfo
		{
			public int index;

			public int number;

			public void UnMarshal(OctetsStreamLE os)
			{
				index = os.unmarshal_int();
				number = os.unmarshal_int();
			}
		}

		public uint tid;

		public short idx_count;

		public IndexInfo[] idx_infos;

		public void UnMarshal(OctetsStreamLE os)
		{
			tid = os.unmarshal_uint();
			idx_count = os.unmarshal_short();
			if (idx_count > 0)
			{
				idx_infos = new IndexInfo[idx_count];
				for (int i = 0; i < idx_infos.Length; i++)
				{
					idx_infos[i] = new IndexInfo();
					idx_infos[i].UnMarshal(os);
				}
			}
		}
	}

	public byte all;

	public short count;

	public Info[] info;

	public short number_count;

	public NumberInfo[] number_infos;

	public UEGSS2CActivityAwardInfo()
		: base(160)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		all = os.unmarshal_byte();
		count = os.unmarshal_short();
		if (count >= 0)
		{
			info = new Info[count];
			for (int i = 0; i < info.Length; i++)
			{
				info[i] = new Info();
				info[i].UnMarshal(os);
			}
		}
		number_count = os.unmarshal_short();
		if (number_count >= 0)
		{
			number_infos = new NumberInfo[number_count];
			for (int j = 0; j < number_infos.Length; j++)
			{
				number_infos[j] = new NumberInfo();
				number_infos[j].UnMarshal(os);
			}
		}
	}
}
