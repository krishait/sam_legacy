using GNET.Common;

public class UEGSS2CMount_Time_Limit_Active : UEGSCmd
{
	public struct TimeInfo
	{
		public uint mountID;

		public long timeStamp;
	}

	public short num;

	public TimeInfo[] info;

	public UEGSS2CMount_Time_Limit_Active()
		: base(244)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		num = os.unmarshal_short();
		info = new TimeInfo[num];
		for (int i = 0; i < info.Length; i++)
		{
			info[i] = default(TimeInfo);
			info[i].mountID = os.unmarshal_uint();
			info[i].timeStamp = os.unmarshal_long();
		}
	}
}
