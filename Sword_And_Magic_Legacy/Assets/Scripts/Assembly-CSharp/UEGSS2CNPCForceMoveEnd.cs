using GNET.Common;

public class UEGSS2CNPCForceMoveEnd : UEGSCmd
{
	public long tid;

	public int pathid;

	public UEGSS2CNPCForceMoveEnd()
		: base(69)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		tid = os.unmarshal_long();
		pathid = os.unmarshal_int();
	}
}
