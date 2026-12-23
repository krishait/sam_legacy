using GNET.Common;

public class UEGSC2SPathMoveQTE : UEGSCmd
{
	public int param;

	public UEGSC2SPathMoveQTE()
		: base(36)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(param);
		return octetsStreamLE;
	}
}
