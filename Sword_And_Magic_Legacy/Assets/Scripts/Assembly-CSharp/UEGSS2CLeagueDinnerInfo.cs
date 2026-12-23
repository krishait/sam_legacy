using GNET.Common;

public class UEGSS2CLeagueDinnerInfo : UEGSCmd
{
	public class DonationInfo
	{
		public long player_id;

		public int donation;

		public void UnMarshal(OctetsStreamLE os)
		{
			player_id = os.unmarshal_long();
			donation = os.unmarshal_int();
		}
	}

	public int dinner_cash;

	public short count;

	public DonationInfo[] infos;

	public UEGSS2CLeagueDinnerInfo()
		: base(168)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		dinner_cash = os.unmarshal_int();
		count = os.unmarshal_short();
		if (count > 0)
		{
			infos = new DonationInfo[count];
			for (int i = 0; i < infos.Length; i++)
			{
				infos[i] = new DonationInfo();
				infos[i].UnMarshal(os);
			}
		}
	}
}
