using GNET.Common;

public class UEGSS2CWingInfo : UEGSCmd
{
	public enum WingInfoCmdPurpose
	{
		Only_Data_Sync = 0,
		Wing_Unlock = 1
	}

	public class QuenchInfo
	{
		public int type;

		public int value;
	}

	public class WingInfo
	{
		public int tid;

		public byte stage;

		public int[] sub_level;

		public int bless;

		public int item_index;

		public int quench_suc_times;

		public int quench_point_conut;

		public QuenchInfo[] quenchingInfos;
	}

	public int wingID;

	public byte go_ahead;

	public byte purpose;

	public short num;

	public WingInfo[] Info;

	public UEGSS2CWingInfo()
		: base(245)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		wingID = os.unmarshal_int();
		go_ahead = os.unmarshal_byte();
		purpose = os.unmarshal_byte();
		num = os.unmarshal_short();
		Info = new WingInfo[num];
		for (int i = 0; i < Info.Length; i++)
		{
			Info[i] = new WingInfo();
			Info[i].tid = os.unmarshal_int();
			Info[i].stage = os.unmarshal_byte();
			Info[i].sub_level = new int[10];
			for (int j = 0; j < 10; j++)
			{
				Info[i].sub_level[j] = os.unmarshal_int();
			}
			Info[i].bless = os.unmarshal_int();
			Info[i].item_index = os.unmarshal_int();
			Info[i].quench_suc_times = os.unmarshal_int();
			Info[i].quench_point_conut = os.unmarshal_int();
			Info[i].quenchingInfos = new QuenchInfo[Info[i].quench_point_conut];
			for (int k = 0; k < Info[i].quenchingInfos.Length; k++)
			{
				Info[i].quenchingInfos[k] = new QuenchInfo();
				Info[i].quenchingInfos[k].type = os.unmarshal_int();
				Info[i].quenchingInfos[k].value = os.unmarshal_int();
			}
		}
	}
}
