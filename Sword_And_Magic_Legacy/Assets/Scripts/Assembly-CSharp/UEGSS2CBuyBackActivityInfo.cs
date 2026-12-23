using GNET.Common;

public class UEGSS2CBuyBackActivityInfo : UEGSCmd
{
	public class BuyBackInfo
	{
		public uint tid;

		public int times;

		public void UnMarshal(OctetsStreamLE os)
		{
			tid = os.unmarshal_uint();
			times = os.unmarshal_int();
		}
	}

	public int count;

	public BuyBackInfo[] infos;

	public UEGSS2CBuyBackActivityInfo()
		: base(295)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_int();
		if (count > 0)
		{
			infos = new BuyBackInfo[count];
			for (int i = 0; i < infos.Length; i++)
			{
				infos[i] = new BuyBackInfo();
				infos[i].UnMarshal(os);
			}
		}
	}
}
