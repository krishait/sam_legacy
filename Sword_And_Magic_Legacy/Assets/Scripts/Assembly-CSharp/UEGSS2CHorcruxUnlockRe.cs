using GNET.Common;

public class UEGSS2CHorcruxUnlockRe : UEGSCmd
{
	public uint horcruxId;

	public UEGSS2CHorcruxUnlockRe()
		: base(317)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		horcruxId = os.unmarshal_uint();
	}
}
