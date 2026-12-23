using GNET.Common;

public class UEGSS2CRefineServantRe : UEGSCmd
{
	public uint servantId;

	public int res;

	public UEGSS2CRefineServantRe()
		: base(219)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		servantId = os.unmarshal_uint();
		res = os.unmarshal_int();
	}
}
