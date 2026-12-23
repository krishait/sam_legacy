using GNET.Common;

public class UEGSS2CSwitchBranchRe : UEGSCmd
{
	public sbyte ret;

	public byte branch;

	public UEGSS2CSwitchBranchRe()
		: base(122)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		ret = os.unmarshal_sbyte();
		branch = os.unmarshal_byte();
	}
}
