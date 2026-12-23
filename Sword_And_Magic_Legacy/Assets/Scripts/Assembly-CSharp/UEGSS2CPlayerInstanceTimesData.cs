using GNET.Common;

public class UEGSS2CPlayerInstanceTimesData : UEGSCmd
{
	public class InstTime
	{
		public uint instance_tid;

		public ushort daily_times;
	}

	public class ResetTime
	{
		public byte difficulty;

		public ushort reset_times;
	}

	public ushort count1;

	public ushort count2;

	public InstTime[] InstTimes;

	public ResetTime[] ResetTimes;

	public UEGSS2CPlayerInstanceTimesData()
		: base(110)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count1 = os.unmarshal_ushort();
		count2 = os.unmarshal_ushort();
		if (count1 > 0)
		{
			InstTimes = new InstTime[count1];
			for (int i = 0; i < InstTimes.Length; i++)
			{
				InstTimes[i] = new InstTime();
				InstTimes[i].instance_tid = os.unmarshal_uint();
				InstTimes[i].daily_times = os.unmarshal_ushort();
			}
		}
		if (count2 > 0)
		{
			ResetTimes = new ResetTime[count2];
			for (int j = 0; j < ResetTimes.Length; j++)
			{
				ResetTimes[j] = new ResetTime();
				ResetTimes[j].difficulty = os.unmarshal_byte();
				ResetTimes[j].reset_times = os.unmarshal_ushort();
			}
		}
	}
}
