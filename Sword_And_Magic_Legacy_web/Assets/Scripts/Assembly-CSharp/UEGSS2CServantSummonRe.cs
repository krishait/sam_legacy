using GNET.Common;

public class UEGSS2CServantSummonRe : UEGSCmd
{
	public short ret;

	public byte count;

	public SummonServant[] summon_info;

	public UEGSS2CServantSummonRe()
		: base(216)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		ret = os.unmarshal_short();
		count = os.unmarshal_byte();
		if (count > 0)
		{
			summon_info = new SummonServant[count];
			for (int i = 0; i < count; i++)
			{
				summon_info[i] = new SummonServant();
				summon_info[i].tid = os.unmarshal_uint();
				summon_info[i].location = os.unmarshal_sbyte();
			}
		}
	}
}
