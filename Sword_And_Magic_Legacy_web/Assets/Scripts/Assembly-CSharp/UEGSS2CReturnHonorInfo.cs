using System.Collections.Generic;
using GNET.Common;

public class UEGSS2CReturnHonorInfo : UEGSCmd
{
	public class HonorInfo
	{
		public int tid;

		public int is_ctrl;

		public int times;

		public int update_time;
	}

	public bool isRefreshAll;

	public short count;

	public List<HonorInfo> HonorInfoLst = new List<HonorInfo>();

	public UEGSS2CReturnHonorInfo()
		: base(356)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		isRefreshAll = os.unmarshal_byte() == 1;
		count = os.unmarshal_short();
		HonorInfoLst.Clear();
		for (short num = 0; num < count; num++)
		{
			HonorInfo honorInfo = new HonorInfo();
			honorInfo.tid = os.unmarshal_int();
			honorInfo.is_ctrl = os.unmarshal_int();
			honorInfo.times = os.unmarshal_int();
			honorInfo.update_time = os.unmarshal_int();
			HonorInfoLst.Add(honorInfo);
		}
	}
}
