using GNET.Common;

public class UEGSS2CHostDispelSeal : UEGSCmd
{
	public ulong hostStateFlag;

	public UEGSS2CHostDispelSeal()
		: base(59)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		hostStateFlag = os.unmarshal_ulong();
	}
}
