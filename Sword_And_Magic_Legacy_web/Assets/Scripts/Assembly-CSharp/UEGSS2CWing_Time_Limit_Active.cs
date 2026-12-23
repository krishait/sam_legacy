using GNET.Common;

public class UEGSS2CWing_Time_Limit_Active : UEGSCmd
{
	public struct TimeInfo
	{
		public uint ID;

		public long timeStamp;
	}

	public short num;

	public TimeInfo[] info;

	public UEGSS2CWing_Time_Limit_Active()
		: base(249)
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
			info[i].ID = os.unmarshal_uint();
			info[i].timeStamp = os.unmarshal_long();
		}
	}
}
