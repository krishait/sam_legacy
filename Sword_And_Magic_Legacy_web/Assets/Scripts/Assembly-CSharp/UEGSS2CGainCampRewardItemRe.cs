using GNET.Common;

public class UEGSS2CGainCampRewardItemRe : UEGSCmd
{
	public byte reward_level;

	public int result;

	public UEGSS2CGainCampRewardItemRe()
		: base(285)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		reward_level = os.unmarshal_byte();
		result = os.unmarshal_int();
	}
}
