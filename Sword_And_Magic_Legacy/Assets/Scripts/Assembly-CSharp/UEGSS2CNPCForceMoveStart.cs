using GNET.Common;

public class UEGSS2CNPCForceMoveStart : UEGSCmd
{
	public long tid;

	public int pathid;

	public UEGSS2CNPCForceMoveStart()
		: base(68)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		tid = os.unmarshal_long();
		pathid = os.unmarshal_int();
	}
}
