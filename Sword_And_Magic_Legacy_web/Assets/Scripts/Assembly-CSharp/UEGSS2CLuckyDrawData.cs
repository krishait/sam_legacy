using GNET.Common;

public class UEGSS2CLuckyDrawData : UEGSCmd
{
	public struct FREE_DATA
	{
		public byte free_draw_times;

		public int next_free_draw_timestamp;
	}

	public FREE_DATA[] freeDatas;

	public int[] limitTimes;

	public UEGSS2CLuckyDrawData()
		: base(145)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		int num = 10;
		freeDatas = new FREE_DATA[num];
		for (int i = 0; i < num; i++)
		{
			freeDatas[i] = default(FREE_DATA);
			freeDatas[i].free_draw_times = os.unmarshal_byte();
			freeDatas[i].next_free_draw_timestamp = os.unmarshal_int();
		}
		limitTimes = new int[num];
		for (int j = 0; j < limitTimes.Length; j++)
		{
			limitTimes[j] = os.unmarshal_int();
		}
	}
}
