using GNET.Common;

public class UEGSS2CHomeVistorGatherResult : UEGSCmd
{
	public class gift_info
	{
		public uint tid;

		public int cnt;

		public void UnMarshal(OctetsStreamLE os)
		{
			tid = os.unmarshal_uint();
			cnt = os.unmarshal_int();
		}
	}

	public int size;

	public gift_info[] infos;

	public int giftbag_type;

	public UEGSS2CHomeVistorGatherResult()
		: base(325)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		size = os.unmarshal_int();
		infos = new gift_info[size];
		for (int i = 0; i < infos.Length; i++)
		{
			infos[i] = new gift_info();
			infos[i].UnMarshal(os);
		}
		giftbag_type = os.unmarshal_int();
	}
}
