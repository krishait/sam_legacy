using GNET.Common;

public class UEGSS2CLeagueFreeWarInfo : UEGSCmd
{
	public class WarInfo
	{
		public long league_id;

		public int score;

		public void UnMarshal(OctetsStreamLE os)
		{
			league_id = os.unmarshal_long();
			score = os.unmarshal_int();
		}
	}

	public short count;

	public WarInfo[] infos;

	public UEGSS2CLeagueFreeWarInfo()
		: base(163)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_short();
		if (count > 0)
		{
			infos = new WarInfo[count];
			for (int i = 0; i < infos.Length; i++)
			{
				infos[i] = new WarInfo();
				infos[i].UnMarshal(os);
			}
		}
	}
}
